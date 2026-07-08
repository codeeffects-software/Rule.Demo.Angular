
namespace CodeEffects.Rule.Demo.Models
{
	public class Pair
	{
		public string? ID { get; set; }
		public string? Name { get; set; }

		public Pair() { }
		public Pair(string id, string name)
		{
			ID = id;
			Name = name;
		}
	}
}