using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TCP_Game_Client;

internal class MyTcpClient
{
    public static event Action<string>? OnLog;
    TcpClient? _client;
    NetworkStream? _stream;
    StreamReader? _reader;
    StreamWriter? _writer;

    public async Task ConnectClientToServerAsync(string url, int port)
    {
        try
        {
            _client = new TcpClient();
            IPAddress? ip;

            if (url == "localhost" || url == null)
            {
                ip = IPAddress.Parse("127.0.0.1");
            }
            else
            {
                ip = IPAddress.Parse(url);

            }
            

            await _client.ConnectAsync(ip, port);

            _stream = _client.GetStream();
            _reader = new StreamReader(_stream, Encoding.UTF8);
            _writer = new StreamWriter(_stream, Encoding.UTF8)
            {
                AutoFlush = true
            };
            OnLog?.Invoke($"Client has been connected to server {_client.Client.LocalEndPoint}");
            _ = Task.Run(ReceiveLoopAsync);
        }
        catch (Exception ex)
        {
            OnLog?.Invoke(ex.Message);
        }

    }
    private async Task ReceiveLoopAsync()
    {
        try
        {
            while (true)
            {
                var message = await _reader!.ReadLineAsync();

                if (message == null)
                {
                    Disconnect();
                    break;
                }

                OnLog?.Invoke($"Server: {message}");
            }
        }
        catch (Exception ex)
        {
            OnLog?.Invoke($"Error: {ex.Message}");
        }
    }
    public async Task SendAsync(string message)
    {
        if (_client == null || !_client.Connected || _stream == null || _reader == null || _writer == null)
        {
            OnLog?.Invoke("Not connected");
            Disconnect();
            return;
        }
        await _writer.WriteLineAsync(message);
    }


    private void Disconnect()
    {
        _client?.Close();
        _stream?.Close();
        _reader?.Close();
        _writer?.Close();

    }
}
