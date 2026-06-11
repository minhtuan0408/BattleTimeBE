using BattleTimeBE.Forms;
using BattleTimeBE.Services;
using Microsoft.AspNetCore.Mvc;

namespace BattleTimeBE.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly AuthService _authService;
		public AuthController(AuthService authService)
		{
			_authService = authService;
		}
		[HttpPost("register")]
		public IActionResult Register(RegisterForm request)
		{
			var result = _authService.Register(request);

			return Ok(result);
		}
		[HttpPost("login")]
		public IActionResult Login(LoginForm request)
		{
			var result = _authService.Login(request);

			return Ok(result);
		}
	}
}
