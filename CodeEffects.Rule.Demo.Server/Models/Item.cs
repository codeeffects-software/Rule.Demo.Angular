
namespace CodeEffects.Rule.Demo.Models
{
	public class Item
	{
		public Item() { }

		public int CustomerID { get; set; } = 0;

		public string? FirstName { get; set; }
		public string? LastName { get; set; }
		public string? CompanyName { get; set; }
		public string? Email { get; set; }
		public string? CellPhone { get; set; }
		public string? BillingStreet { get; set; }
		public string? BillingCity { get; set; }
		public string? BillingState { get; set; }
	}
}