namespace BattleTimeBE.Models
{
	public class UserCharacter
	{
		public int Id { get; set; }

		public int UserId { get; set; }

		public int CharacterId { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public User? User { get; set; }

		public Character? Character { get; set; }
	}
}
