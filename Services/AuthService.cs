using BattleTimeBE.Datas;
using BattleTimeBE.Models;
using BattleTimeBE.Forms;

namespace BattleTimeBE.Services
{
	public class AuthService
	{
		private readonly AppDbContext _context;
		public AuthService(AppDbContext context)
		{
			_context = context;
		}

		public string Register(RegisterForm request)
		{
			var userExist = _context.Users
				.FirstOrDefault(x => x.Username == request.Username);

			if (userExist != null)
			{
				return "Username already exists";
			}

			User user = new User()
			{
				Username = request.Username,
				Password = request.Password
			};

			_context.Users.Add(user);
			_context.SaveChanges();

			return "Register success";
		}
		public string Login(LoginForm request)
		{
			var user = _context.Users.FirstOrDefault(x =>
				x.Username == request.Username &&
				x.Password == request.Password);

			if (user == null)
			{
				return "Wrong username or password";
			}

			return "Login success";
		}
	}
}
