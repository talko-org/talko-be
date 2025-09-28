using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories;
using Repositories.Impl;

namespace TalkoAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class ChatsController : ControllerBase {
        private readonly IChatRepository _chatRepository;
        public ChatsController(IChatRepository chatRepository) {
            _chatRepository = chatRepository;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserChats(Guid userId) {
            var chats = _chatRepository.GetUserChats(userId);
            return Ok(chats);
        }
    }
}
