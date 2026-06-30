using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NerveServer
{
    class Program
    {
        // Simple XOR Encryption/Decryption Key for demonstration
        private const char EncryptionKey = 'K';

        // In-memory collection provided in the assignment description
        private static readonly Dictionary<string, Dictionary<string, int>> ServerCollection =
            new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase)
            {
                { "SetA", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "One", 1 }, { "Two", 2 } } },
                { "SetB", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "Three", 3 }, { "Four", 4 } } },
                { "SetC", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "Five", 5 }, { "Six", 6 } } },
                { "SetD", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "Seven", 7 }, { "Eight", 8 } } },
                { "SetE", new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "Nine", 9 }, { "Ten", 10 } } }
            };

        static async Task Main(string[] сооб)
        {
            Console.Title = "Nerve Solutions - TCP Server";
            Console.WriteLine("=== NERVE SOLUTIONS TCP SERVER ===");

            // Inputs are user-configurable as requested in Note 3
            Console.Write("Enter Server IP Address (Default 127.0.0.1): ");
            string ipInput = Console.ReadLine();
            string ipAddressStr = string.IsNullOrWhiteSpace(ipInput) ? "127.0.0.1" : ipInput;

            Console.Write("Enter Port to Listen on (Default 8080): ");
            string portInput = Console.ReadLine();
            int port = string.IsNullOrWhiteSpace(portInput) ? 8080 : int.Parse(portInput);

            TcpListener server = null;
            try
            {
                IPAddress localAddr = IPAddress.Parse(ipAddressStr);
                server = new TcpListener(localAddr, port);
                server.Start();
                Console.WriteLine($"\nServer successfully started on {ipAddressStr}:{port}");
                Console.WriteLine("Waiting for client connections... Press Ctrl+C to terminate.\n");

                // Continuous loop to handle multiple clients concurrently (Note 1)
                while (true)
                {
                    TcpClient client = await server.AcceptTcpClientAsync();
                    Console.WriteLine($"[CONNECTED] New client joined from: {client.Client.RemoteEndPoint}");

                    // Fire and forget task to keep the server non-blocking for subsequent connections
                    _ = Task.Run(() => HandleClientAsync(client));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Server Exception: {ex.Message}");
            }
            finally
            {
                server?.Stop();
            }
        }

        private static async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            using (NetworkStream stream = client.GetStream())
            {
                byte[] buffer = new byte[1024];
                try
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) return;

                    // Read encrypted payload and decrypt it
                    string rawIncoming = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    string decryptedMessage = EncryptDecrypt(rawIncoming).Trim();
                    Console.WriteLine($"[RECEIVED] Raw Decrypted Input: '{decryptedMessage}'");

                    // Process dynamic response logic (Part A)
                    string[] parts = decryptedMessage.Split('-');
                    bool matchFound = false;
                    int repeatCount = 0;

                    if (parts.Length == 2)
                    {
                        string primaryKey = parts[0].Trim();
                        string subKey = parts[1].Trim();

                        if (ServerCollection.TryGetValue(primaryKey, out var subCollection))
                        {
                            if (subCollection.TryGetValue(subKey, out repeatCount))
                            {
                                matchFound = true;
                            }
                        }
                    }

                    if (matchFound)
                    {
                        Console.WriteLine($"[MATCH] Found key configuration. Transmitting system time {repeatCount} times at 1-sec intervals.");
                        for (int i = 0; i < repeatCount; i++)
                        {
                            // System time format as structured in image 1000204791.jpg
                            string currentTimeStamp = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                            string encryptedPayload = EncryptDecrypt(currentTimeStamp);
                            byte[] sendData = Encoding.UTF8.GetBytes(encryptedPayload);

                            await stream.WriteAsync(sendData, 0, sendData.Length);
                            await stream.FlushAsync();

                            if (i < repeatCount - 1)
                            {
                                await Task.Delay(1000); // 1-second interval execution rule
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("[MISMATCH] Configuration not found. Sending 'EMPTY' signal.");
                        string encryptedEmpty = EncryptDecrypt("EMPTY");
                        byte[] sendData = Encoding.UTF8.GetBytes(encryptedEmpty);
                        await stream.WriteAsync(sendData, 0, sendData.Length);
                        await stream.FlushAsync();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] Error processing client metadata: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine($"[DISCONNECTED] Connection finalized with client.\n");
                }
            }
        }

        // Encryption algorithm satisfying Part B Note 2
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
