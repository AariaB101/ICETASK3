using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using System;
using System.Threading.Tasks;

namespace ICETASK3
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Azure Queue Storage client library - .NET quickstart sample");

            // Option 1: Use hardcoded connection string (for quick testing)
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=aaria;AccountKey=p059ojyrlQSZ1AjcF7ScZQwnELvryq62FV0CSMWGAY9pEp02ESO5SwLmCFn9YHHjRNOS3yFYGrt5+AStn5vjGQ==;EndpointSuffix=core.windows.net";

            // Create a valid queue name
            string queueName = "queuetrigger" + Guid.NewGuid().ToString("n").Substring(0, 8).ToLower();

            QueueClient queueClient = new QueueClient(connectionString, queueName);

            Console.WriteLine($"Creating queue: {queueName}");
            await queueClient.CreateAsync();

            Console.WriteLine("\nAdding messages to the queue...");
            await queueClient.SendMessageAsync("First message");
            await queueClient.SendMessageAsync("Second message");

            SendReceipt receipt = await queueClient.SendMessageAsync("Third message");

            Console.WriteLine("\nPeek at the messages in the queue...");
            PeekedMessage[] peekedMessages = await queueClient.PeekMessagesAsync(maxMessages: 10);

            foreach (PeekedMessage peekedMessage in peekedMessages)
            {
                Console.WriteLine($"Message: {peekedMessage.MessageText}");
            }

            Console.WriteLine("\nUpdating the third message in the queue...");
            await queueClient.UpdateMessageAsync(receipt.MessageId, receipt.PopReceipt, "Third message has been updated");

            QueueProperties properties = await queueClient.GetPropertiesAsync();
            Console.WriteLine($"Number of messages in queue: {properties.ApproximateMessagesCount}");

            Console.WriteLine("\nReceiving messages from the queue...");
            QueueMessage[] messages = await queueClient.ReceiveMessagesAsync(maxMessages: 10);

            Console.WriteLine("\nPress Enter key to 'process' messages and delete them from the queue...");
            Console.ReadLine();

            foreach (QueueMessage message in messages)
            {
                Console.WriteLine($"Message: {message.MessageText}");
                await queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);
            }

            Console.WriteLine("\nPress Enter key to delete the queue...");
            Console.ReadLine();

            Console.WriteLine($"Deleting queue: {queueClient.Name}");
            await queueClient.DeleteAsync();

            Console.WriteLine("Done");
        }
    }
}
