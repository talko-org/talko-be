using BusinessObject.DTO.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Repositories;
using System.Text.RegularExpressions;

namespace TalkoAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase {
        private readonly IUserRepository _userRepository;
        private readonly CloudinaryService _cloudinaryService;

        public UsersController(IUserRepository userRepository, CloudinaryService cloudinaryService) {
            _userRepository = userRepository;
            _cloudinaryService = cloudinaryService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchUsers([FromQuery] string query, [FromQuery] int limit = 10) {
            if (string.IsNullOrEmpty(query)) {
                return BadRequest("Query cannot be empty.");
            }

            var users = await _userRepository.SearchUsersAsync(query, limit);
            return Ok(users);
        }

        [HttpGet("getAll")]
        [EnableQuery]
        public async Task<IActionResult> GetAll() {
            var users = await _userRepository.GetAll();
            return Ok(users);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserProfile(Guid userId) {
            var user = await _userRepository.GetUserById(userId);
            if (user == null) {
                return NotFound();
            }

            return Ok(new {
                user.Id,
                user.DisplayName,
                user.PhoneNumber,
                user.Email,
                user.AvatarUrl,
                user.StatusMessage,
                user.Username
            });
        }

        [HttpPost("{userId}/avatar")]
        public async Task<IActionResult> UploadAvatar(Guid userId, IFormFile avatar) {
            if (avatar == null || avatar.Length == 0) {
                return BadRequest(new { message = "Vui lòng chọn ảnh" });
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(avatar.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension)) {
                return BadRequest(new { message = "Chỉ chấp nhận file ảnh (jpg, jpeg, png, gif)" });
            }

            if (avatar.Length > 5 * 1024 * 1024)
            {
                return BadRequest(new { message = "Kích thước ảnh tối đa 5MB" });
            }

            try {
                var user = await _userRepository.GetUserById(userId);
                //if (!string.IsNullOrEmpty(user.AvatarUrl)) {
                //    await _cloudinaryService.DeleteImageAsync(user.AvatarUrl);
                //}

                var uploadResult = await _cloudinaryService.UploadImageAsync(avatar);

                if (uploadResult.Error != null) {
                    return BadRequest(new { message = uploadResult.Error.Message });
                }

                await _userRepository.UpdateUserAvatar(
                    userId,
                    uploadResult.SecureUrl.ToString()
                );

                return Ok(new { url = uploadResult.SecureUrl.ToString() });
            }
            catch (Exception ex) {
                return StatusCode(500, new { message = "Lỗi khi tải lên ảnh" });
            }
        }

        [HttpGet("export")]
        [Produces("application/json", "text/csv")]
        public async Task<IActionResult> ExportUsers() {
            var users = await _userRepository.GetAllExport(); 

            var response = users.Select(u => new UserResponse {
                Id = u.Id,
                DisplayName = u.DisplayName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Active = u.Active,
                CreatedAt = u.CreatedAt
            });

            return Ok(response); 
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUserProfile(Guid userId, [FromBody] UpdateUserProfileRequest request) {
            // Validate
            if (string.IsNullOrWhiteSpace(request.DisplayName)) {
                return BadRequest(new { message = "Tên hiển thị không được để trống" });
            }

            if (string.IsNullOrWhiteSpace(request.Username)) {
                return BadRequest(new { message = "Username không được để trống" });
            }

            if (!Regex.IsMatch(request.Username, @"^[a-zA-Z0-9_]+$")) {
                return BadRequest(new { message = "Username chỉ được chứa chữ cái, số và dấu gạch dưới" });
            }

            var existingUser = await _userRepository.GetUserByUsername(request.Username);
            if (existingUser != null && existingUser.Id != userId) {
                return BadRequest(new { message = "Username đã tồn tại" });
            }

            var success = await _userRepository.UpdateUserProfile(userId, request);
            if (!success) {
                return NotFound();
            }

            return Ok(new { message = "Cập nhật thông tin thành công" });
        }
    }
}
