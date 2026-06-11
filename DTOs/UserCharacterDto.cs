namespace BattleTimeBE.DTOs
{
	public class UserCharacterDto
	{
		public int Id { get; set; }

		public int UserId { get; set; }

		public int CharacterId { get; set; }

		public required string CharacterName { get; set; }

		public int Price { get; set; }

		public required string PriceType { get; set; }

		public bool IsCurrent { get; set; }

		public DateTime CreatedAt { get; set; }
	}
}
