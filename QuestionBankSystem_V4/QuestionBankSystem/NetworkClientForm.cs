using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuestionBankSystem
{
    public partial class NetworkClientForm : Form
    {
        private TcpClient? client;
        private NetworkStream? stream;
        private CancellationTokenSource? receiveCancellation;

        public NetworkClientForm()
        {
            InitializeComponent();
            FormClosing += NetworkClientForm_FormClosing;
        }

        private async void Connect_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHost.Text) || txtHost.Text.Contains("|"))
            {
                MessageBox.Show("Enter a valid server host or IP address."); return;
            }
            btnConnect.Enabled = false;
            lblStatus.Text = "Status: Connecting...";
            try
            {
                client = new TcpClient();
                await client.ConnectAsync(txtHost.Text.Trim(), Decimal.ToInt32(numPort.Value));
                stream = client.GetStream();
                receiveCancellation = new CancellationTokenSource();
                btnConnect.Enabled = false; btnDisconnect.Enabled = true; btnRequest.Enabled = true;
                lblStatus.Text = "Status: Connected";
                _ = ReceiveLoopAsync(receiveCancellation.Token);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message);
                Disconnect();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to connect: " + ex.Message);
                Disconnect();
            }
        }

        private async void Request_Click(object? sender, EventArgs e)
        {
            if (stream == null) return;
            if (string.IsNullOrWhiteSpace(cmbSubject.Text) || cmbDifficulty.SelectedItem == null)
            {
                MessageBox.Show("Select a subject and difficulty."); return;
            }
            btnRequest.Enabled = false;
            try
            {
                string request = NetworkProtocol.CreateQuestionRequest(cmbSubject.Text.Trim(), cmbDifficulty.Text);
                await SendLineAsync(request, receiveCancellation?.Token ?? CancellationToken.None);
                lstQuestions.Items.Add("Request sent: " + cmbSubject.Text + " / " + cmbDifficulty.Text);
            }
            catch (Exception ex) { MessageBox.Show("Send error: " + ex.Message); Disconnect(); }
            finally { if (!IsDisposed && !IsClosing) btnRequest.Enabled = stream != null; }
        }

        private async Task ReceiveLoopAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && stream != null)
                {
                    string? line = await ReadLineAsync(stream, token);
                    if (line == null) break;
                    if (line.StartsWith("OK|", StringComparison.Ordinal))
                    {
                        AddQuestionLine("Server returned " + line.Substring(3) + " question(s):");
                    }
                    else if (line.StartsWith("Q|", StringComparison.Ordinal))
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 9)
                        {
                            string question = NetworkProtocol.Decode(parts[2]);
                            string subject = NetworkProtocol.Decode(parts[3]);
                            string difficulty = NetworkProtocol.Decode(parts[4]);
                            string option1 = NetworkProtocol.Decode(parts[5]);
                            string option2 = NetworkProtocol.Decode(parts[6]);
                            string option3 = NetworkProtocol.Decode(parts[7]);
                            string option4 = NetworkProtocol.Decode(parts[8]);
                            AddQuestionLine("Q" + NetworkProtocol.Decode(parts[1]) + " - " + question + " [" + subject + " / " + difficulty + "]");
                            AddQuestionLine("   1) " + option1 + "   2) " + option2 + "   3) " + option3 + "   4) " + option4);
                        }
                    }
                    else if (line == "END") AddQuestionLine("--- End of response ---");
                    else if (line.StartsWith("ERROR|", StringComparison.Ordinal)) AddQuestionLine(line);
                }
            }
            catch (OperationCanceledException) { AddQuestionLine("Receive operation cancelled."); }
            catch (IOException ex) { AddQuestionLine("Connection closed: " + ex.Message); }
            catch (SocketException ex) { AddQuestionLine("Network error: " + ex.Message); }
            catch (Exception ex) { AddQuestionLine("Receive error: " + ex.Message); }
            finally
            {
                if (!IsDisposed && !IsClosing) Disconnect();
            }
        }

        private bool IsClosing;

        private async Task SendLineAsync(string message, CancellationToken token)
        {
            if (stream == null) throw new IOException("Not connected.");
            byte[] data = Encoding.UTF8.GetBytes(message + "\n");
            await stream.WriteAsync(data, 0, data.Length, token);
        }

        private static async Task<string?> ReadLineAsync(NetworkStream networkStream, CancellationToken token)
        {
            System.Collections.Generic.List<byte> bytes = new System.Collections.Generic.List<byte>();
            byte[] oneByte = new byte[1];
            while (true)
            {
                int read = await networkStream.ReadAsync(oneByte, 0, oneByte.Length, token);
                if (read == 0) return bytes.Count == 0 ? null : Encoding.UTF8.GetString(bytes.ToArray());
                if (oneByte[0] == (byte)'\n') break;
                if (oneByte[0] != (byte)'\r') bytes.Add(oneByte[0]);
                if (bytes.Count > 1024 * 1024) throw new IOException("Incoming message is too long.");
            }
            return Encoding.UTF8.GetString(bytes.ToArray());
        }

        private void AddQuestionLine(string message)
        {
            if (IsDisposed || IsClosing || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string>(AddQuestionLine), message); }
                catch (InvalidOperationException) { /* The form is closing. */ }
                return;
            }
            lstQuestions.Items.Add(message);
            if (lstQuestions.Items.Count > 0) lstQuestions.TopIndex = lstQuestions.Items.Count - 1;
        }

        private void Disconnect_Click(object? sender, EventArgs e) { Disconnect(); }

        private void Disconnect()
        {
            receiveCancellation?.Cancel();
            try { stream?.Close(); } catch { }
            try { client?.Close(); } catch { }
            stream = null; client = null;
            receiveCancellation?.Dispose(); receiveCancellation = null;
            if (!IsDisposed && !IsClosing)
            {
                btnConnect.Enabled = true; btnDisconnect.Enabled = false; btnRequest.Enabled = false;
                lblStatus.Text = "Status: Disconnected";
            }
        }

        private void NetworkClientForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            IsClosing = true;
            Disconnect();
        }
    }
}
