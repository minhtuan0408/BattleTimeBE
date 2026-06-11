namespace BattleTimeBE.DTOs
{
	public class CharacterDto
	{
		public int Id { get; set; }

		public required string Name { get; set; }

		public int Price { get; set; }

		public required string PriceType { get; set; }
	}
}
