using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatServer
{
    public partial class ServerForm : Form
    {
        private Panel sidebar;
        private Panel topbar;
        private Panel clientsPanel;
        private Panel logPanel;
        private Label lblStatus;
        private Label lblClientCount;
        private ListBox lstClients;
        private ListBox lstLogs;
        private Button btnStart;
        private Button btnStop;

        private TcpListener _listener;
        private bool _isRunning;
        private readonly List<ConnectedClient> _clients = new List<ConnectedClient>();
        private readonly object _lock = new object();
        private const int Port = 5000;

        public ServerForm()
        {
            InitializeComponent();
            BuildInterface();
            FormClosing += (s, e) => StopServer();
        }

        private void BuildInterface()
        {
            Text = "NEXUS CHAT SERVER";
            Size = new Size(1100, 700);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            topbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            Label title = new Label
            {
                Text = "◉  NEXUS CHAT SERVER",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(25, 20),
                AutoSize = true
            };

            lblStatus = new Label
            {
                Text = "● SERVER OFFLINE",
                ForeColor = Color.OrangeRed,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(780, 27),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            topbar.Controls.Add(title);
            topbar.Controls.Add(lblStatus);

            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = Color.FromArgb(17, 24, 39)
            };

            Label sideTitle = new Label
            {
                Text = "SERVER CONTROL",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(25, 35),
                AutoSize = true
            };

            btnStart = new Button
            {
                Text = "▶  Start Server",
                Location = new Point(25, 100),
                Size = new Size(185, 45),
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnStop = new Button
            {
                Text = "■  Stop Server",
                Location = new Point(25, 160),
                Size = new Size(185, 45),
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };

            Label portTitle = new Label
            {
                Text = "SERVER PORT",
                ForeColor = Color.Gray,
                Location = new Point(25, 260),
                AutoSize = true
            };

            Label portValue = new Label
            {
                Text = Port.ToString(),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Location = new Point(25, 290),
                AutoSize = true
            };

            lblClientCount = new Label
            {
                Text = "CONNECTED CLIENTS\n0",
                ForeColor = Color.White,
                Location = new Point(25, 380),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            sidebar.Controls.AddRange(new Control[]
            {
                sideTitle, btnStart, btnStop, portTitle,
                portValue, lblClientCount
            });

            clientsPanel = new Panel
            {
                Location = new Point(275, 110),
                Size = new Size(350, 480),
                BackColor = Color.FromArgb(30, 41, 59),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom
            };

            Label clientsTitle = new Label
            {
                Text = "CONNECTED CLIENTS",
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            lstClients = new ListBox
            {
                Location = new Point(20, 65),
                Size = new Size(310, 380),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            clientsPanel.Controls.Add(clientsTitle);
            clientsPanel.Controls.Add(lstClients);

            logPanel = new Panel
            {
                Location = new Point(650, 110),
                Size = new Size(400, 480),
                BackColor = Color.FromArgb(30, 41, 59),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            Label logTitle = new Label
            {
                Text = "SERVER ACTIVITY",
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            lstLogs = new ListBox
            {
                Location = new Point(20, 65),
                Size = new Size(360, 380),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(148, 163, 184),
                BorderStyle = BorderStyle.None
            };

            logPanel.Controls.Add(logTitle);
            logPanel.Controls.Add(lstLogs);

            Controls.Add(topbar);
            Controls.Add(sidebar);
            Controls.Add(clientsPanel);
            Controls.Add(logPanel);

            btnStart.Click += async (s, e) => await StartServerAsync();
            btnStop.Click += (s, e) => StopServer();
        }

        private async Task StartServerAsync()
        {
            try
            {
                _listener = new TcpListener(IPAddress.Any, Port);
                _listener.Start();
                _isRunning = true;

                btnStart.Enabled = false;
                btnStop.Enabled = true;
                lblStatus.Text = "● SERVER ONLINE";
                lblStatus.ForeColor = Color.FromArgb(16, 185, 129);
                AddLog($"Sunucu başlatıldı. Port {Port} dinleniyor...");

                while (_isRunning)
                {
                    TcpClient tcpClient = await _listener.AcceptTcpClientAsync();
                    _ = HandleClientAsync(tcpClient);
                }
            }
            catch (ObjectDisposedException)
            {
                // Sunucu normal durdurulduğunda tetiklenir
            }
            catch (Exception ex)
            {
                if (_isRunning)
                {
                    AddLog($"Sunucu hatası: {ex.Message}");
                    MessageBox.Show($"Sunucu başlatılamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task HandleClientAsync(TcpClient tcpClient)
        {
            ConnectedClient client = null;
            try
            {
                client = new ConnectedClient(tcpClient);
                string firstLine = await client.Reader.ReadLineAsync();

                if (string.IsNullOrWhiteSpace(firstLine))
                {
                    client.Close();
                    return;
                }

                client.Username = firstLine.StartsWith("JOIN:")
                    ? firstLine.Substring(5).Trim()
                    : firstLine.Trim();

                lock (_lock)
                {
                    _clients.Add(client);
                }

                UpdateClientList();
                AddLog($"{client.Username} bağlandı ({client.EndPoint}).");
                await BroadcastMessageAsync($"[Sistem] {client.Username} sohbete katıldı.");

                string message;
                while (_isRunning && (message = await client.Reader.ReadLineAsync()) != null)
                {
                    AddLog($"{client.Username}: {message}");
                    await BroadcastMessageAsync($"{client.Username}: {message}");
                }
            }
            catch (Exception)
            {
                // İstemci bağlantıyı aniden kestiğinde oluşur
            }
            finally
            {
                if (client != null)
                {
                    bool removed;
                    lock (_lock)
                    {
                        removed = _clients.Remove(client);
                    }

                    client.Close();

                    if (removed)
                    {
                        UpdateClientList();
                        AddLog($"{client.Username} ayrıldı.");
                        await BroadcastMessageAsync($"[Sistem] {client.Username} sohbetten ayrıldı.");
                    }
                }
            }
        }

        private async Task BroadcastMessageAsync(string message)
        {
            List<ConnectedClient> snapshot;
            lock (_lock)
            {
                snapshot = new List<ConnectedClient>(_clients);
            }

            foreach (var c in snapshot)
            {
                try
                {
                    await c.Writer.WriteLineAsync(message);
                }
                catch { }
            }
        }

        private void StopServer()
        {
            _isRunning = false;
            try { _listener?.Stop(); } catch { }

            lock (_lock)
            {
                foreach (var c in _clients)
                {
                    c.Close();
                }
                _clients.Clear();
            }

            UpdateClientList();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            lblStatus.Text = "● SERVER OFFLINE";
            lblStatus.ForeColor = Color.OrangeRed;
            AddLog("Sunucu durduruldu.");
        }

        private void UpdateClientList()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(UpdateClientList));
                return;
            }

            lstClients.Items.Clear();
            lock (_lock)
            {
                foreach (var c in _clients)
                {
                    lstClients.Items.Add(c.ToString());
                }
                lblClientCount.Text = $"CONNECTED CLIENTS\n{_clients.Count}";
            }
        }

        private void AddLog(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AddLog), message);
                return;
            }

            lstLogs.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
            lstLogs.TopIndex = lstLogs.Items.Count - 1;
        }
    }
}