//using nanoFramework.Json;
//using System;
//using System.Device.Wifi;
//using System.Diagnostics;
//using System.Net;
//using System.Net.Http;
//using System.Net.NetworkInformation;
//using System.Net.Sockets;
//using System.Text;
//using System.Threading;

//namespace NFSocket
//{
//    public class Program
//    {
//        // Set the SSID & Password to your local Wifi network
//        const string MYSSID = "New TPLink";
//        const string MYPASSWORD = "9980030140";

//        private static bool IsWifiConnected = false;

//        private static TcpListener Listener;

//        private static Thread ListenerThread = new Thread(new ThreadStart(Program.Start_Listening));

//        private static HttpClient _httpClient = null;

//        /// <summary>
//        /// 
//        /// </summary>
//        public static void Main()
//        {
//            Debug.WriteLine("Hello from nanoFramework!");


//            //wifi code, scan and post data
//            try
//            {

//                //Program.ListenerThread.Start();

//                //// Get the first WiFI Adapter
//                //WifiAdapter wifi = WifiAdapter.FindAllAdapters()[0];

//                //// Set up the AvailableNetworksChanged event to pick up when scan has completed
//                //wifi.AvailableNetworksChanged += Wifi_AvailableNetworksChanged;

//                //// give it some time to perform the initial "connect"
//                //// trying to scan while the device is still in the connect procedure will throw an exception
//                //Thread.Sleep(10_000);

//                NetworkChange.NetworkAvailabilityChanged += Program.NetworkAvailabilityChanged;
//                //NetworkChange.NetworkAvailabilityChanged += EthernetNet.NetworkAddressChanged;

//                int _count = 0;

//                // Loop forever scanning every 30 seconds
//                while (true)
//                {
//                    _count++;

//                    try
//                    {
//                        //if (!Program.IsWifiConnected)
//                        //{
//                        //    Debug.WriteLine("starting Wi-Fi scan");
//                        //    wifi.ScanAsync();
//                        //}

//                        if (Program.HasLocalIPAddress())
//                        {
//                            if (!Program.ListenerThread.IsAlive)
//                            {
//                                Program.ListenerThread.Start();

//                                Debug.WriteLine("Listen Thread:" +  Program.ListenerThread.IsAlive);
//                            }

//                            Program.GetLocalIPAddress();

//                        //    if (Program.WorkerThread())
//                        //    {
//                        //        Debug.WriteLine("Data Posted-1");
//                        //    }

//                            Thread.Sleep(5000);

//                            //string _url = "http://hes.lightmee.in/p/1234/1234/info/g-startup/1";

//                            string _url = "http://hes.lightmee.in/p/mahesh/mahesh/info/g-config/getfetchmeeitoken";

//                            //string _rv = Program.Post(_url, "wifi");

//                            //if (!string.IsNullOrEmpty(_rv) && _rv.Contains("202"))
//                            //{
//                            //    Debug.WriteLine("Data Posted");
//                            //}

//                            bool _rv1 = Program.Post_2(_url, "wifi");

//                            if (_rv1)
//                            {
//                                Debug.WriteLine("Data Posted-2:" + _count);
//                            }
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        Debug.WriteLine($"Failure starting a scan operation: {ex}");
//                    }

//                    Thread.Sleep(10000);
//                }
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine("message:" + ex.Message);
//                Debug.WriteLine("stack:" + ex.StackTrace);
//            }

//            Thread.Sleep(Timeout.Infinite);

//            //Program.ListenerThread.Start();

//            //NetworkChange.NetworkAvailabilityChanged += Program.NetworkAvailabilityChanged;
//            ////NetworkChange.NetworkAvailabilityChanged += EthernetNet.NetworkAddressChanged;

//            //int _count = 0;

//            //for (; ; )
//            //{
//            //    _count++;

//            //    try
//            //    {
//            //        if (Program.GetLocalIPAddress())
//            //        {

//            //            string _url = "http://hes.lightmee.in/p/1234/1234/info/g-startup/1";

//            //            string _result = Program.Post(_url, "1234");

//            //            if (!string.IsNullOrEmpty(_result) && _result.Contains("202"))
//            //            {
//            //                Console.WriteLine("Data Posted");
//            //            }
//            //        }
//            //        else
//            //        {
//            //            Console.WriteLine("NO IP");
//            //        }
//            //    }
//            //    catch (Exception pRx)
//            //    {

//            //    }
//            //}




//            //while (true)
//            //{
//            //    Debug.WriteLine("This is Main thread");
//            //    Thread.Sleep(5000);
//            //}
//        }

//        /// <summary>
//        /// start listening to the commands from the server
//        /// </summary>
//        /// <returns></returns>
//        public static void Start_Listening()
//        {
//            Debug.WriteLine("Command listening starting");

//            Program.Listener = new TcpListener(IPAddress.Any, 6801);

//            try
//            {
//                Program.Listener.Start(1);

//                while (true)
//                {
//                    try
//                    {
//                        TcpClient client = Program.Listener.AcceptTcpClient();

//                        // This blocks the background thread, not the main thread
//                        Console.WriteLine("Client connected!");

//                        using NetworkStream stream = client.GetStream();
//                        byte[] buffer = new byte[1024];
//                        int bytesRead = stream.Read(buffer, 0, buffer.Length);

//                        if (bytesRead > 0)
//                        {
//                            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
//                            Console.WriteLine($"Received: {message}");

//                            stream.Write(buffer, 0, bytesRead);
//                        }

//                        client.Close();
//                        client.Dispose();
//                    }
//                    catch (SocketException ex)
//                    {
//                        Debug.WriteLine($"Socket exception: {ex}");
//                    }
//                    catch (Exception ex)
//                    {
//                        Debug.WriteLine($"Client handling exception: {ex}");
//                    }
//                }
//            }
//            catch (Exception pEx)
//            {
//                Debug.WriteLine($"Outer exception: {pEx}");
//            }
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="sender"></param>
//        /// <param name="e"></param>
//        public static void NetworkAvailabilityChanged(object sender, NetworkAvailabilityEventArgs e)
//        {
//            if (e.IsAvailable)
//            {
//                Console.WriteLine("Ethernet Link UP");

//                //EthernetNet.Start_Listening();
//            }
//            else
//            {
//                Console.WriteLine("Ethernet Link DOWN");

//                //Program.Stop_Listening();
//            }
//        }

//        /// <summary>
//        /// Event handler for when Wifi scan completes
//        /// </summary>
//        /// <param name="sender"></param>
//        /// <param name="e"></param>
//        private static void Wifi_AvailableNetworksChanged(WifiAdapter sender, object e)
//        {
//            Debug.WriteLine("Wifi_AvailableNetworksChanged - get report");

//            // Get Report of all scanned Wifi networks
//            WifiNetworkReport report = sender.NetworkReport;

//            // Enumerate though networks looking for our network
//            foreach (WifiAvailableNetwork net in report.AvailableNetworks)
//            {
//                // Show all networks found
//                Debug.WriteLine($"Net SSID :{net.Ssid},  BSSID : {net.Bsid},  rssi : {net.NetworkRssiInDecibelMilliwatts.ToString()},  signal : {net.SignalBars.ToString()}");

//                // If its our Network then try to connect
//                if (net.Ssid == MYSSID)
//                {
//                    // Disconnect in case we are already connected
//                    sender.Disconnect();

//                    // Connect to network
//                    WifiConnectionResult result = sender.Connect(net, WifiReconnectionKind.Automatic, MYPASSWORD);

//                    // Display status
//                    if (result.ConnectionStatus == WifiConnectionStatus.Success)
//                    {
//                        Debug.WriteLine("Connected to Wifi network");

//                        Program.IsWifiConnected = true;
//                    }
//                    else
//                    {
//                        Debug.WriteLine($"Error {result.ConnectionStatus.ToString()} connecting o Wifi network");

//                        Program.IsWifiConnected = false;
//                    }
//                }
//            }
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <returns></returns>
//        /// <exception cref="Exception"></exception>
//        public static bool HasLocalIPAddress()
//        {
//            var host = Program.GetLocalIPAddress();

//            if(host != null && !host.Contains("0.0.0.0"))
//            {
//                return true;
//            }

//            return false;
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <returns></returns>
//        /// <exception cref="Exception"></exception>
//        public static string GetLocalIPAddress()
//        {
//            //var host = Dns.GetHostEntry(Dns.GetHostEntry());
//            var host = NetworkInterface.GetAllNetworkInterfaces();

//            if (host != null)
//            {
//                foreach (NetworkInterface ni in host)
//                {
//                    //Console.WriteLine("IP Address : " + ni.IPv4Address);

//                    if (ni.IPv4Address != "0.0.0.0")
//                    {
//                        Console.WriteLine("IP Address : " + ni.IPv4Address);

//                        //EthernetNet.IsEthernetConnected = true;

//                        Program.IsWifiConnected = true;

//                        return ni.IPv4Address;
//                    }
//                }
//            }

//            return null;
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <returns></returns>
//        private static bool WorkerThread()
//        {
//            //wait for button press to do this just ground the pin set above (Pin 0 in this sample)
//            //sendMessage.WaitOne();

//            Debug.WriteLine("Button Clicked");

//            HttpClient _httpClient = new HttpClient();

//            //we have device name now set the new temperature
//            //_temp.Temperature = temperature.ToString();

//            // convert the custom class into a serialized Json Object then convert to byte array.
//            // you must pass in the content length of the body
//            string output = JsonConvert.SerializeObject("253040");

//            // perform the request via HTTP Client
//            StringContent content = new StringContent(output);

//            var response = _httpClient.Post("http://hes.lightmee.in/p/mahesh/mahesh/info/g-config/getfetchmeeitoken", content);
//            response.EnsureSuccessStatusCode();

//            if (response.StatusCode == HttpStatusCode.Accepted)
//            {
//                Debug.WriteLine($"The following data was POST to Azure IOT: {output}");

//                _httpClient.Dispose();

//                return true;
//            }

//            return false;
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="pData"></param>
//        public static string Post(string pUrl, string pData)
//        {
//            try
//            {
//                //check the connectivity, contents and data to post it
//                if (Program.IsWifiConnected && !string.IsNullOrEmpty(pUrl) && !string.IsNullOrEmpty(pData))
//                {
//                    HttpClient _httpClient = new();

//                    if (_httpClient   != null)
//                    {
//                        HttpResponseMessage _r = _httpClient.Post(pUrl, new StringContent(pData));

//                        if (_r != null)
//                        {
//                            _r.EnsureSuccessStatusCode();

//                            HttpStatusCode _sc = _r.StatusCode;

//                            _r.Dispose();
//                            _httpClient.Dispose();

//                            if (_sc == HttpStatusCode.Accepted || _sc == HttpStatusCode.Created)
//                            {
//                                Debug.WriteLine("Posted");

//                                //return "202";
//                            }
//                        }
//                    }
//                }
//            }
//            catch (System.Net.Http.HttpRequestException pEx)
//            {
//                Debug.WriteLine("Message:" + pEx.Message);
//            }
//            catch (System.Net.Sockets.SocketException pEx)
//            {
//                ///Helper.Handle_Exception("Ethernet-Post", pEx);
//            }
//            catch (Exception pEx)
//            {
//                //Helper.Handle_Exception("Ethernet-Post", pEx);
//            }
//            finally
//            {
//                if (_httpClient != null)
//                {
//                    _httpClient.Dispose();
//                }

//                //if (_r != null)
//                //{
//                //    _r.Dispose();
//                //}

//            }

//            return null;
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="pData"></param>
//        public static bool Post_2(string pUrl, string pData)
//        {

//            try
//            {

//                //GC.Run(true);
//                //AppMonitor.Claim_Un_Used_Memory();
//                nanoFramework.Runtime.Native.GC.Run(true);

//                //check the connectivity, contents and data to post it
//                if (Program.IsWifiConnected && !string.IsNullOrEmpty(pUrl) && !string.IsNullOrEmpty(pData))
//                {
//                    // you must pass in the content length of the body
//                    pData = JsonConvert.SerializeObject(pData);

//                    StringContent _pData = new StringContent(pData);

//                    _httpClient = new();

//                    var _r = _httpClient.Post(pUrl, _pData);

//                    _r.EnsureSuccessStatusCode();

//                    HttpStatusCode _sc = _r.StatusCode;

//                    _r.Dispose();
//                    _httpClient.Dispose();

//                    if (_sc == HttpStatusCode.Accepted || _sc == HttpStatusCode.Created)
//                    {
//                        return true;
//                    }
//                }
//            }
//            catch (Exception pEx)
//            {
//                Debug.WriteLine("Message:" + pEx.Message);
//            }
//            finally
//            {
//                if (_httpClient != null)
//                {
//                    _httpClient.Dispose();
//                }


//            }

//            return false;
//        }
//    }
//}