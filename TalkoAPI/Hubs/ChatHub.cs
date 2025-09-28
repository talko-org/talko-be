using BusinessObject.Enum;
using BusinessObject.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Impl;
using System;

namespace TalkoAPI.Hubs {
    public class ChatHub : Hub{
        private readonly IMessageRepository _messageRepository;
        private readonly IMessageStatusRepository _messageStatusRepository;
        private readonly TalkoContext _context;

        public ChatHub(IMessageRepository messageRepository, TalkoContext context, IMessageStatusRepository messageStatusRepository) {
            _messageRepository = messageRepository;
            _context = context;
            _messageStatusRepository = messageStatusRepository;
        }

        public async Task SendMessage(Guid? chatId,Guid? contactId, Guid senderId, string senderName, string content, string messageType = "text", string? fileUrl = null) {

            var message = new Message {
                Id = Guid.NewGuid(),
                ChatId = chatId,
                SenderId = senderId,
                Content = content,
                MessageType = messageType,
                FileUrl = fileUrl,
                SentAt = DateTime.Now
            };

            await _messageRepository.SaveMessageAsync(message);

            Console.WriteLine($"[SERVER] Saving message: {content}");
            Console.WriteLine($"[SERVER] Saving message: {senderName}");
            Console.WriteLine($"[SERVER] Saving message: {message.Id}");

            await Clients.All.SendAsync("ReceiveMessage", new {
                MessageId = message.Id,
                ChatId = message.ChatId,
                SenderId = message.SenderId,
                Content = message.Content,
                MessageType = message.MessageType,
                SenderName = senderName,
                FileUrl = message.FileUrl,
                SentAt = DateTime.Now
            });

            Console.WriteLine($"[SERVER] Sent message to clients: {content}");
        }


        public async Task RevokeMessage(Guid messageId) {
            Console.WriteLine("RevokeMessage received for: " + messageId);
            //await _messageStatusRepository.RevokeMessage(messageId);
            await Clients.All.SendAsync("RevokeMessage", messageId);
        }

        public async Task EditMessage(Guid messageId, string newContent) {
            Console.WriteLine("=================================EditMessage for: " + messageId);
            await _messageRepository.EditMessageAsync(new BusinessObject.DTO.EditMessageRequest {
                Id = messageId,
                Content = newContent
            });
            await Clients.All.SendAsync("ReceiveEditedMessage", messageId, newContent);
        }

        public async Task UpdateMessageStatusForUser(Guid messageId, Guid userId, MessageStatusEnum status) {
            await _messageStatusRepository.UpdateMessageStatusForUser(messageId, userId, status);
            await Clients.User(userId.ToString()).SendAsync("MessageStatusUpdated", messageId, status);
        }


        public async Task JoinChat(Guid chatId, Guid userId) {
            var isMember = await _context.ChatMembers.AnyAsync(cm => cm.ChatId == chatId && cm.UserId == userId);
            if (isMember) {
                await Groups.AddToGroupAsync(Context.ConnectionId, chatId.ToString());
            }
        }

        public async Task LeaveChat(Guid chatId) {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatId.ToString());
        }
    }
}
