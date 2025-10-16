// using System;
// using System.IdentityModel.Tokens.Jwt;
// using System.Security.Claims;
// using System.Text;
// using Microsoft.IdentityModel.Tokens;
// using ClientHRM.API.Models;
// using ClientHRM.API.Data;
// using System.Security.Cryptography;
// using Microsoft.Extensions.Configuration;
// using System.Linq; // Added for LINQ extension methods

// namespace ClientHRM.API.Services
// {
//     public class AuthService
//     {
//         private readonly HrmDbContext _context;
//         private readonly IConfiguration _config;

//         public AuthService(HrmDbContext context, IConfiguration config)
//         {
//             _context = context;
//             _config = config;
//         }

//         public string Login(string username, string password)
//         {
//             var user = _context.Users.FirstOrDefault(u => u.Username == username);
//             if (user == null || !VerifyPassword(password, user.PasswordHash)) return null;

//             var claims = new[]
//             {
//                 new Claim(ClaimTypes.Name, username),
//                 new Claim(ClaimTypes.Role, user.Role)
//             };

//             var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
//             var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//             var token = new JwtSecurityToken(
//                 issuer: _config["Jwt:Issuer"],
//                 audience: _config["Jwt:Audience"],
//                 claims: claims,
//                 expires: DateTime.Now.AddHours(1),
//                 signingCredentials: creds
//             );

//             return new JwtSecurityTokenHandler().WriteToken(token);
//         }

//         private bool VerifyPassword(string password, string hash)
//         {
//             using var sha256 = SHA256.Create();
//             var computedHash = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(password)));
//             return computedHash == hash;
//         }
//     }
// }