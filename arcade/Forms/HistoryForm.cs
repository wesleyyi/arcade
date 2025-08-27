using teste.sor.Services;
using teste.sor.Models.DTOs;

namespace teste.sor.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly GameHistoryService _gameHistoryService;
        private DataGridView _dgvHistory;
        private Label _lblStats;

        public HistoryForm(GameHistoryService gameHistoryService)
        {
            _gameHistoryService = gameHistoryService;
            
            InitializeComponent();
            SetupForm();
            
            CreateHistoryInterface();
            LoadHistoryData();
        }

        private void SetupForm()
        {
            this.Text = "📊 Histórico de Jogos";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void CreateHistoryInterface()
        {
            // Título
            var lblTitle = new Label
            {
                Text = "📊 HISTÓRICO DE JOGOS 📊",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Yellow,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(850, 40),
                Location = new Point(25, 20)
            };

            // DataGridView para o histórico
            _dgvHistory = new DataGridView
            {
                Size = new Size(850, 400),
                Location = new Point(25, 70),
                BackgroundColor = Color.FromArgb(30, 30, 33),
                ForeColor = Color.White,
                GridColor = Color.FromArgb(60, 60, 63),
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            // Configurar colunas
            _dgvHistory.Columns.Add("PlayerName", "Jogador");
            _dgvHistory.Columns.Add("GameDate", "Data/Hora");
            _dgvHistory.Columns.Add("Score", "Pontuação");
            _dgvHistory.Columns.Add("Result", "Resultado");
            _dgvHistory.Columns.Add("GameType", "Tipo de Jogo");
            _dgvHistory.Columns.Add("Details", "Detalhes");

            // Estilizar DataGridView
            _dgvHistory.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            _dgvHistory.DefaultCellStyle.ForeColor = Color.White;
            _dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
            _dgvHistory.DefaultCellStyle.SelectionForeColor = Color.White;
            _dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 63);
            _dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Estatísticas
            _lblStats = new Label
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Cyan,
                Size = new Size(850, 60),
                Location = new Point(25, 480),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Botão fechar
            var btnClose = new Button
            {
                Text = "❌ FECHAR",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(120, 40),
                Location = new Point(755, 480),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClose.Click += (s, e) => this.Close();

            // Adicionar controles
            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                _dgvHistory,
                _lblStats,
                btnClose
            });
        }

        private void LoadHistoryData()
        {
            var games = _gameHistoryService.GetAllGames();
            
            _dgvHistory.Rows.Clear();

            foreach (var game in games)
            {
                string gameType = GetGameType(game);
                string details = GetGameDetails(game);
                string result = game.IsWinner ? "VITÓRIA" : "DERROTA";

                _dgvHistory.Rows.Add(
                    game.PlayerName,
                    game.GameDate.ToString("dd/MM/yyyy HH:mm:ss"),
                    game.Score,
                    result,
                    gameType,
                    details
                );
            }

            // Atualizar estatísticas
            UpdateStatistics();
        }

        private string GetGameType(GameDTO game)
        {
            return game switch
            {
                JokenpoDTO => "Jokenpo",
                ForcaDTO => "Forca",
                ParOuImparDTO => "Par ou Ímpar",
                _ => "Desconhecido"
            };
        }

        private string GetGameDetails(GameDTO game)
        {
            return game switch
            {
                JokenpoDTO jokenpo => $"{jokenpo.PlayerChoice} vs {jokenpo.ComputerChoice}",
                ForcaDTO forca => $"Palavra: {forca.Word}",
                ParOuImparDTO parImpar => $"{parImpar.PlayerChoice} ({parImpar.Sum})",
                _ => ""
            };
        }

        private void UpdateStatistics()
        {
            var totalGames = _gameHistoryService.GetAllGames().Count;
            var winningGames = _gameHistoryService.GetWinningGames().Count;
            var totalScore = _gameHistoryService.GetTotalScore();
            var averageScore = _gameHistoryService.GetAverageScore();

            _lblStats.Text = $"📈 ESTATÍSTICAS: " +
                           $"Total de jogos: {totalGames} | " +
                           $"Vitórias: {winningGames} | " +
                           $"Derrotas: {totalGames - winningGames} | " +
                           $"Pontuação total: {totalScore} | " +
                           $"Pontuação média: {averageScore:F1}";
        }
    }
}
