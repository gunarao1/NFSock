using nanoFramework.Json;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace NFSocket
{
    public class Program
    {
       
        private static TcpListener Listener;

        private static Thread ListenerThread = new Thread(new ThreadStart(Program.Start_Listening));

        private static HttpClient _httpClient = null;

        /// <summary>
        /// 
        /// </summary>
        public static void Main()
        {
            Debug.WriteLine("Hello from nanoFramework!");

            //wifi code, scan and post data
            try
            {
                NetworkChange.NetworkAvailabilityChanged += Program.NetworkAvailabilityChanged;
                //NetworkChange.NetworkAvailabilityChanged += EthernetNet.NetworkAddressChanged;

                int _count = 0;

                // Loop forever scanning every 30 seconds
                while (true)
                {
                    _count++;

                    try
                    {
                        if (Program.HasLocalIPAddress())
                        {
                            if (!Program.ListenerThread.IsAlive)
                            {
                                Program.ListenerThread.Start();

                                Debug.WriteLine("Listen Thread:" +  Program.ListenerThread.IsAlive);
                            }

                            Program.GetLocalIPAddress();

                            Thread.Sleep(5000);

                            string _url = "http://hes.lightmee.in/p/mahesh/mahesh/info/g-config/getfetchmeeitoken";

                            bool _rv1 = Program.Post_2(_url, "ethernet");

                            if (_rv1)
                            {
                                Debug.WriteLine("Data Posted-2:" + _count);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Failure starting a scan operation: {ex}");
                    }

                    Thread.Sleep(10000);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("message:" + ex.Message);
                Debug.WriteLine("stack:" + ex.StackTrace);
            }

            Thread.Sleep(Timeout.Infinite);
        }

        /// <summary>
        /// start listening to the commands from the server
        /// </summary>
        /// <returns></returns>
        public static void Start_Listening()
        {
            Debug.WriteLine("Command listening starting");

            Program.Listener = new TcpListener(IPAddress.Any, 6801);

            try
            {
                Program.Listener.Start(1);

                while (true)
                {
                    try
                    {
                        TcpClient client = Program.Listener.AcceptTcpClient();

                        // This blocks the background thread, not the main thread
                        Console.WriteLine("Client connected!");

                        using NetworkStream stream = client.GetStream();
                        byte[] buffer = new byte[1024];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);

                        if (bytesRead > 0)
                        {
                            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            Console.WriteLine($"Received: {message}");

                            stream.Write(buffer, 0, bytesRead);
                        }

                        client.Close();
                        client.Dispose();
                    }
                    catch (SocketException ex)
                    {
                        Debug.WriteLine($"Socket exception: {ex}");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Client handling exception: {ex}");
                    }
                }
            }
            catch (Exception pEx)
            {
                Debug.WriteLine($"Outer exception: {pEx}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public static void NetworkAvailabilityChanged(object sender, NetworkAvailabilityEventArgs e)
        {
            if (e.IsAvailable)
            {
                Console.WriteLine("Ethernet Link UP");

                //EthernetNet.Start_Listening();
            }
            else
            {
                Console.WriteLine("Ethernet Link DOWN");

                //Program.Stop_Listening();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static bool HasLocalIPAddress()
        {
            var host = Program.GetLocalIPAddress();

            if(host != null && !host.Contains("0.0.0.0"))
            {
                {
                    Console.WriteLine("IP Address : " + host);

                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string GetLocalIPAddress()
        {
            //var host = Dns.GetHostEntry(Dns.GetHostEntry());
            var host = NetworkInterface.GetAllNetworkInterfaces();

            if (host != null)
            {
                foreach (NetworkInterface ni in host)
                {
                    //Console.WriteLine("IP Address : " + ni.IPv4Address);

                    if (ni.IPv4Address != "0.0.0.0")
                    {
                        Console.WriteLine("IP Address : " + ni.IPv4Address);

                        return ni.IPv4Address;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pData"></param>
        public static bool Post_2(string pUrl, string pData)
        {

            try
            {
                //GC.Run(true);
                //AppMonitor.Claim_Un_Used_Memory();
                nanoFramework.Runtime.Native.GC.Run(true);

                //check the connectivity, contents and data to post it
                if (!string.IsNullOrEmpty(pUrl) && !string.IsNullOrEmpty(pData))
                {
                    // you must pass in the content length of the body
                    pData = JsonConvert.SerializeObject(pData);

                    StringContent _pData = new StringContent(pData);

                    _httpClient = new();

                    var _r = _httpClient.Post(pUrl, _pData);

                    _r.EnsureSuccessStatusCode();

                    HttpStatusCode _sc = _r.StatusCode;

                    _r.Dispose();
                    _httpClient.Dispose();

                    if (_sc == HttpStatusCode.Accepted || _sc == HttpStatusCode.Created)
                    {
                        return true;
                    }
                }
            }
            catch (Exception pEx)
            {
                Debug.WriteLine("Message:" + pEx.Message);
            }
            finally
            {
                if (_httpClient != null)
                {
                    _httpClient.Dispose();
                }
            }

            return false;
        }
    }
}