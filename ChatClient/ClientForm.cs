using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class ClientForm : Form
    {
        private Panel topbar;
        private Panel sidebar;
        private Panel chatPanel;
        private Panel bottomPanel;

        private Label lblStatus;
        private TextBox txtUsername;
        private TextBox txtIpAddress;
        private TextBox txtPort;
        private Button btnConnect;
        private Button btnDisconnect;

        private ListBox lstMessages;
        private TextBox txtMessage;
        private Button btnSend;

        private TcpClient _client;
        private StreamReader _reader;
        private StreamWriter _writer;
        private bool _isConnected;

        public ClientForm()
        {
            InitializeComponent();
            BuildInterface();
            FormClosing += (s, e) => Disconnect();
        }

        private void BuildInterface()
        {
            Text = "NEXUS CHAT CLIENT";
            Size = new Size(1000, 680);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            topbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            Label title = new Label
            {
                Text = "💬  NEXUS CHAT CLIENT",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(25, 18),
                AutoSize = true
            };

            lblStatus = new Label
            {
                Text = "● DISCONNECTED",
                ForeColor = Color.OrangeRed,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Right,
                Width = 200,
                TextAlign = ContentAlignment.MiddleCenter
            };

            topbar.Controls.Add(title);
            topbar.Controls.Add(lblStatus);

            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(17, 24, 39)
            };

            Label sideTitle = new Label
            {
                Text = "CONNECTION SETTINGS",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 25),
                AutoSize = true
            };

            Label lblUser = new Label { Text = "Username", Location = new Point(20, 70), AutoSize = true, ForeColor = Color.LightGray };
            txtUsername = new TextBox
            {
                Text = "Pelin",
                Location = new Point(20, 95),
                Size = new Size(200, 28),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblIp = new Label { Text = "Server IP", Location = new Point(20, 140), AutoSize = true, ForeColor = Color.LightGray };
            txtIpAddress = new TextBox
            {
                Text = "127.0.0.1",
                Location = new Point(20, 165),
                Size = new Size(200, 28),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPort = new Label { Text = "Port", Location = new Point(20, 210), AutoSize = true, ForeColor = Color.LightGray };
            txtPort = new TextBox
            {
                Text = "5000",
                Location = new Point(20, 235),
                Size = new Size(200, 28),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnConnect = new Button
            {
                Text = "🔗  Connect",
                Location = new Point(20, 295),
                Size = new Size(200, 42),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnDisconnect = new Button
            {
                Text = "✖  Disconnect",
                Location = new Point(20, 350),
                Size = new Size(200, 42),
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };

            sidebar.Controls.AddRange(new Control[]
            {
                sideTitle, lblUser, txtUsername, lblIp, txtIpAddress,
                lblPort, txtPort, btnConnect, btnDisconnect
            });

            // Alt Mesaj Gönderme Paneli (Ölçekleme uyumlu TableLayoutPanel)
            bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(17, 24, 39),
                Padding = new Padding(20, 15, 20, 15)
            };

            TableLayoutPanel inputLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));

            txtMessage = new TextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                Enabled = false,
                Margin = new Padding(0, 2, 10, 0)
            };

            btnSend = new Button
            {
                Text = "Send  ➤",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };

            txtMessage.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && btnSend.Enabled)
                {
                    e.SuppressKeyPress = true;
                    await SendMessageAsync();
                }
            };

            inputLayout.Controls.Add(txtMessage, 0, 0);
            inputLayout.Controls.Add(btnSend, 1, 0);
            bottomPanel.Controls.Add(inputLayout);

            chatPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(15, 23, 42)
            };

            lstMessages = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.None
            };

            chatPanel.Controls.Add(lstMessages);

            Controls.Add(chatPanel);
            Controls.Add(bottomPanel);
            Controls.Add(sidebar);
            Controls.Add(topbar);

            btnConnect.Click += async (s, e) => await ConnectAsync();
            btnDisconnect.Click += (s, e) => Disconnect();
            btnSend.Click += async (s, e) => await SendMessageAsync();
        }

        private async Task ConnectAsync()
        {
            string username = txtUsername.Text.Trim();
            string ip = txtIpAddress.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPort.Text.Trim(), out int port))
            {
                MessageBox.Show("Geçerli bir port numarası girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnConnect.Enabled = false;
                _client = new TcpClient();
                await _client.ConnectAsync(ip, port);

                var stream = _client.GetStream();
                _reader = new StreamReader(stream);
                _writer = new StreamWriter(stream) { AutoFlush = true };

                await _writer.WriteLineAsync($"JOIN:{username}");

                _isConnected = true;
                SetConnectionState(true);
                AddMessage("Sunucuya başarıyla bağlanıldı.");

                _ = ReceiveMessagesAsync();
            }
            catch (Exception ex)
            {
                btnConnect.Enabled = true;
                MessageBox.Show($"Sunucuya bağlanılamadı:\n{ex.Message}", "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ReceiveMessagesAsync()
        {
            try
            {
                string line;
                while (_isConnected && (line = await _reader.ReadLineAsync()) != null)
                {
                    AddMessage(line);
                }
            }
            catch
            {
                // Bağlantı koptuğunda finally bloğu devralır
            }
            finally
            {
                if (_isConnected)
                {
                    Disconnect();
                    AddMessage("Sunucu ile bağlantı kesildi.");
                }
            }
        }

        private async Task SendMessageAsync()
        {
            string text = txtMessage.Text.Trim();
            if (!_isConnected || string.IsNullOrEmpty(text)) return;

            try
            {
                await _writer.WriteLineAsync(text);
                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Mesaj gönderilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Disconnect();
            }
        }

        private void Disconnect()
        {
            _isConnected = false;
            try { _reader?.Close(); } catch { }
            try { _writer?.Close(); } catch { }
            try { _client?.Close(); } catch { }

            SetConnectionState(false);
        }

        private void SetConnectionState(bool connected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<bool>(SetConnectionState), connected);
                return;
            }

            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            txtUsername.Enabled = !connected;
            txtIpAddress.Enabled = !connected;
            txtPort.Enabled = !connected;
            txtMessage.Enabled = connected;
            btnSend.Enabled = connected;

            lblStatus.Text = connected ? "● CONNECTED" : "● DISCONNECTED";
            lblStatus.ForeColor = connected ? Color.FromArgb(16, 185, 129) : Color.OrangeRed;
        }

        private void AddMessage(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AddMessage), text);
                return;
            }

            lstMessages.Items.Add($"[{DateTime.Now:HH:mm:ss}] {text}");
            lstMessages.TopIndex = lstMessages.Items.Count - 1;
        }
    }
}