using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Security.Claims;
using System.Text;
using Web_API.Models;

namespace Web_API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration configuration;

        public AuthController(IConfiguration configuration) 
        {
            this.configuration = configuration;
        }



        [HttpPost]
        public IActionResult Authenticate([FromBody] Credential credential)
        {
            if (credential.Username == "admin" && credential.Password == "password")
            {
                // creating security context

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, "admin"),
                    new Claim(ClaimTypes.Email, "Admin@gmail.com"),
                    new Claim("Department","HR" ),
                        new Claim("Admin","true" ),
                      new Claim("Manager","true"),
                    new Claim("EmploymentDate","2025-05-01" )


                };

                var expiresAt = DateTime.UtcNow.AddMinutes(12);

                return Ok(new
                {
                    access_token = CreateToken(claims, expiresAt),
                    ExpiresAt = expiresAt,
                });
            }

            return BadRequest(new { message = "Invalid username or password" });

        }
            
        

        private string CreateToken(List<Claim> claims, DateTime expiresAt)
        {
            var claimsDisc = new Dictionary<string, object>();
            if(claims is not null && claims.Count > 0)
            {

                foreach (var claim in claims) 
                {
                   claimsDisc.Add(claim.Type, claim.Value);
                }
            
            
            
            }
            var tokenDesc = new SecurityTokenDescriptor
            {
                Claims = claimsDisc,
                Expires = expiresAt,
                NotBefore = DateTime.UtcNow,
                SigningCredentials = new SigningCredentials(
                     new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Secrect Key "]?? string.Empty)),
                     SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JsonWebTokenHandler();
           return tokenHandler.CreateToken(tokenDesc);
        }
    }
}
