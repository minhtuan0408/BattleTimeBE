using BattleTimeBE.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
namespace BattleTimeBE.Datas
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions options):base(options)
		{
		}

		public DbSet<User> Users { get; set; }

		public DbSet<Character> Characters { get; set; }

		public DbSet<UserCharacter> UserCharacters { get; set; }
	}
}
