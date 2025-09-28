using BusinessObject.DTO;
using BusinessObject.DTO.Message;
using BusinessObject.Enum;
using BusinessObject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Repositories;

namespace TalkoAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase {
        private readonly IMessageRepository _messageRepository;
        private readonly IMessageStatusRepository _messageStatusRepository;

        public MessagesController(IMessageRepository messageRepository, IMessageStatusRepository messageStatusRepository) {
            _messageRepository = messageRepository;
            _messageStatusRepository = messageStatusRepository;
        }

        [HttpGet("{chatId}")]
        [EnableQuery]
        public async Task<IActionResult> GetMessagesByChatId(Guid chatId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) {
            var isPaginationRequest = HttpContext.Request.Query.ContainsKey("page");

            var messages = await _messageRepository.GetMessageInChat(chatId);

            if (isPaginationRequest) {
                var pagedMessages = messages
                    .OrderByDescending(m => m.SentAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(new {
                    Data = pagedMessages,
                    TotalCount = messages.Count,
                    HasMore = messages.Count > page * pageSize
                });
            }

            return Ok(messages);
        }

        [HttpPut("{messageId}/revoke")]
        public async Task<IActionResult> RevokeMessage(Guid messageId) {
            bool success = await _messageStatusRepository.RevokeMessage(messageId);
            if (!success) return NotFound(new { message = "Không tìm thấy tin nhắn." });

            return Ok(new { message = "Tin nhắn đã được thu hồi." });
        }

        [HttpPut("edit")]
        public async Task<IActionResult> EditMessage([FromBody] EditMessageRequest request) {
            bool success = await _messageRepository.EditMessageAsync(request);
            if (!success)
                return NotFound(new { message = "Không tìm thấy tin nhắn." });

            return Ok(new { message = "Tin nhắn đã được chỉnh sửa." });
        }

        [HttpPut("{messageId}/user/{userId}")]
        public async Task<IActionResult> UpdateMessageStatusForUser(Guid messageId, Guid userId, [FromBody] UpdateMessageStatusRequest request) {
            if (!Enum.IsDefined(typeof(MessageStatusEnum), request.Status)) {
                return BadRequest(new { message = "Trạng thái không hợp lệ." });
            }

            bool success = await _messageStatusRepository.UpdateMessageStatusForUser(messageId, userId, (MessageStatusEnum)request.Status);
            if (!success) return NotFound(new { message = "Không tìm thấy tin nhắn hoặc user." });

            return Ok(new { message = "Cập nhật trạng thái tin nhắn thành công." });
        }

        [EnableQuery]
        [HttpGet("search")]
        public async Task<IActionResult> SearchMessages([FromQuery] Guid chatId, [FromQuery] string searchText) {
            if (string.IsNullOrWhiteSpace(searchText) || chatId == Guid.Empty) {
                return BadRequest("Thiếu tham số tìm kiếm");
            }

            var messages = await _messageRepository.SearchMessages(chatId, searchText);

            return Ok(messages.Select(m => new MessageSearchResultDto {
                MessageId = m.Id,
                ChatId = m.Id,
                Content = m.Content,
                SenderId = m.SenderId,
                SenderName = m.Sender.DisplayName,
                SenderAvatar = m.Sender.AvatarUrl,
                SentAt = m.SentAt,
                IsEdited = m.IsEdited
            }));
        }
    }

    public class UpdateMessageStatusRequest {
        public byte Status { get; set; } // 0 = Sent, 1 = Unseen, 2 = Seen, 3 = Deleted, 4 = Edited
    }
}
