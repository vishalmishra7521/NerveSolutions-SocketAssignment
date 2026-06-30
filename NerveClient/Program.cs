using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;


namespace NerveClient
{
    class Program
    {
        private const char EncryptionKey = 'K';

        static async Task Main(string[] args) 
        {
            Console.Title = "Nerve Solutions - TCP Client";
            Console.WriteLine("=== NERVE SOLUTIONS TCP CLIENT ===");

            // User-configurable target nodes
            Console.Write("Enter Server Target IP (Default 127.0.0.1): ");
            string ipInput = Console.ReadLine();
            string serverIp = string.IsNullOrWhiteSpace(ipInput) ? "127.0.0.1" : ipInput;

            Console.Write("Enter Server Port (Default 8080): ");
            string portInput = Console.ReadLine();
            int port = string.IsNullOrWhiteSpace(portInput) ? 8080 : int.Parse(portInput);

            Console.Write("Enter Query String to send (e.g., SetA-Two): ");
            string queryString = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(queryString))
            {
                queryString = "SetA-Two"; // Failover default fallback
            }

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync(serverIp, port);
                    Console.WriteLine($"Connected to targeted server node {serverIp}:{port} successfully.");

                    using (NetworkStream stream = client.GetStream())
                    {
                        // Encrypt before routing outbound streams
                        string encryptedRequest = EncryptDecrypt(queryString);
                        byte[] requestBuffer = Encoding.UTF8.GetBytes(encryptedRequest);

                        await stream.WriteAsync(requestBuffer, 0, requestBuffer.Length);
                        await stream.FlushAsync();
                        Console.WriteLine($"[SENT] Dispatched request query: '{queryString}' (Encrypted payload routed safely)");

                        // Buffer container for reading streaming response intervals
                        byte[] incomingBuffer = new byte[1024];
                        int bytesRead;

                        Console.WriteLine("\n--- Outbound Stream Responses ---");
                        while ((bytesRead = await stream.ReadAsync(incomingBuffer, 0, incomingBuffer.Length)) > 0)
                        {
                            string encryptedChunk = Encoding.UTF8.GetString(incomingBuffer, 0, bytesRead);
                            string decryptedResponse = EncryptDecrypt(encryptedChunk);

                            Console.WriteLine(decryptedResponse);
                        }
                        Console.WriteLine("---------------------------------");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client Error Exception: {ex.Message}");
            }

            Console.WriteLine("\nExecution complete. Press any key to exit.");
            Console.ReadKey();
        }

        private static string EncryptDecrypt(string textToProcess)
        {
            StringBuilder output = new StringBuilder();
            for (int i = 0; i < textToProcess.Length; i++)
            {
                output.Append((char)(textToProcess[i] ^ EncryptionKey));
            }
            return output.ToString();
        }
    }
}
