using CodeEffects.Rule.Common;
using CodeEffects.Rule.Common.Models;
using CodeEffects.Rule.Editor.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml;

namespace CodeEffects.Rule.Demo.Models
{
	public class Storage
	{
		public static List<MenuItem> GetRules(EvaluationMode mode)
		{
			// Get both execution and evaluation type rules, merge them, sort them and return the result
			var rules = LoadRules(mode);

			if(mode == EvaluationMode.Execution) rules.AddRange(LoadRules(EvaluationMode.Evaluation));
			rules.Sort(delegate (MenuItem mi1, MenuItem mi2) { return mi1.DisplayName.CompareTo(mi2.DisplayName); });

			return rules;
		}
		public static List<MenuItem> GetRules(List<string> IDs)
		{
			// Get the base directory of the running application
			var path = Path.Combine(AppContext.BaseDirectory, "Content/Rules/Evaluation");

			var rules = new List<MenuItem>();

			foreach(var file in Directory.GetFiles(path))
			{
				var mi = GetMenuItem(file);

				if(IDs.Any(i => i.ToLower() == mi.ID.ToLower()))
					rules.Add(mi);
			}

			rules.Sort(delegate (MenuItem mi1, MenuItem mi2) { return mi1.DisplayName.CompareTo(mi2.DisplayName); });

			return rules;
		}
		public static string? LoadRuleXml(string ruleId)
		{
			// First, check if a file with this rule ID exists in evaluation directory
			var file = GetFilePath(ruleId, EvaluationMode.Execution);

			if(File.Exists(file)) return File.ReadAllText(file);
			else
			{
				// Now check if it exists in the execution directory
				file = GetFilePath(ruleId, EvaluationMode.Evaluation);

				if(File.Exists(file)) return File.ReadAllText(file);
				else
				{
					// Now check if it exists in the execution directory
					file = GetFilePath(ruleId, EvaluationMode.Filter);

					if(File.Exists(file)) return File.ReadAllText(file);
				}
			}

			// No such rule found, return null
			return null;
		}
		public static void SortRules(ICollection<MenuItem> rules)
		{
			if(rules == null) return;

			((List<MenuItem>)rules).Sort(delegate (MenuItem mi1, MenuItem mi2) { return mi1.DisplayName.CompareTo(mi2.DisplayName); });
		}

		private static string GetFilePath(string ruleID, EvaluationMode mode)
		{
			return Path.Combine(AppContext.BaseDirectory, $"Content/Rules/{mode}/{ruleID}.config");
		}

		private static List<MenuItem> LoadRules(EvaluationMode mode)
		{
			var path = Path.Combine(AppContext.BaseDirectory, $"Content/Rules/{mode}");

			var list = new List<MenuItem>();

			foreach(var file in Directory.GetFiles(path))
				list.Add(GetMenuItem(file));

			return list;
		}
		private static MenuItem GetMenuItem(string file)
		{
			if (!File.Exists(file))
				throw new FileNotFoundException("The specified rule file was not found.", file);

			var xml = new XmlDocument();
			xml.Load(file);

			if (xml.DocumentElement == null || xml.DocumentElement.Name != "codeeffects")
				throw new InvalidDataException("The specified rule file is not a valid CodeEffects rule definition.");

			var m = new XmlNamespaceManager(xml.NameTable);
			m.AddNamespace("x", xml.DocumentElement.NamespaceURI);

			var rule = xml.SelectSingleNode("/x:codeeffects/x:rule", m);

			return rule == null
				? throw new InvalidDataException("The specified file does not have any CodeEffects rules.")
				: new MenuItem(
					rule.Attributes?["id"]?.Value ?? Guid.Empty.ToString(),
					rule.SelectSingleNode("x:name", m)?.InnerText,
					rule.SelectSingleNode("x:description", m) == null ? null : rule?.SelectSingleNode("x:description", m)?.InnerText
				);
		}
	}
}