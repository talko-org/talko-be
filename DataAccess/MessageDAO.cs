using BusinessObject.Constant;
using BusinessObject.DTO;
using BusinessObject.Enum;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess {
    public class MessageDAO {

        private readonly TalkoContext _context;

        public MessageDAO() { }

        public MessageDAO(TalkoContext context) {
            _context = context;
        }

        public async Task<List<MessageStatus>> GetMessageStatusesByMessageId(Guid messageId) {
            return await _context.MessageStatuses
                .Where(ms => ms.MessageId == messageId)
                .ToListAsync();
        }

        public async Task<bool> UpdateMessageStatus(Guid messageId, MessageStatusEnum status) {
            //var messageStatuses = await _context.MessageStatuses
            //    .Where(ms => ms.MessageId == messageId)
            //    .ToListAsync();

            //if (!messageStatuses.Any()) return false;

            //foreach (var ms in messageStatuses) {
            //    ms.Status = (byte)status;
            //}

            if (status == MessageStatusEnum.Deleted) {
                var message = await _context.Messages
                    .FirstOrDefaultAsync(m => m.Id == messageId);

                if (message != null) {
                    message.IsDeleted = true;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateMessageStatusForUser(Guid messageId, Guid userId, MessageStatusEnum status) {
            var messageStatus = await _context.MessageStatuses
                .FirstOrDefaultAsync(ms => ms.MessageId == messageId && ms.UserId == userId);

            if (messageStatus == null) return false;

            messageStatus.Status = (byte)status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task AddMessageStatus(Guid messageId, Guid senderId, List<Guid> receiverIds) {
            var statuses = new List<MessageStatus>();

            statuses.Add(new MessageStatus {
                MessageId = messageId,
                UserId = senderId,
                Status = (byte)MessageStatusEnum.Sent
            });

            foreach (var receiverId in receiverIds) {
                statuses.Add(new MessageStatus {
                    MessageId = messageId,
                    UserId = receiverId,
                    Status = (byte)MessageStatusEnum.Unseen
                });
            }

            await _context.MessageStatuses.AddRangeAsync(statuses);
            await _context.SaveChangesAsync();
        }

        public async Task<Message?> GetMessageByIdAsync(Guid id) {
            return await _context.Messages.FindAsync(id);
        }

        public async Task<bool> UpdateMessageAsync(Message message) {

            _context.Messages.Update(message);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<MessageDetailRequest>> GetMessagesByChatIdAsync(Guid chatId) {
            return await _context.Messages
                .Where(m => m.ChatId == chatId)
                .OrderBy(m => m.SentAt)
                .Select(m => new MessageDetailRequest {
                    MessageId = m.Id,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.DisplayName,
                    SenderAvatar = m.Sender.AvatarUrl,
                    Content = m.Content,
                    MessageType = m.MessageType,
                    FileUrl = m.FileUrl,
                    SentAt = m.SentAt,
                    IsEdited = m.IsEdited,
                    IsDeleted = m.IsDeleted
                })
                .ToListAsync();
        }

        public async Task<Guid> CreateChat(Guid senderId, Guid? contactId) {
            var newChat = new Chat {
                Id = Guid.NewGuid(),
                CreatedAt = DateTime.Now
            };
            _context.Chats.Add(newChat);
            await _context.SaveChangesAsync();

            List<ChatMember> newChatMembers = new List<ChatMember> {
                new ChatMember {
                    Id = Guid.NewGuid(),
                    ChatId = newChat.Id,
                    UserId = senderId,
                    Role = UserRoles.MEMBER,
                    JoinedAt = DateTime.Now
                },
                new ChatMember {
                    Id = Guid.NewGuid(),
                    ChatId = newChat.Id,
                    UserId = contactId,
                    Role = UserRoles.MEMBER,
                    JoinedAt = DateTime.Now
                }
            };

            _context.ChatMembers.AddRange(newChatMembers);
            await _context.SaveChangesAsync();

            return newChat.Id;
        }



        public async Task SaveMessageAsync(Message message) {

            await _context.Messages.AddAsync(message);
            await _context.SaveChangesAsync();

            //var chatMemberIds = await _context.ChatMembers
            //    .Where(cm => cm.ChatId == message.ChatId)
            //    .Select(cm => cm.UserId)
            //    .ToListAsync();

            //var messageStatuses = chatMemberIds.Select(userId => new MessageStatus {
            //    Id = Guid.NewGuid(),
            //    MessageId = message.Id,
            //    UserId = userId,
            //    Status = userId == message.SenderId ? MessageStatusEnum.Sent : MessageStatusEnum.Unseen,
            //    UpdatedAt = DateTime.Now
            //}).ToList();

            //await _context.MessageStatuses.AddRangeAsync(messageStatuses);
            //await _context.SaveChangesAsync();
        }

        public async Task<List<Message>> GetMessagesAsync(Guid chatId) {
            return await _context.Messages
                .Where(m => m.ChatId == chatId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }
    }
}
