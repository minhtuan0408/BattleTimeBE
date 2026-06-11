using BattleTimeBE.Datas;
using BattleTimeBE.DTOs;
using BattleTimeBE.Forms;
using BattleTimeBE.Models;
using Microsoft.EntityFrameworkCore;

namespace BattleTimeBE.Services
{
	public class CharacterService
	{
		private const string Coin = "coin";
		private const string Diamond = "diamond";
		private const string SkinTicket = "skinticket";

		private readonly AppDbContext _context;

		public CharacterService(AppDbContext context)
		{
			_context = context;
		}

		public CharacterDto? Add(CharacterForm request)
		{
			var priceType = NormalizePriceType(request.PriceType);

			if (request.Id <= 0 ||
				request.Price < 0 ||
				string.IsNullOrWhiteSpace(request.Name) ||
				priceType == null ||
				_context.Characters.Any(x => x.Id == request.Id))
			{
				return null;
			}

			var character = new Character
			{
				Id = request.Id,
				Name = request.Name,
				Price = request.Price,
				PriceType = priceType
			};

			_context.Characters.Add(character);
			_context.SaveChanges();

			return ToDto(character);
		}

		public List<CharacterDto> GetAll()
		{
			return _context.Characters
				.Select(x => ToDto(x))
				.ToList();
		}

		public CharacterDto? GetById(int id)
		{
			var character = _context.Characters.FirstOrDefault(x => x.Id == id);

			if (character == null)
			{
				return null;
			}

			return ToDto(character);
		}

		public UserCharacterDto? Buy(BuyCharacterForm request)
		{
			var user = _context.Users.FirstOrDefault(x => x.Id == request.UserId);
			var character = _context.Characters.FirstOrDefault(x => x.Id == request.CharacterId);

			if (user == null ||
				character == null ||
				_context.UserCharacters.Any(x => x.UserId == request.UserId && x.CharacterId == request.CharacterId))
			{
				return null;
			}

			if (!TryPay(user, character))
			{
				return null;
			}

			var userCharacter = new UserCharacter
			{
				UserId = request.UserId,
				CharacterId = request.CharacterId,
				Character = character
			};

			_context.UserCharacters.Add(userCharacter);

			if (user.CurrentCharacterId == null)
			{
				user.CurrentCharacterId = request.CharacterId;
			}

			_context.SaveChanges();

			return ToUserCharacterDto(userCharacter, user.CurrentCharacterId);
		}

		public List<UserCharacterDto>? GetByUserId(int userId)
		{
			var user = _context.Users.FirstOrDefault(x => x.Id == userId);

			if (user == null)
			{
				return null;
			}

			return _context.UserCharacters
				.Include(x => x.Character)
				.Where(x => x.UserId == userId)
				.Select(x => ToUserCharacterDto(x, user.CurrentCharacterId))
				.ToList();
		}

		public UserCharacterDto? SetCurrentCharacter(SetCurrentCharacterForm request)
		{
			var user = _context.Users.FirstOrDefault(x => x.Id == request.UserId);
			var userCharacter = _context.UserCharacters
				.Include(x => x.Character)
				.FirstOrDefault(x => x.UserId == request.UserId && x.CharacterId == request.CharacterId);

			if (user == null || userCharacter == null)
			{
				return null;
			}

			user.CurrentCharacterId = request.CharacterId;
			_context.SaveChanges();

			return ToUserCharacterDto(userCharacter, user.CurrentCharacterId);
		}

		private static bool TryPay(User user, Character character)
		{
			if (character.PriceType == Coin)
			{
				if (user.Coin < character.Price)
				{
					return false;
				}

				user.Coin -= character.Price;
				return true;
			}

			if (character.PriceType == Diamond)
			{
				if (user.Diamond < character.Price)
				{
					return false;
				}

				user.Diamond -= character.Price;
				return true;
			}

			if (character.PriceType == SkinTicket)
			{
				if (user.SkinTicket < character.Price)
				{
					return false;
				}

				user.SkinTicket -= character.Price;
				return true;
			}

			return false;
		}

		private static string? NormalizePriceType(string priceType)
		{
			var normalized = priceType.Replace(" ", string.Empty).Replace("_", string.Empty).ToLower();

			return normalized switch
			{
				Coin => Coin,
				Diamond => Diamond,
				SkinTicket => SkinTicket,
				_ => null
			};
		}

		private static CharacterDto ToDto(Character character)
		{
			return new CharacterDto
			{
				Id = character.Id,
				Name = character.Name,
				Price = character.Price,
				PriceType = character.PriceType
			};
		}

		private static UserCharacterDto ToUserCharacterDto(UserCharacter userCharacter, int? currentCharacterId)
		{
			return new UserCharacterDto
			{
				Id = userCharacter.Id,
				UserId = userCharacter.UserId,
				CharacterId = userCharacter.CharacterId,
				CharacterName = userCharacter.Character?.Name ?? string.Empty,
				Price = userCharacter.Character?.Price ?? 0,
				PriceType = userCharacter.Character?.PriceType ?? string.Empty,
				IsCurrent = userCharacter.CharacterId == currentCharacterId,
				CreatedAt = userCharacter.CreatedAt
			};
		}
	}
}
