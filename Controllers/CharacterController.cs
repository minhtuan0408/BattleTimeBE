using BattleTimeBE.Forms;
using BattleTimeBE.Services;
using Microsoft.AspNetCore.Mvc;

namespace BattleTimeBE.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CharacterController : ControllerBase
	{
		private readonly CharacterService _characterService;

		public CharacterController(CharacterService characterService)
		{
			_characterService = characterService;
		}

		[HttpPost("add")]
		public IActionResult Add(CharacterForm request)
		{
			var result = _characterService.Add(request);

			if (result == null)
			{
				return BadRequest("Character id already exists, invalid price, or invalid price type");
			}

			return Ok(result);
		}

		[HttpGet]
		public IActionResult GetAll()
		{
			return Ok(_characterService.GetAll());
		}

		[HttpGet("{id}")]
		public IActionResult GetById(int id)
		{
			var result = _characterService.GetById(id);

			if (result == null)
			{
				return NotFound("Character not found");
			}

			return Ok(result);
		}

		[HttpPost("buy")]
		public IActionResult Buy(BuyCharacterForm request)
		{
			var result = _characterService.Buy(request);

			if (result == null)
			{
				return BadRequest("User not found, character not found, already owned, or not enough balance");
			}

			return Ok(result);
		}

		[HttpGet("player/{userId}")]
		public IActionResult GetByUserId(int userId)
		{
			var result = _characterService.GetByUserId(userId);

			if (result == null)
			{
				return NotFound("User not found");
			}

			return Ok(result);
		}

		[HttpPost("set-current")]
		public IActionResult SetCurrentCharacter(SetCurrentCharacterForm request)
		{
			var result = _characterService.SetCurrentCharacter(request);

			if (result == null)
			{
				return BadRequest("User not found or character is not owned by user");
			}

			return Ok(result);
		}
	}
}
