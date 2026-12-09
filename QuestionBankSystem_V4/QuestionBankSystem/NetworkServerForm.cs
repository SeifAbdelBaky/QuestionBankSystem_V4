using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuestionBankSystem
{
    public partial class NetworkServerForm : Form
    {
        private TcpListener? listener;
        private CancellationTokenSource? serverCancellation;
        private readonly List<TcpClient> connectedClients = new List<TcpClient>();
        private readonly object clientsLock = new object();

        public NetworkServerForm()
        {
            InitializeComponent();
            FormClosing += NetworkServerForm_FormClosing;
        }

        private async void StartServer_Click(object? sender, EventArgs e)
        {
            if (serverCancellation != null) return;

            int port = Decimal.ToInt32(numPort.Value);
            CancellationTokenSource runCancellation = new CancellationTokenSource();
            serverCancellation = runCancellation;

            try
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                numPort.Enabled = false;
                lblStatus.Text = "Status: Listening on port " + port;
                AddLog("Server started on port " + port);

                await AcceptClientsAsync(runCancellation.Token);
            }
            catch (SocketException) when (runCancellation.IsCancellationRequested)
            {
                // TcpListener.Stop() interrupts the pending accept during normal shutdown.
                AddLog("Listener stopped normally.");
            }
            catch (ObjectDisposedException) when (runCancellation.IsCancellationRequested)
            {
                AddLog("Listener stopped normally.");
            }
            catch (OperationCanceledException)
            {
                AddLog("Server operation cancelled.");
            }
            catch (SocketException ex)
            {
                AddLog("Socket error: " + ex.Message);
                MessageBox.Show("Unable to start or continue the server: " + ex.Message,
                    "TCP Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                AddLog("Server error: " + ex.Message);
                MessageBox.Show("Server error: " + ex.Message,
                    "TCP Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                try { listener?.Stop(); } catch { }
                listener = null;
                lock (clientsLock)
                {
                    foreach (TcpClient connectedClient in connectedClients)
                    {
                        try { connectedClient.Close(); } catch { }
                    }
                    connectedClients.Clear();
                }

                if (ReferenceEquals(serverCancellation, runCancellation))
                    serverCancellation = null;
                runCancellation.Dispose();

                if (!IsDisposed && !Disposing)
                {
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                    numPort.Enabled = true;
                    lblStatus.Text = "Status: Stopped";
                    RefreshClientList();
                }
            }
        }

        private async Task AcceptClientsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested && listener != null)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                lock (clientsLock) { connectedClients.Add(client); }
                RefreshClientList();
                AddLog("Client connected: " + client.Client.RemoteEndPoint);
                _ = HandleClientAsync(client, token);
            }
        }

        private async Task HandleClientAsync(TcpClient client, CancellationToken token)
        {
            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                {
                    while (!token.IsCancellationRequested && client.Connected)
                    {
                        string? request = await ReadLineAsync(stream, token);
                        if (request == null) break;
                        string[] parts = request.Split('|');
                        if (parts.Length != 3 || parts[0] != "GET")
                        {
                            await WriteLineAsync(stream, "ERROR|Invalid request", token);
                            continue;
                        }

                        string subject = NetworkProtocol.Decode(parts[1]);
                        string difficulty = NetworkProtocol.Decode(parts[2]);
                        DataTable questions = await Task.Run(() => DatabaseHelper.GetQuestionsForQuiz(subject, difficulty), token);
                        await WriteLineAsync(stream, "OK|" + questions.Rows.Count, token);

                        foreach (DataRow row in questions.Rows)
                        {
                            token.ThrowIfCancellationRequested();
                            string[] values = new string[]
                            {
                                Convert.ToString(row["QuestionID"]) ?? "0",
                                Convert.ToString(row["QuestionText"]) ?? "",
                                Convert.ToString(row["Subject"]) ?? "",
                                Convert.ToString(row["Difficulty"]) ?? "",
                                Convert.ToString(row["Option1"]) ?? "",
                                Convert.ToString(row["Option2"]) ?? "",
                                Convert.ToString(row["Option3"]) ?? "",
                                Convert.ToString(row["Option4"]) ?? ""
                            };
                            string line = "Q";
                            foreach (string value in values) line += "|" + NetworkProtocol.Encode(value);
                            await WriteLineAsync(stream, line, token);
                        }
                        await WriteLineAsync(stream, "END", token);
                        AddLog("Sent " + questions.Rows.Count + " question(s) to " + client.Client.RemoteEndPoint);
                    }
                }
            }
            catch (OperationCanceledException) { AddLog("Client operation cancelled."); }
            catch (IOException ex) { AddLog("Client disconnected: " + ex.Message); }
            catch (SocketException ex) { AddLog("Client socket error: " + ex.Message); }
            catch (Exception ex) { AddLog("Client handler error: " + ex.Message); }
            finally
            {
                lock (clientsLock) { connectedClients.Remove(client); }
                try { client.Close(); } catch { }
                RefreshClientList();
                AddLog("Client connection closed.");
            }
        }

        private static async Task<string?> ReadLineAsync(NetworkStream stream, CancellationToken token)
        {
            List<byte> bytes = new List<byte>();
            byte[] oneByte = new byte[1];
            while (true)
            {
                int read = await stream.ReadAsync(oneByte, 0, oneByte.Length, token);
                if (read == 0) return bytes.Count == 0 ? null : Encoding.UTF8.GetString(bytes.ToArray());
                if (oneByte[0] == (byte)'\n') break;
                if (oneByte[0] != (byte)'\r') bytes.Add(oneByte[0]);
                if (bytes.Count > 1024 * 1024) throw new IOException("Incoming message is too long.");
            }
            return Encoding.UTF8.GetString(bytes.ToArray());
        }

        private static async Task WriteLineAsync(NetworkStream stream, string message, CancellationToken token)
        {
            byte[] data = Encoding.UTF8.GetBytes(message + "\n");
            await stream.WriteAsync(data, 0, data.Length, token);
        }

        private void RefreshClientList()
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(RefreshClientList)); }
                catch (InvalidOperationException)
                {
                    // The form is closing, so no further UI update is required.
                    return;
                }
                return;
            }
            lstClients.Items.Clear();
            lock (clientsLock)
            {
                foreach (TcpClient client in connectedClients)
                {
                    try
                    {
                        if (client.Client.RemoteEndPoint != null) lstClients.Items.Add(client.Client.RemoteEndPoint.ToString());
                    }
                    catch (ObjectDisposedException ex)
                    {
                        lstLog.Items.Add(DateTime.Now.ToString("HH:mm:ss") + " - A client socket was already closed: " + ex.Message);
                    }
                }
            }
        }

        private void AddLog(string message)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string>(AddLog), message); }
                catch (InvalidOperationException)
                {
                    // The form is closing, so no further UI update is required.
                    return;
                }
                return;
            }
            lstLog.Items.Add(DateTime.Now.ToString("HH:mm:ss") + " - " + message);
            if (lstLog.Items.Count > 0) lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void StopServer_Click(object? sender, EventArgs e) { StopServer(); }

        private void StopServer()
        {
            CancellationTokenSource? currentCancellation = serverCancellation;
            if (currentCancellation == null) return;

            currentCancellation.Cancel();
            try { listener?.Stop(); } catch { }

            lock (clientsLock)
            {
                foreach (TcpClient client in connectedClients)
                {
                    try { client.Close(); } catch { }
                }
            }

            if (!IsDisposed && !Disposing)
            {
                lblStatus.Text = "Status: Stopping...";
                btnStop.Enabled = false;
            }
            AddLog("Server stop requested.");
        }

        private void NetworkServerForm_FormClosing(object? sender, FormClosingEventArgs e) { StopServer(); }
    }
}
