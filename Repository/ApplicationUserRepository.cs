using Batch2ApiTest.Models;
using Batch2ApiTest.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

using TaskManager.Repository.Services;
using ViewModel.Configuration;
using ViewModel.Result;
using ViewModel;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using ViewModel.Sevice;
using Microsoft.Extensions.Options;


namespace TaskManager.Repository
{
    public class ApplicationUserRepository : IApplicationUser
    {
        private ApplicationDbContext _context;
        private UserManager<ApplicationUser> _userManager;
        private JwtSettings jwtSettings;
        public ApplicationUserRepository(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwtSettings)
        {
            _context = context;
            _userManager = userManager;
            this.jwtSettings = jwtSettings.Value;

        }
        public async Task<List<ApplicationUserVm>> GetAll()
        {
            var task = (from user in _context.ApplicationUsers
                        select new ApplicationUserVm
                        {
                            Id = user.Id,
                            Address = user.Address,
                            Email = user.Email,
                            PhoneNumber = user.PhoneNumber,
                            FullName = user.FullName,
                            UserName = user.UserName
                        }).ToList();
            return task;
        }
        public async Task<bool> Add(ApplicationUserVm user)
        {
            try
            {
                ApplicationUser task = new ApplicationUser
                {

                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Address,
                    FullName = user.FullName,
                    UserName = user.UserName,
                };

                var result = await _userManager.CreateAsync(task, user.Password);
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> Update(ApplicationUserVm user)
        {
            try
            {
                var applicationUser = await _userManager.FindByIdAsync(user.Id);
                applicationUser.FullName = user.FullName;
                applicationUser.Email = user.Email;
                applicationUser.Address = user.Address;
                applicationUser.PhoneNumber = user.PhoneNumber;

                var result = await _userManager.UpdateAsync(applicationUser);
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public string Delete(string Id)
        {
            try
            {
                bool flag = false;
                var tas = _context.ApplicationUsers.Where(e => e.Id == Id).FirstOrDefault();

                if (tas != null)
                {
                    _context.ApplicationUsers.Remove(tas);
                    var v = _context.SaveChanges();
                    flag = v < 1 ? false : true;
                    return "delete successfully";
                }
                else
                {
                    return "Not Found";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public async Task<bool> ChangePassword(string id, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                Console.WriteLine("User not found.");
                return false;
            }

            var data = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, data, newPassword);

            return result.Succeeded;
        }
        public async Task<RAuthenticate> Authenticate(AuthParamVm auth)
        {
            RAuthenticate authenticate = new RAuthenticate();
            try
            {
                var user = await _userManager.FindByNameAsync(auth.UserName);
                if (user != null)
                {
                    var check = await _userManager.CheckPasswordAsync(user, auth.Password);
                    if (check != null)
                    {
                        var key = Encoding.ASCII.GetBytes(jwtSettings.Key);
                        var tokenhendler = new JwtSecurityTokenHandler();
                        var tokenddesc = new SecurityTokenDescriptor
                        {
                            Issuer = jwtSettings.Issuer,
                            Audience = jwtSettings.Audience,
                            Expires = DateTime.Now.AddMinutes(jwtSettings.ExpireInMinutes),
                            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256),
                            Subject = new ClaimsIdentity(new Claim[]
                            {
     new Claim (JwtRegisteredClaimNames.Sub, jwtSettings.Subject),
     new Claim (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
     new Claim (JwtRegisteredClaimNames.Iat, DateTime.Now.ToString()),
     new Claim ("id",user.Id),
     new Claim ("userName",user.UserName),
                            }),
                        };
                        var newtonken = tokenhendler.CreateToken(tokenddesc);
                        var token = tokenhendler.WriteToken(newtonken);
                        authenticate.Token = token;
                        authenticate.Result = new ApiResult { Success = true, Code = EMassageCode.Ok, Message = "Success" };
                    }
                    else
                    {
                        authenticate.Token = "";
                        authenticate.Result = new ApiResult { Success = false, Code = EMassageCode.BadRequest, Message = "Failed" };
                    }
                }
                else
                {
                    authenticate.Token = "";
                    authenticate.Result = new ApiResult { Success = false, Code = EMassageCode.BadRequest, Message = "Failed" };
                }
            }
            catch (Exception ex)
            {
                authenticate.Token = "";
                authenticate.Result = new ApiResult { Success = false, Code = EMassageCode.InternalServerError, Message = ex.Message };
            }
            return authenticate;

        }
    }
}