
namespace CodeEffects.Rule.Demo.Models
{
	public class ActionResult
	{
		public bool IsRuleEmpty { get; set; } = false;
		public bool IsRuleValid { get; set; } = false;
		public string? Output { get; set; }
		public string? ClientInvalidData { get; set; }
		public string? ErrorMessage { get; internal set; }
	}
	public class EvaluationResult : ActionResult
	{
		public Patient? Patient { get; set; }
	}
}