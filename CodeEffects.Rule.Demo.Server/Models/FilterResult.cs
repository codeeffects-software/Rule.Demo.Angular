using System.Collections.Generic;

namespace CodeEffects.Rule.Demo.Models
{
	public class FilterResult
	{
		public bool IsFilterEmpty { get; set; }
		public bool IsFilterValid { get; set; }
		public string? ClientInvalidData { get; set; }
		public List<Item> Records { get; set; }

		public FilterResult()
		{
			IsFilterEmpty = false;
			IsFilterValid = true;
			Records = [];
		}
	}
}