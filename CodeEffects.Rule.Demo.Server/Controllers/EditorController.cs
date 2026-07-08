using CodeEffects.Rule.Common.Models;
using CodeEffects.Rule.Demo.Models;
using CodeEffects.Rule.Editor;
using CodeEffects.Rule.Editor.Models;
using CodeEffects.Rule.Engine;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.Xml;

namespace CodeEffects.Rule.Demo.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EditorController : ControllerBase
    {
        private readonly ILogger<EditorController> _logger;

        public EditorController(ILogger<EditorController> logger)
        {
            _logger = logger;
		}
		//private static EditorSettings GetSettings()
		//{
		//	return new EditorSettings
		//	{
		//		Mode = RuleType.Evaluation,
		//		HelpString = true,
		//		ToolBar = true,
		//		Dots = false
		//	};
		//}

		[HttpGet]
        public EditorSettings Get()
        {
			//var settings = GetSettings();
			Control editor = GetEditor();

			// Load all your rules into the tool bar's rules menu. You need these rules there
			// in order to be able to load, edit and delete them without writing anything extra.
			//editor.ToolBarRules = Storage.GetAllRules();
			//if (editor.ToolBarRules.Count > 0) Storage.SortRules(editor.ToolBarRules);

			// Load only evaluation rules into context menus. No need to sort them - Code Effects editor
			// mixes these rules with source fields and sorts the entire list
			//editor.ContextMenuRules = Storage.GetEvaluationRules();

			var settings = new EditorSettings
			{
				InitialSettings = editor.GetGlobalData(), // Gets the initial settings necessary for editor's initialization on the client
				SourceData = editor.GetEditorData() // Gets source's fields, methods and actions as well as other source-related settings
			};

			return settings;
		}

		[HttpGet("{id}")]
		public Models.ActionResult Get(string id)
		{
			Models.ActionResult result = new();

			string? ruleXml = LoadRuleXml(id);
			if (ruleXml != null)
			{
				Control editor = GetEditor();
				editor.LoadRuleXml(ruleXml);
				result.IsRuleEmpty = editor.IsEmpty;
				result.IsRuleValid = editor.IsValid;
				if (result.IsRuleValid)
					result.Output = editor.GetRuleData();
				else
					result.ClientInvalidData = editor.GetInvalidData();
			}
			else
			{
				result.IsRuleEmpty = true;
				result.IsRuleValid = false;
				result.ErrorMessage = $"The rule with Id '{id}' was not found.";
			}

			return result;
		}

		[HttpPost]
		public Models.ActionResult Save([FromBody] string value)
		{
			Models.ActionResult result = new();

			Control editor = GetEditor();
			editor.LoadRuleData(value);

			result.IsRuleEmpty = editor.IsEmpty;
			result.IsRuleValid = editor.IsValid;
			
			if (!result.IsRuleValid)
				result.ClientInvalidData = editor.GetInvalidData();
			else
			{
				SaveRule(
					editor.Rule.ID.ToString(),
					editor.GetRuleXml()
				);

				result.IsRuleValid = true;
				result.IsRuleEmpty = false;
				result.Output = editor.Rule.ID.ToString();
			}

			return result;
		}

		[HttpDelete("{id:guid}")]
		public Models.ActionResult Delete(Guid id)
		{
			try
			{
				DeleteRule(id.ToString());
			}
			catch (Exception ex)
			{
				return new Models.ActionResult
				{
					IsRuleValid = false,
					ErrorMessage = ex.Message
				};
			}

			return new Models.ActionResult() { IsRuleValid = true };
		}


		[HttpPost("evaluate")]
		public EvaluationResult Evaluate([FromBody] EvaluationRequest request)
		{
			if (string.IsNullOrWhiteSpace(request?.EditorData))
				return new EvaluationResult
				{
					IsRuleValid = false,
					ErrorMessage = "No rule data was provided for evaluation."
				};

			var patient = request.Patient ?? new Patient();

			var result = new EvaluationResult();

			var editor = GetEditor();
			editor.RuleNameIsRequired = false;
			editor.LoadRuleData(request.EditorData);

			result.IsRuleEmpty = editor.IsEmpty;
			result.IsRuleValid = editor.IsValid;

			if (!editor.IsValid)
			{
				result.ClientInvalidData = editor.GetInvalidData();
			}
			else if (!editor.IsEmpty)
			{
				try
				{
					string rule = editor.GetRuleXml();

					Evaluator<Patient> evaluator = new(rule);
					var success = evaluator.Evaluate(patient);

					result.IsRuleValid = true;
					result.Output = string.IsNullOrWhiteSpace(patient.Output) ? (success ? "Success" : "Failure") : patient.Output;
					result.Patient = patient;
				}
				catch (Exception ex)
				{
					result.IsRuleValid = false;
					result.ErrorMessage = ex.Message;
				}
			}

			return result;
		}

		private static Control GetEditor()
		{
			// Pass the client ID of the div container that hosts the rule editor in HTML (see the Default.aspx)
			Control editor = new("divRuleEditor")
			{
				EvaluationMode = EvaluationMode.Execution,
				SourceType = typeof(Patient),
				ShowLineDots = false,
				ShowToolBar = true,
				ShowHelpString = true
			};

			editor.ToolBarRules = GetAllRules();
			// These are reusable evaluation rules displayed in context menus of the Rule Area; see documentation details on reusable rules
			editor.ContextMenuRules = GetEvaluationRules();

			return editor;
		}

		public static List<MenuItem> GetEvaluationRules()
		{
			var rules = LoadRules();
			rules.Sort((item1, item2) => item1.Item1.DisplayName.CompareTo(item2.Item1.DisplayName));

			return [.. rules.Where(x => x.Item2).Select(x => x.Item1)];
		}

		public static List<MenuItem> GetAllRules()
		{
			var rules = LoadRules();
			rules.Sort((item1, item2) => item1.Item1.DisplayName.CompareTo(item2.Item1.DisplayName));

			return [.. rules.Select(x => x.Item1)];
		}

		private static List<Tuple<MenuItem, bool>> LoadRules()
		{
			string path = GetRuleStoragePath();

			List<Tuple<MenuItem, bool>> list = [];

			foreach (string file in Directory.GetFiles(path, "*.xml"))
			{
				XmlDocument xml = new();
				xml.Load(file);
				XmlNamespaceManager m = new(xml.NameTable);
				m.AddNamespace("x", xml.DocumentElement?.NamespaceURI ?? "");
				XmlNode? rule = xml.SelectSingleNode("/x:codeeffects/x:rule", m);

				if (rule == null)
					continue;

				if (rule.Attributes?["id"]?.Value != null)
					list.Add(
						new Tuple<MenuItem, bool>(
							new MenuItem(
								rule.Attributes["id"]?.Value,
								rule.SelectSingleNode("x:name", m)?.InnerText,
								rule.SelectSingleNode("x:description", m) == null ? null : rule.SelectSingleNode("x:description", m)?.InnerText
							),
							rule.Attributes["eval"]?.Value == "true"
						)
					);
			}

			return list;
		}

		public void DeleteRule(string ruleId)
		{
			string file = GetRuleFileName(ruleId);
			if (System.IO.File.Exists(file))
				System.IO.File.Delete(file);
			else
				throw new Exception($"The rule with Id '{ruleId}' was not found.");
		}

		public void SaveRule(string ruleId, string ruleXml)
		{
			// Get the path of the rule XML file
			string file = GetRuleFileName(ruleId);

			System.IO.File.WriteAllText(file, ruleXml);
		}

		public string? LoadRuleXml(string ruleId)
		{
			string file = GetRuleFileName(ruleId);

			if (System.IO.File.Exists(file))
				return System.IO.File.ReadAllText(file);

			return null;
		}

		public static string GetRuleFileName(string ruleId)
		{
			return Path.Combine(GetRuleStoragePath(), $"{ruleId}.xml");
		}

		public static string GetRuleStoragePath()
		{
			// Get the base directory of the application
			string baseDirectory = AppContext.BaseDirectory;

			// Combine it with a subfolder for your files
			// (e.g., "uploads" or "data")
			string storagePath = Path.Combine(baseDirectory, "rules");

			// Ensure the directory exists
			if (!Directory.Exists(storagePath))
				Directory.CreateDirectory(storagePath);

			return storagePath;
		}
	}
}
