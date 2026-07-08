namespace CodeEffects.Rule.Demo.Models
{
	public class EvaluationRequest
	{
		public Patient Patient { get; set; } = new Patient();
		public string? EditorData { get; set; } // JSON data returned by editor.extract()
	}
}