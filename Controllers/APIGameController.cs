using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServerGame106.Data;
using ServerGame106.DTO;
using ServerGame106.Models;
using ServerGame106.Services;
using ServerGame106.ViewModel;

namespace ServerGame106.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class APIGameController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ResponseApi _response = new();
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public APIGameController(ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _configuration = configuration;
        }

        [HttpGet("Hello")]
        public IActionResult Hello()
        {
            return Ok("ServerGame106 API is running");
        }

        #region GET BASIC LISTS

        [HttpGet("GetAllGameLevel")]
        public async Task<IActionResult> GetAllGameLevel()
        {
            try
            {
                var data = await _db.GameLevels.ToListAsync();
                _response.IsSuccess = true;
                _response.Notification = "Lấy dữ liệu level thành công";
                _response.Data = data;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        [HttpGet("GetAllQuestionGame")]
        public async Task<IActionResult> GetAllQuestionGame()
        {
            try
            {
                var data = await _db.Questions.ToListAsync();
                _response.IsSuccess = true;
                _response.Notification = "Lấy dữ liệu question thành công";
                _response.Data = data;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        [HttpGet("GetAllRegion")]
        public async Task<IActionResult> GetAllRegion()
        {
            try
            {
                var data = await _db.Regions.ToListAsync();
                _response.IsSuccess = true;
                _response.Notification = "Lấy dữ liệu region thành công";
                _response.Data = data;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        #endregion

        #region REGISTER & LOGIN

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            try
            {
                var user = new ApplicationUser
                {
                    UserName = registerDTO.Email,
                    Email = registerDTO.Email,
                    Name = registerDTO.Name,
                    RegionId = registerDTO.RegionId,
                    Avatar = registerDTO.LinkAvatar
                };

                var result = await _userManager.CreateAsync(user, registerDTO.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Player");
                    _response.IsSuccess = true;
                    _response.Notification = "Đăng ký thành công";
                    _response.Data = new { user.Id, user.Email, user.Name };
                    return Ok(_response);
                }

                _response.IsSuccess = false;
                _response.Notification = "Đăng ký thất bại";
                _response.Data = result.Errors;
                return BadRequest(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        public class LoginRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(loginRequest.Email);
                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người dùng";
                    return BadRequest(_response);
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, loginRequest.Password, false);
                if (!result.Succeeded)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Đăng nhập thất bại";
                    return BadRequest(_response);
                }

                var token = GenerateJwtToken(user);
                _response.IsSuccess = true;
                _response.Notification = "Đăng nhập thành công";
                _response.Data = new { token, user = new { user.Id, user.Email, user.Name, user.RegionId } };
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        private string GenerateJwtToken(ApplicationUser user)
        {
            var jwtSection = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSection["Issuer"],
                audience: jwtSection["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        #endregion

        #region QUESTION BY LEVEL & SAVE RESULT

        [HttpGet("GetAllQuestionGameByLevel/{levelId}")]
        public async Task<IActionResult> GetAllQuestionGameByLevel(int levelId)
        {
            try
            {
                var data = await _db.Questions.Where(q => q.LevelId == levelId).ToListAsync();
                _response.IsSuccess = true;
                _response.Notification = "Lấy dữ liệu câu hỏi theo level thành công";
                _response.Data = data;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        [HttpPost("SaveResult")]
        public async Task<IActionResult> SaveResult([FromBody] LevelResultDTO levelResult)
        {
            try
            {
                var entity = new LevelResult
                {
                    UserId = levelResult.UserId,
                    LevelId = levelResult.LevelId,
                    Score = levelResult.Score,
                    CompletionDate = DateTime.Now
                };

                await _db.LevelResults.AddAsync(entity);
                await _db.SaveChangesAsync();

                _response.IsSuccess = true;
                _response.Notification = "Lưu kết quả thành công";
                _response.Data = entity;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        #endregion

        #region CHANGE PASSWORD / UPDATE INFO / DELETE ACCOUNT

        [HttpPost("ChangeUserPassword")]
        public async Task<IActionResult> ChangeUserPassword([FromBody] ChangePasswordDTO model)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(model.UserId);
                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người dùng";
                    return BadRequest(_response);
                }

                var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                if (result.Succeeded)
                {
                    _response.IsSuccess = true;
                    _response.Notification = "Đổi mật khẩu thành công";
                    return Ok(_response);
                }

                _response.IsSuccess = false;
                _response.Notification = "Đổi mật khẩu thất bại";
                _response.Data = result.Errors;
                return BadRequest(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        [HttpPut("UpdateUserInformation")]
        public async Task<IActionResult> UpdateUserInformation([FromForm] UpdateUserInformationDTO model)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(model.UserId);
                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người dùng";
                    return BadRequest(_response);
                }

                user.Name = model.Name;
                user.RegionId = model.RegionId;

                if (model.Avatar != null && model.Avatar.Length > 0)
                {
                    var folder = Path.Combine("wwwroot", "avatars");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    var fileName = $"{Guid.NewGuid()}_{model.Avatar.FileName}";
                    var filePath = Path.Combine(folder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Avatar.CopyToAsync(stream);
                    }

                    user.Avatar = "/avatars/" + fileName;
                }

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    _response.IsSuccess = true;
                    _response.Notification = "Cập nhật thông tin thành công";
                    _response.Data = new { user.Id, user.Email, user.Name, user.Avatar };
                    return Ok(_response);
                }

                _response.IsSuccess = false;
                _response.Notification = "Cập nhật thất bại";
                _response.Data = result.Errors;
                return BadRequest(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        [HttpDelete("DeleteAccount/{userId}")]
        public async Task<IActionResult> DeleteAccount(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người dùng";
                    return BadRequest(_response);
                }

                user.IsDeleted = true;
                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    _response.IsSuccess = true;
                    _response.Notification = "Xóa người dùng thành công";
                    return Ok(_response);
                }

                _response.IsSuccess = false;
                _response.Notification = "Xóa thất bại";
                _response.Data = result.Errors;
                return BadRequest(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        #endregion

        #region EMAIL + OTP + RESET PASSWORD

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người dùng";
                    return BadRequest(_response);
                }

                var random = new Random();
                var otp = random.Next(100000, 999999).ToString();
                user.OTP = otp;
                user.OTPExpired = DateTime.Now.AddMinutes(10);
                await _userManager.UpdateAsync(user);

                await _emailService.SendEmailAsync(email, "OTP Quên mật khẩu", $"Mã OTP của bạn là: {otp}");

                _response.IsSuccess = true;
                _response.Notification = "Gửi OTP thành công";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        [HttpPost("CheckOTP")]
        public async Task<IActionResult> CheckOTP([FromBody] CheckOTPDTO model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null || user.OTP != model.OTP || user.OTPExpired < DateTime.Now)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "OTP không hợp lệ hoặc đã hết hạn";
                    return BadRequest(_response);
                }

                _response.IsSuccess = true;
                _response.Notification = "OTP hợp lệ";
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    _response.IsSuccess = false;
                    _response.Notification = "Không tìm thấy người dùng";
                    return BadRequest(_response);
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

                if (result.Succeeded)
                {
                    _response.IsSuccess = true;
                    _response.Notification = "Đặt lại mật khẩu thành công";
                    return Ok(_response);
                }

                _response.IsSuccess = false;
                _response.Notification = "Đặt lại mật khẩu thất bại";
                _response.Data = result.Errors;
                return BadRequest(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        #endregion

        #region GET ALL RESULT BY USER + RATING

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("GetAllResultByUser/{userId}")]
        public async Task<IActionResult> GetAllResultByUser(string userId)
        {
            try
            {
                var data = await _db.LevelResults
                    .Include(l => l.GameLevel)
                    .Where(l => l.UserId == userId)
                    .ToListAsync();

                _response.IsSuccess = true;
                _response.Notification = "Lấy kết quả người dùng thành công";
                _response.Data = data;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        [HttpGet("Rating")]
        public async Task<IActionResult> Rating()
        {
            try
            {
                var regions = await _db.Regions.ToListAsync();
                var result = new List<RatingVM>();

                foreach (var region in regions)
                {
                    var users = await _db.Users
                        .Where(u => u.RegionId == region.RegionId)
                        .ToListAsync();

                    var userResultSums = new List<UserResultSum>();
                    foreach (var user in users)
                    {
                        var results = await _db.LevelResults
                            .Where(l => l.UserId == user.Id)
                            .ToListAsync();

                        if (results.Any())
                        {
                            userResultSums.Add(new UserResultSum
                            {
                                UserName = user.Name ?? user.Email ?? "",
                                SumScore = results.Sum(r => r.Score),
                                SumLevel = results.Count
                            });
                        }
                    }

                    userResultSums = userResultSums
                        .OrderByDescending(x => x.SumScore)
                        .ToList();

                    result.Add(new RatingVM
                    {
                        NameRegion = region.Name,
                        UserResultSums = userResultSums
                    });
                }

                _response.IsSuccess = true;
                _response.Notification = "Xếp hạng thành công";
                _response.Data = result;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Notification = "Lỗi";
                _response.Data = ex.Message;
                return BadRequest(_response);
            }
        }

        #endregion
    }
}
