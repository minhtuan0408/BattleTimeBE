namespace BattleTimeBE.Models
{
	public class Character
	{
		public int Id { get; set; }

		public required string Name { get; set; }

		public int Price { get; set; }

		public required string PriceType { get; set; }
	}
}
