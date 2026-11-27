using System;
using System.IO;
using System.Net.Sockets;

namespace ChatServer
{
    public class ConnectedClient
    {
        public string Username { get; set; }
        public string EndPoint { get; }
        public DateTime ConnectedAt { get; }
        public TcpClient TcpClient { get; }
        public StreamReader Reader { get; }
        public StreamWriter Writer { get; }

        public ConnectedClient(TcpClient tcpClient)
        {
            TcpClient = tcpClient;
            EndPoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Bilinmiyor";
            ConnectedAt = DateTime.Now;

            var stream = tcpClient.GetStream();
            Reader = new StreamReader(stream);
            Writer = new StreamWriter(stream) { AutoFlush = true };
        }

        public void Close()
        {
            try { Reader?.Close(); } catch { }
            try { Writer?.Close(); } catch { }
            try { TcpClient?.Close(); } catch { }
        }

        public override string ToString()
        {
            return $"{Username} ({EndPoint}) - {ConnectedAt:HH:mm:ss}";
        }
    }
}