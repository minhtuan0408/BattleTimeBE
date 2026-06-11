using BattleTimeBE.Forms;
using BattleTimeBE.Services;
using Microsoft.AspNetCore.Mvc;

namespace BattleTimeBE.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UserCurrencyController : ControllerBase
	{
		private readonly UserCurrencyService _userCurrencyService;

		public UserCurrencyController(UserCurrencyService userCurrencyService)
		{
			_userCurrencyService = userCurrencyService;
		}

		[HttpGet("{userId}")]
		public IActionResult GetBalance(int userId)
		{
			var result = _userCurrencyService.GetBalance(userId);

			if (result == null)
			{
				return NotFound("User not found");
			}

			return Ok(result);
		}

		[HttpGet("{userId}/coin")]
		public IActionResult GetCoin(int userId)
		{
			var result = _userCurrencyService.GetCoin(userId);

			if (result == null)
			{
				return NotFound("User not found");
			}

			return Ok(result);
		}

		[HttpGet("{userId}/diamond")]
		public IActionResult GetDiamond(int userId)
		{
			var result = _userCurrencyService.GetDiamond(userId);

			if (result == null)
			{
				return NotFound("User not found");
			}

			return Ok(result);
		}

		[HttpGet("{userId}/skinticket")]
		public IActionResult GetSkinTicket(int userId)
		{
			var result = _userCurrencyService.GetSkinTicket(userId);

			if (result == null)
			{
				return NotFound("User not found");
			}

			return Ok(result);
		}

		[HttpPost("add")]
		public IActionResult Add(UserCurrencyForm request)
		{
			var result = _userCurrencyService.Add(request);

			if (result == null)
			{
				return BadRequest("User not found or invalid currency value");
			}

			return Ok(result);
		}

		[HttpPost("subtract")]
		public IActionResult Subtract(UserCurrencyForm request)
		{
			var result = _userCurrencyService.Subtract(request);

			if (result == null)
			{
				return BadRequest("User not found, invalid currency value, or not enough balance");
			}

			return Ok(result);
		}
	}
}
