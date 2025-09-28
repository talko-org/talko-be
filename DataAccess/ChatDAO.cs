using BusinessObject.Constant;
using BusinessObject.DTO;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DataAccess {
    public class ChatDAO {

        public ChatDAO() { }

        private readonly TalkoContext _context;

        public ChatDAO(TalkoContext context) {
            _context = context;
        }
        public static Chat CreateGroupChat(string chatName, Guid creatorId, List<Guid> userIds) {
            if (userIds.Count < 3)
                throw new Exception("Nhóm phải có ít nhất 3 thành viên.");

            using (var context = new TalkoContext()) {
                var chat = new Chat {
                    ChatName = chatName,
                    IsGroup = true
                };

                context.Chats.Add(chat);
                context.SaveChanges();

                var adminMember = new ChatMember {
                    ChatId = chat.Id,
                    UserId = creatorId,
                    Role = "ADMIN"
                };
                context.ChatMembers.Add(adminMember);

                foreach (var userId in userIds) {
                    var member = new ChatMember {
                        ChatId = chat.Id,
                        UserId = userId,
                        Role = "MEMBER"
                    };
                    context.ChatMembers.Add(member);
                }
                context.SaveChanges();

                return chat;
            }
        }

        public static List<ChatDTO> GetUserChatsAsync(Guid userId) {
            using(var  _context = new TalkoContext()) {
                return _context.ChatMembers
                .Where(cm => cm.UserId == userId)
                .Select(cm => new ChatDTO {
                    ChatId = cm.ChatId,
                    ChatName = cm.Chat.IsGroup ? cm.Chat.ChatName : _context.ChatMembers
                        .Where(m => m.ChatId == cm.ChatId && m.UserId != userId)
                        .Select(m => m.User.DisplayName)
                        .FirstOrDefault(),
                    ChatAvatar = cm.Chat.IsGroup ? null : _context.ChatMembers
                        .Where(m => m.ChatId == cm.ChatId && m.UserId != userId)
                        .Select(m => m.User.AvatarUrl)
                        .FirstOrDefault(),
                    LastMessage = _context.Messages
                        .Where(m => m.ChatId == cm.ChatId)
                        .OrderByDescending(m => m.SentAt)
                        .Select(m => new MessageDTO {
                            SenderName = m.Sender.DisplayName,
                            SenderAvatar = m.Sender.AvatarUrl,
                            Content = m.Content,
                            SentAt = m.SentAt
                        })
                        .FirstOrDefault()
                })
                .ToList();
            }
        }
    }
}
