using BusinessObject.DTO.Contact;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories;

namespace TalkoAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase {
        private readonly IContactRepository _contactRepository;

        public ContactsController(IContactRepository contactRepository) {
            _contactRepository = contactRepository;
        }

        [HttpGet("list/{userId}")]
        public async Task<IActionResult> GetContacts(Guid userId) {
            var contacts = await _contactRepository.GetContactsByUserIdAsync(userId);

            if (contacts == null || contacts.Count == 0) {
                return NotFound(new { message = "Không có contacts nào!" });
            }

            return Ok(contacts);
        }


        [HttpPost("add")]
        public async Task<IActionResult> AddContact([FromBody] AddContactRequest request) {
            if (request == null || string.IsNullOrEmpty(request.PhoneNumber)) {
                return BadRequest(new { message = "Dữ liệu không hợp lệ!" });
            }

            string formattedPhoneNumber = request.PhoneNumber.StartsWith("+84")
                ? request.PhoneNumber
                : "+84" + request.PhoneNumber.TrimStart('0');

            var contact = await _contactRepository.AddContactAsync(request.UserId, formattedPhoneNumber);

            if (contact == null) {
                return NotFound(new { message = "Người dùng không tồn tại hoặc contact đã tồn tại!" });
            }

            return Ok(new {
                message = "Đã thêm contact thành công!",
                contact = contact
            });
        }
    }
}
