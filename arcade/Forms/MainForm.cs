using teste.sor.Factories;
using teste.sor.Services;
using teste.sor.Interfaces;

namespace teste.sor.Forms
{
    public partial class MainForm : Form
    {
        private readonly GameHistoryService _gameHistoryService;
        private IGame? _currentGame;

        public MainForm()
        {
            InitializeComponent();
            _gameHistoryService = new GameHistoryService();
            SetupForm();
        }

        private void SetupForm()
        {
            // Configurações do formulário
            this.Text = "🎮 Arcade Games - Projeto .NET 8";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.ForeColor = Color.White;

            // Criar controles
            CreateControls();
        }

        private void CreateControls()
        {
            // Título principal
            var lblTitle = new Label
            {
                Text = "🎮 BEM-VINDO AO ARCADE GAMES! 🎮",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Yellow,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(750, 50),
                Location = new Point(25, 20)
            };

            // Subtítulo
            var lblSubtitle = new Label
            {
                Text = "Escolha um jogo para começar:",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(750, 30),
                Location = new Point(25, 70)
            };

            // Botões dos jogos
            var btnJokenpo = CreateGameButton("1. 🪨 JOKENPO", "Pedra, Papel ou Tesoura", new Point(50, 120), 1);
            var btnForca = CreateGameButton("2. 💀 FORCA", "Adivinhe a palavra secreta", new Point(50, 180), 2);
            var btnParImpar = CreateGameButton("3. 🔢 PAR OU ÍMPAR", "Adivinhe se a soma será par ou ímpar", new Point(50, 240), 3);
            var btnSnake = CreateGameButton("4. 🐍 SNAKE", "Jogo da cobrinha - coma e cresça", new Point(50, 300), 4);

            // Botão de histórico
            var btnHistory = new Button
            {
                Text = "📊 VER HISTÓRICO",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 40),
                Location = new Point(50, 380),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnHistory.Click += BtnHistory_Click;

            // Botão de sair
            var btnExit = new Button
            {
                Text = "❌ SAIR",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 40),
                Location = new Point(270, 380),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExit.Click += (s, e) => this.Close();

            // Área de informações
            var lblInfo = new Label
            {
                Text = "Desenvolvido com Factory Method Pattern e DTOs\n.NET 8 Windows Forms",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(750, 40),
                Location = new Point(25, 440)
            };

            // Adicionar controles ao formulário
            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblSubtitle,
                btnJokenpo,
                btnForca,
                btnParImpar,
                btnSnake,
                btnHistory,
                btnExit,
                lblInfo
            });
        }

        private Button CreateGameButton(string text, string description, Point location, int gameNumber)
        {
            var button = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(350, 50),
                Location = location,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Tag = gameNumber
            };

            button.Click += (s, e) => StartGame(gameNumber);
            button.MouseEnter += (s, e) => button.BackColor = Color.FromArgb(40, 167, 69, 200);
            button.MouseLeave += (s, e) => button.BackColor = Color.FromArgb(40, 167, 69);

            // Tooltip com descrição
            var tooltip = new ToolTip();
            tooltip.SetToolTip(button, description);

            return button;
        }

        private void StartGame(int gameNumber)
        {
            try
            {
                _currentGame = GameFactory.CreateGame(gameNumber);
                
                // Criar e mostrar o formulário do jogo
                var gameForm = new GameForm(_currentGame, _gameHistoryService);
                gameForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao iniciar o jogo: {ex.Message}", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHistory_Click(object? sender, EventArgs e)
        {
            var historyForm = new HistoryForm(_gameHistoryService);
            historyForm.ShowDialog();
        }
    }
}
