using System;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using ContosoUniversity.Models;
using Microsoft.Extensions.Configuration;

namespace ContosoUniversity.Services
{
    public class NotificationService : IAsyncDisposable
    {
        private readonly string _queueName;
        private readonly ServiceBusClient _client;
        private readonly ServiceBusSender _sender;
        private readonly ServiceBusReceiver _receiver;

        public NotificationService(IConfiguration configuration)
        {
            // Get configuration from appsettings.json
            var connectionString = configuration.GetConnectionString("ServiceBus") 
                ?? throw new InvalidOperationException("ServiceBus connection string not configured");

            _queueName = configuration["ServiceBus:NotificationQueueName"] ?? "contosouniversity-notifications";

            // Initialize Azure Service Bus client
            _client = new ServiceBusClient(connectionString);
            _sender = _client.CreateSender(_queueName);
            _receiver = _client.CreateReceiver(_queueName);
        }

        public async Task SendNotificationAsync(string entityType, string entityId, EntityOperation operation, string? userName = null)
        {
            await SendNotificationAsync(entityType, entityId, null, operation, userName);
        }

        public async Task SendNotificationAsync(string entityType, string entityId, string? entityDisplayName, EntityOperation operation, string? userName = null)
        {
            try
            {
                var notification = new Notification
                {
                    EntityType = entityType,
                    EntityId = entityId,
                    Operation = operation.ToString(),
                    Message = GenerateMessage(entityType, entityId, entityDisplayName, operation),
                    CreatedAt = DateTime.Now,
                    CreatedBy = userName ?? "System",
                    IsRead = false
                };

                var jsonMessage = JsonSerializer.Serialize(notification);
                var message = new ServiceBusMessage(jsonMessage)
                {
                    Subject = $"{entityType} {operation}",
                    ContentType = "application/json"
                };

                await _sender.SendMessageAsync(message);
            }
            catch (Exception ex)
            {
                // Log error but don't break the main operation
                System.Diagnostics.Debug.WriteLine($"Failed to send notification: {ex.Message}");
            }
        }

        public async Task<Notification?> ReceiveNotificationAsync()
        {
            try
            {
                var message = await _receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(1));
                if (message == null)
                {
                    return null;
                }

                var jsonContent = message.Body.ToString();
                var notification = JsonSerializer.Deserialize<Notification>(jsonContent);

                // Complete the message to remove it from the queue
                await _receiver.CompleteMessageAsync(message);

                return notification;
            }
            catch (ServiceBusException ex) when (ex.Reason == ServiceBusFailureReason.ServiceTimeout)
            {
                // No messages available
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to receive notification: {ex.Message}");
                return null;
            }
        }

        public void MarkAsRead(int notificationId)
        {
            // In a real implementation, you might want to store notifications in database as well
            // for persistence and tracking read status
        }

        private string GenerateMessage(string entityType, string entityId, string? entityDisplayName, EntityOperation operation)
        {
            var displayText = !string.IsNullOrWhiteSpace(entityDisplayName) 
                ? $"{entityType} '{entityDisplayName}'" 
                : $"{entityType} (ID: {entityId})";

            switch (operation)
            {
                case EntityOperation.CREATE:
                    return $"New {displayText} has been created";
                case EntityOperation.UPDATE:
                    return $"{displayText} has been updated";
                case EntityOperation.DELETE:
                    return $"{displayText} has been deleted";
                default:
                    return $"{displayText} operation: {operation}";
            }
        }

        // Synchronous methods for backward compatibility (will be deprecated)
        public void SendNotification(string entityType, string entityId, EntityOperation operation, string? userName = null)
        {
            SendNotificationAsync(entityType, entityId, operation, userName).GetAwaiter().GetResult();
        }

        public void SendNotification(string entityType, string entityId, string? entityDisplayName, EntityOperation operation, string? userName = null)
        {
            SendNotificationAsync(entityType, entityId, entityDisplayName, operation, userName).GetAwaiter().GetResult();
        }

        public Notification? ReceiveNotification()
        {
            return ReceiveNotificationAsync().GetAwaiter().GetResult();
        }

        public void Dispose()
        {
            DisposeAsync().AsTask().GetAwaiter().GetResult();
        }

        public async ValueTask DisposeAsync()
        {
            if (_sender != null)
                await _sender.DisposeAsync();

            if (_receiver != null)
                await _receiver.DisposeAsync();

            if (_client != null)
                await _client.DisposeAsync();
        }
    }
}
