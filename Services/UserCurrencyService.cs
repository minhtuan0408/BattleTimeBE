using BattleTimeBE.Datas;
using BattleTimeBE.DTOs;
using BattleTimeBE.Forms;
using BattleTimeBE.Models;

namespace BattleTimeBE.Services
{
	public class UserCurrencyService
	{
		private readonly AppDbContext _context;

		public UserCurrencyService(AppDbContext context)
		{
			_context = context;
		}

		public UserCurrencyDto? GetBalance(int userId)
		{
			var user = GetUser(userId);

			if (user == null)
			{
				return null;
			}

			return ToDto(user);
		}

		public int? GetCoin(int userId)
		{
			return GetUser(userId)?.Coin;
		}

		public int? GetDiamond(int userId)
		{
			return GetUser(userId)?.Diamond;
		}

		public int? GetSkinTicket(int userId)
		{
			return GetUser(userId)?.SkinTicket;
		}

		public UserCurrencyDto? Add(UserCurrencyForm request)
		{
			var user = GetUser(request.UserId);

			if (user == null || HasNegativeValue(request))
			{
				return null;
			}

			user.Coin += request.Coin;
			user.Diamond += request.Diamond;
			user.SkinTicket += request.SkinTicket;

			_context.SaveChanges();

			return ToDto(user);
		}

		public UserCurrencyDto? Subtract(UserCurrencyForm request)
		{
			var user = GetUser(request.UserId);

			if (user == null || HasNegativeValue(request))
			{
				return null;
			}

			if (user.Coin < request.Coin ||
				user.Diamond < request.Diamond ||
				user.SkinTicket < request.SkinTicket)
			{
				return null;
			}

			user.Coin -= request.Coin;
			user.Diamond -= request.Diamond;
			user.SkinTicket -= request.SkinTicket;

			_context.SaveChanges();

			return ToDto(user);
		}

		private User? GetUser(int userId)
		{
			return _context.Users.FirstOrDefault(x => x.Id == userId);
		}

		private static bool HasNegativeValue(UserCurrencyForm request)
		{
			return request.Coin < 0 ||
				request.Diamond < 0 ||
				request.SkinTicket < 0;
		}

		private static UserCurrencyDto ToDto(User user)
		{
			return new UserCurrencyDto
			{
				UserId = user.Id,
				Coin = user.Coin,
				Diamond = user.Diamond,
				SkinTicket = user.SkinTicket
			};
		}
	}
}
