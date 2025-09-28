using BusinessObject.DTO;
using BusinessObject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Repositories;
using TalkoAPI.Services;
using static System.Net.WebRequestMethods;

namespace TalkoAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        private readonly IEmailService _emailService;
        private readonly IMemoryCache _memoryCache;


        public AuthController(IUserRepository userRepository, IJwtService jwtService, IEmailService emailService, IMemoryCache memoryCache) {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _emailService = emailService;
            _memoryCache = memoryCache;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request) {
            Console.WriteLine($"Received phone number: {request.PhoneNumber}");

            var user = _userRepository.GetUserByPhone(request.PhoneNumber);
            if (user == null) {
                return Unauthorized(new { message = "Invalid phone number" });
            }


            UserLogin userLogin = new UserLogin() {
                Id = user.Id,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                DisplayName = user.DisplayName,
                StatusMessage = user.StatusMessage,
                UserName = user.Username
            };

            var token = _jwtService.GenerateToken(user);
            return Ok(new {
                token,
                user = userLogin
            });
        }

        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] LoginRequest request) {
            string formattedPhoneNumber = request.PhoneNumber.StartsWith("+84")
                    ? request.PhoneNumber
                    : "+84" + request.PhoneNumber.TrimStart('0');

            var user = _userRepository.GetUserByPhone(formattedPhoneNumber);

            if (user == null) {
                return NotFound(new { message = "Số điện thoại chưa được đăng ký." });
            }

            var otpCode = new Random().Next(100000, 999999).ToString();
            _memoryCache.Set($"OTP_{formattedPhoneNumber}", otpCode, TimeSpan.FromMinutes(5));

            string emailBody = $@"
                <p>Chào {user.DisplayName},</p>
                <p><strong>Mã xác thực của bạn là: {otpCode}</strong>. Hãy sử dụng mã này để đăng nhập vào tài khoản của bạn.</p>
                <p>Nếu bạn không yêu cầu mã này, vui lòng bỏ qua email này.</p>
                <p>Thân mến,<br/>Đội ngũ <strong>Talko</strong></p>";

            await _emailService.SendEmailAsync(user.Email, $"Mã OTP của bạn - {otpCode}", emailBody);

            var maskedEmail = MaskEmail(user.Email);

            return Ok(new { message = "OTP đã được gửi.", email = maskedEmail });
        }

        [HttpPost("send-otp-register")]
        public async Task<IActionResult> SendOtpRegister([FromBody] RegisterRequest request) {
           

            var otpCode = new Random().Next(100000, 999999).ToString();
            _memoryCache.Remove($"OTP_{request.Email}");
            _memoryCache.Set($"OTP_{request.Email}", otpCode, TimeSpan.FromMinutes(5));

            string emailBody = $@"
                <p>Chào bạn,</p>
                <p><strong>Mã xác thực của bạn là: {otpCode}</strong>. Hãy sử dụng mã này để đăng nhập vào tài khoản của bạn.</p>
                <p>Nếu bạn không yêu cầu mã này, vui lòng bỏ qua email này.</p>
                <p>Thân mến,<br/>Đội ngũ <strong>Talko</strong></p>";

            await _emailService.SendEmailAsync(request.Email, $"Mã OTP của bạn - {otpCode}", emailBody);

            var maskedEmail = MaskEmail(request.Email);

            return Ok(new { message = "OTP đã được gửi.", email = maskedEmail });
        }



        [HttpPost("verify-otp")]
        public IActionResult VerifyOtp([FromBody] VerifyOtpRequest request) {
            string formattedPhoneNumber = request.PhoneNumber.StartsWith("+84")
                    ? request.PhoneNumber
                    : "+84" + request.PhoneNumber.TrimStart('0');

            if (!_memoryCache.TryGetValue($"OTP_{formattedPhoneNumber}", out string storedOtp)) {
                return BadRequest(new { message = "Mã OTP đã hết hạn hoặc không tồn tại!" });
            }

            if (storedOtp != request.Otp) {
                return BadRequest(new { message = "Mã OTP không chính xác!" });
            }

            var user = _userRepository.GetUserByPhone(formattedPhoneNumber);

            _memoryCache.Remove($"OTP_{formattedPhoneNumber}");

            UserLogin userLogin = new UserLogin() {
                Id = user.Id,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                DisplayName = user.DisplayName,
                StatusMessage = user.StatusMessage,
                UserName = user.Username
            };

            var token = _jwtService.GenerateToken(user);

            return Ok(new { message = "Xác minh OTP thành công!", token, user = userLogin });
        }

        [HttpPost("verify-otp-register")]
        public IActionResult VerifyOtpRegister([FromBody] RegisterRequest request) {
            string formattedPhoneNumber = request.PhoneNumber.StartsWith("+84")
                    ? request.PhoneNumber
                    : "+84" + request.PhoneNumber.TrimStart('0');

            if (!_memoryCache.TryGetValue($"OTP_{request.Email}", out string storedOtp)) {
                return BadRequest(new { message = "Mã OTP đã hết hạn hoặc không tồn tại!" });
            }

            if (storedOtp != request.Otp) {
                return BadRequest(new { message = "Mã OTP không chính xác!" });
            }

            var user = _userRepository.CreateUser(request);

            _memoryCache.Remove($"OTP_{request.Email}");

            UserLogin userLogin = new UserLogin() {
                Id = user.Id,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                DisplayName = user.DisplayName,
                StatusMessage = user.StatusMessage,
                UserName = user.Username
            };

            var token = _jwtService.GenerateToken(user);

            return Ok(new { message = "Xác minh OTP thành công!", token, user = userLogin });
        }


        private string MaskEmail(string email) {
            var parts = email.Split('@');
            if (parts.Length != 2) return email;

            var local = parts[0];
            var domain = parts[1];

            var maskedLocal = local.Length > 2 ? local.Substring(0, 2) + new string('*', local.Length - 2) : local;
            return $"{maskedLocal}@{domain}";
        }
    }
}
