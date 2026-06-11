namespace BattleTimeBE.Models
{
	public class User
	{
		public int Id { get; set; }

		public required string Username { get; set; }

		public required string Password { get; set; }

		public int Coin { get; set; }

		public int Diamond { get; set; }

		public int SkinTicket { get; set; }

		public int? CurrentCharacterId { get; set; }
	}
}
