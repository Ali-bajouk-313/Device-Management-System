using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Http;
using Task3.Repositories;
using Task3.Filters;

[SessionEnabled]  // <-- Add this attribute here
public class AccountController : ApiController
{
    private readonly UserRepository _userRepository;

    public AccountController()
    {
        _userRepository = new UserRepository();
    }

    [HttpPost]
    [Route("api/account/login")]
    public IHttpActionResult Login(LoginModel model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
        {
            return Ok(new
            {
                success = false,
                message = "Username and password are required."
            });
        }

        string inputPassword = model.Password.Trim();
        string hashedInput = ComputeSha256Hash(inputPassword);

        var result = _userRepository.ValidateAndAutoFixPassword(model.Username.Trim(), hashedInput, inputPassword);

        if (result)
        {
            var session = HttpContext.Current?.Session;
            if (session != null)
            {
                session["IsLoggedIn"] = true;
            }

            return Ok(new
            {
                success = true,
                message = "Login successful!"
            });
        }
        else
        {
            return Ok(new
            {
                success = false,
                message = "Invalid username or password."
            });
        }
    }

    [HttpGet]
    [Route("api/account/isloggedin")]
    public IHttpActionResult IsLoggedIn()
    {
        var session = HttpContext.Current?.Session;
        bool isLoggedIn = false;
        if (session != null && session["IsLoggedIn"] != null)
        {
            isLoggedIn = (bool)session["IsLoggedIn"];
        }

        return Ok(new { isLoggedIn });
    }

    [HttpPost]
    [Route("api/account/logout")]
    public IHttpActionResult Logout()
    {
        var session = HttpContext.Current?.Session;
        if (session != null)
        {
            session.Clear();
            session.Abandon();
        }

        return Ok(new { success = true, message = "Logged out successfully." });
    }

    [HttpGet]
    [Route("api/account/checksession")]
    public IHttpActionResult CheckSession()
    {
        var session = HttpContext.Current?.Session;
        bool isLoggedIn = false;
        if (session != null && session["IsLoggedIn"] != null)
        {
            isLoggedIn = (bool)session["IsLoggedIn"];
        }
        return Ok(isLoggedIn ? "User is logged in" : "User is NOT logged in");
    }

    private string ComputeSha256Hash(string rawData)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            StringBuilder builder = new StringBuilder();
            foreach (byte b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }
    }
}

public class LoginModel
{
    public string Username { get; set; }
    public string Password { get; set; }
}
