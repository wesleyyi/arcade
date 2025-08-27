using teste.sor.Interfaces;
using teste.sor.Services;
using teste.sor.Models.DTOs;
using teste.sor.Games;

namespace teste.sor.Forms
{
    public partial class GameForm : Form
    {
        private readonly IGame _game;
        private readonly GameHistoryService _gameHistoryService;
        private Panel _gamePanel;
        private TextBox _txtPlayerName;
        private Button _btnStart;
        private Button _btnBack;

        public GameForm(IGame game, GameHistoryService gameHistoryService)
        {
            _game = game;
            _gameHistoryService = gameHistoryService;
            
            InitializeComponent();
            SetupForm();
            
            CreateGameInterface();
        }

        private void SetupForm()
        {
            this.Text = $"🎮 {_game.Name}";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void CreateGameInterface()
        {
            // Título do jogo
            var lblGameTitle = new Label
            {
                Text = $"🎮 {_game.Name.ToUpper()} 🎮",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Yellow,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(650, 40),
                Location = new Point(25, 20)
            };

            // Descrição do jogo
            var lblDescription = new Label
            {
                Text = _game.Description,
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(650, 30),
                Location = new Point(25, 60)
            };

            // Campo para nome do jogador
            var lblPlayerName = new Label
            {
                Text = "Digite seu nome:",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.White,
                Size = new Size(150, 25),
                Location = new Point(25, 110)
            };

            _txtPlayerName = new TextBox
            {
                Font = new Font("Segoe UI", 12),
                Size = new Size(200, 30),
                Location = new Point(25, 140),
                BackColor = Color.FromArgb(60, 60, 63),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Botão iniciar jogo
            _btnStart = new Button
            {
                Text = "🎯 INICIAR JOGO",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(150, 40),
                Location = new Point(250, 135),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnStart.Click += BtnStart_Click;

            // Botão voltar
            _btnBack = new Button
            {
                Text = "⬅️ VOLTAR",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(120, 40),
                Location = new Point(420, 135),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnBack.Click += (s, e) => this.Close();

            // Painel do jogo
            _gamePanel = new Panel
            {
                Size = new Size(650, 300),
                Location = new Point(25, 190),
                BackColor = Color.FromArgb(30, 30, 33),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Adicionar controles
            this.Controls.AddRange(new Control[]
            {
                lblGameTitle,
                lblDescription,
                lblPlayerName,
                _txtPlayerName,
                _btnStart,
                _btnBack,
                _gamePanel
            });
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtPlayerName.Text))
            {
                MessageBox.Show("Por favor, digite seu nome!", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Desabilitar controles de entrada
            _txtPlayerName.Enabled = false;
            _btnStart.Enabled = false;

            // Criar interface específica do jogo
            CreateSpecificGameInterface();
        }

        private void CreateSpecificGameInterface()
        {
            _gamePanel.Controls.Clear();

            switch (_game)
            {
                case var jokenpo when jokenpo.GetType().Name == "JokenpoGame":
                    CreateJokenpoInterface();
                    break;
                case var forca when forca.GetType().Name == "ForcaGame":
                    CreateForcaInterface();
                    break;
                case var parImpar when parImpar.GetType().Name == "ParOuImparGame":
                    CreateParImparInterface();
                    break;
                case var snake when snake.GetType().Name == "SnakeGame":
                    CreateSnakeInterface();
                    break;
            }
        }

        private void CreateJokenpoInterface()
        {
            var lblRules = new Label
            {
                Text = "Escolha: Pedra, Papel ou Tesoura",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Yellow,
                Size = new Size(600, 30),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnPedra = CreateChoiceButton("🪨 PEDRA", new Point(50, 60), 1);
            var btnPapel = CreateChoiceButton("📄 PAPEL", new Point(250, 60), 2);
            var btnTesoura = CreateChoiceButton("✂️ TESOURA", new Point(450, 60), 3);

            var lblResult = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(600, 100),
                Location = new Point(25, 120),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _gamePanel.Controls.AddRange(new Control[] { lblRules, btnPedra, btnPapel, btnTesoura, lblResult });

            // Eventos dos botões
            btnPedra.Click += (s, e) => PlayJokenpo(1, lblResult);
            btnPapel.Click += (s, e) => PlayJokenpo(2, lblResult);
            btnTesoura.Click += (s, e) => PlayJokenpo(3, lblResult);
        }

        private void CreateForcaInterface()
        {
            var lblRules = new Label
            {
                Text = "Digite uma letra para adivinhar a palavra:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Yellow,
                Size = new Size(600, 30),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var txtLetter = new TextBox
            {
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Size = new Size(50, 30),
                Location = new Point(300, 60),
                MaxLength = 1,
                TextAlign = HorizontalAlignment.Center,
                BackColor = Color.FromArgb(60, 60, 63),
                ForeColor = Color.White
            };

            var btnGuess = new Button
            {
                Text = "🔍 ADIVINHAR",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(370, 58),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var lblWord = new Label
            {
                Text = "",
                Font = new Font("Courier New", 18, FontStyle.Bold),
                ForeColor = Color.Cyan,
                Size = new Size(600, 40),
                Location = new Point(25, 110),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblAttempts = new Label
            {
                Text = "Tentativas restantes: 6",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Orange,
                Size = new Size(600, 30),
                Location = new Point(25, 160),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblUsedLetters = new Label
            {
                Text = "Letras usadas:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.LightGray,
                Size = new Size(600, 25),
                Location = new Point(25, 200),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblResult = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(600, 60),
                Location = new Point(25, 230),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _gamePanel.Controls.AddRange(new Control[] 
            { 
                lblRules, txtLetter, btnGuess, lblWord, lblAttempts, lblUsedLetters, lblResult 
            });

            // Inicializar jogo da forca
            InitializeForcaGame(lblWord, lblAttempts, lblUsedLetters, lblResult, txtLetter, btnGuess);
        }

        private void CreateParImparInterface()
        {
            var lblRules = new Label
            {
                Text = "Escolha par ou ímpar e um número:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Yellow,
                Size = new Size(600, 30),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnPar = CreateChoiceButton("🔢 PAR", new Point(150, 60), 1);
            var btnImpar = CreateChoiceButton("🔢 ÍMPAR", new Point(350, 60), 2);

            var lblNumber = new Label
            {
                Text = "Seu número (0-10):",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.White,
                Size = new Size(150, 25),
                Location = new Point(50, 120)
            };

            var numPlayerNumber = new NumericUpDown
            {
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(80, 30),
                Location = new Point(220, 115),
                Minimum = 0,
                Maximum = 10,
                Value = 5,
                BackColor = Color.FromArgb(60, 60, 63),
                ForeColor = Color.White
            };

            var btnPlay = new Button
            {
                Text = "🎯 JOGAR",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(320, 113),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var lblResult = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(600, 100),
                Location = new Point(25, 170),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _gamePanel.Controls.AddRange(new Control[] 
            { 
                lblRules, btnPar, btnImpar, lblNumber, numPlayerNumber, btnPlay, lblResult 
            });

            // Eventos
            btnPar.Click += (s, e) => PlayParImpar("par", (int)numPlayerNumber.Value, lblResult);
            btnImpar.Click += (s, e) => PlayParImpar("ímpar", (int)numPlayerNumber.Value, lblResult);
            btnPlay.Click += (s, e) => PlayParImpar("par", (int)numPlayerNumber.Value, lblResult);
        }

        private void CreateSnakeInterface()
        {
            var lblRules = new Label
            {
                Text = "Clique em JOGAR para iniciar o jogo da cobrinha:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Yellow,
                Size = new Size(600, 30),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblControls = new Label
            {
                Text = "Controles: Use as setas do teclado para mover a cobra",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.LightGray,
                Size = new Size(600, 25),
                Location = new Point(25, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnPlay = new Button
            {
                Text = "🐍 JOGAR SNAKE",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(200, 50),
                Location = new Point(250, 80),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var lblResult = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(600, 150),
                Location = new Point(25, 150),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _gamePanel.Controls.AddRange(new Control[] { lblRules, lblControls, btnPlay, lblResult });

            btnPlay.Click += (s, e) => PlaySnake(lblResult);
        }

        private Button CreateChoiceButton(string text, Point location, int tag)
        {
            return new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(150, 40),
                Location = location,
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Tag = tag
            };
        }

        // Implementações específicas dos jogos
        private void PlayJokenpo(int choice, Label resultLabel)
        {
            var random = new Random();
            var computerChoice = random.Next(1, 4);
            
            string result = DetermineJokenpoWinner(choice, computerChoice);
            string playerChoiceName = GetChoiceName(choice);
            string computerChoiceName = GetChoiceName(computerChoice);
            
            resultLabel.Text = $"Você: {playerChoiceName}\nComputador: {computerChoiceName}\n\n{result}";
            
            // Salvar resultado corrigido
            SaveJokenpoGameResult(choice, computerChoice, result, playerChoiceName, computerChoiceName);
        }

        private void InitializeForcaGame(Label lblWord, Label lblAttempts, Label lblUsedLetters, 
                                       Label lblResult, TextBox txtLetter, Button btnGuess)
        {
            var words = new[] { "PROGRAMACAO", "COMPUTADOR", "ALGORITMO", "INTERFACE", "DATABASE",
                               "FRAMEWORK", "VARIABLE", "FUNCTION", "CLASS", "OBJECT" };
            var random = new Random();
            var word = words[random.Next(words.Length)];
            var hiddenWord = new string('_', word.Length);
            var attemptsLeft = 6;
            var usedLetters = new List<char>();

            lblWord.Text = string.Join(" ", hiddenWord.ToCharArray());
            lblAttempts.Text = $"Tentativas restantes: {attemptsLeft}";

            btnGuess.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(txtLetter.Text)) return;

                var letter = txtLetter.Text.ToUpper()[0];
                txtLetter.Clear();

                if (usedLetters.Contains(letter))
                {
                    MessageBox.Show($"Você já usou a letra '{letter}'!");
                    return;
                }

                usedLetters.Add(letter);
                lblUsedLetters.Text = $"Letras usadas: {string.Join(", ", usedLetters)}";

                if (word.Contains(letter))
                {
                    var newHidden = hiddenWord.ToCharArray();
                    for (int i = 0; i < word.Length; i++)
                    {
                        if (word[i] == letter) newHidden[i] = letter;
                    }
                    hiddenWord = new string(newHidden);
                    lblWord.Text = string.Join(" ", hiddenWord.ToCharArray());

                    if (hiddenWord == word)
                    {
                        lblResult.Text = $"🎉 PARABÉNS! Você venceu!\nPalavra: {word}";
                        SaveForcaGameResult(100 - (usedLetters.Count * 5), true, word, usedLetters.Count);
                        btnGuess.Enabled = false;
                    }
                }
                else
                {
                    attemptsLeft--;
                    lblAttempts.Text = $"Tentativas restantes: {attemptsLeft}";

                    if (attemptsLeft <= 0)
                    {
                        lblResult.Text = $"💀 GAME OVER!\nA palavra era: {word}";
                        SaveForcaGameResult(0, false, word, usedLetters.Count);
                        btnGuess.Enabled = false;
                    }
                }
            };
        }

        private void PlayParImpar(string choice, int playerNumber, Label resultLabel)
        {
            var random = new Random();
            var computerNumber = random.Next(0, 11);
            var sum = playerNumber + computerNumber;
            var isSumEven = sum % 2 == 0;
            var playerWins = (isSumEven && choice == "par") || (!isSumEven && choice == "ímpar");

            var result = playerWins ? "Você Venceu!" : "Computador Venceu!";
            var sumType = isSumEven ? "PAR" : "ÍMPAR";

            resultLabel.Text = $"Você escolheu: {choice}\n" +
                              $"Seu número: {playerNumber}\n" +
                              $"Computador: {computerNumber}\n" +
                              $"Soma: {sum} ({sumType})\n\n" +
                              $"Resultado: {result}";

            SaveParImparGameResult(choice, playerNumber, computerNumber, sum, result, playerWins);
        }

        private void PlaySnake(Label resultLabel)
        {
            // Criar e mostrar o jogo Snake visual
            var snakeGame = new SnakeVisualGame(_txtPlayerName.Text);
            snakeGame.ShowDialog();

            // Obter resultado do jogo
            var gameResult = snakeGame.GetGameResult();
            
            // Mostrar resultado no label
            resultLabel.Text = $"🎯 RESULTADO:\n";
            resultLabel.Text += $"Tamanho final: {gameResult.SnakeLength}\n";
            resultLabel.Text += $"Comida comida: {gameResult.FoodEaten}\n";
            resultLabel.Text += $"Resultado: {gameResult.Result}\n";
            resultLabel.Text += $"Pontuação: {gameResult.Score} pontos";

            // Salvar resultado
            _gameHistoryService.AddGame(gameResult);
        }

        private string DetermineJokenpoWinner(int player, int computer)
        {
            if (player == computer) return "Empate!";
            if ((player == 1 && computer == 3) || (player == 3 && computer == 2) || (player == 2 && computer == 1))
                return "Você Venceu!";
            return "Computador Venceu!";
        }

        private string GetChoiceName(int choice)
        {
            return choice switch
            {
                1 => "Pedra",
                2 => "Papel",
                3 => "Tesoura",
                _ => "Desconhecido"
            };
        }

        // Métodos para salvar resultados específicos
        private void SaveJokenpoGameResult(int playerChoice, int computerChoice, string result, string playerChoiceName, string computerChoiceName)
        {
            var jokenpoDTO = new JokenpoDTO
            {
                PlayerName = _txtPlayerName.Text,
                PlayerChoice = playerChoiceName,
                ComputerChoice = computerChoiceName,
                Result = result,
                Score = result.Contains("Venceu") ? 10 : (result.Contains("Empate") ? 5 : 0),
                IsWinner = result.Contains("Venceu"),
                GameDate = DateTime.Now
            };

            _gameHistoryService.AddGame(jokenpoDTO);
        }

        private void SaveForcaGameResult(int score, bool isWinner, string word, int attemptsUsed)
        {
            var forcaDTO = new ForcaDTO
            {
                PlayerName = _txtPlayerName.Text,
                Score = score,
                IsWinner = isWinner,
                Word = word,
                HiddenWord = word, // Palavra completa no final
                AttemptsLeft = 0,
                UsedLetters = new List<char>(),
                WordGuessed = isWinner,
                GameDate = DateTime.Now
            };

            _gameHistoryService.AddGame(forcaDTO);
        }

        private void SaveParImparGameResult(string choice, int playerNumber, int computerNumber, int sum, string result, bool playerWins)
        {
            var parImparDTO = new ParOuImparDTO
            {
                PlayerName = _txtPlayerName.Text,
                PlayerNumber = playerNumber,
                ComputerNumber = computerNumber,
                PlayerChoice = choice,
                Sum = sum,
                Result = result,
                Score = playerWins ? 10 : 0,
                IsWinner = playerWins,
                GameDate = DateTime.Now
            };

            _gameHistoryService.AddGame(parImparDTO);
        }

        private void SaveSnakeGameResult(int score, bool isWinner, int snakeLength, int foodEaten, int gameDuration, string result)
        {
            var snakeDTO = new SnakeDTO
            {
                PlayerName = _txtPlayerName.Text,
                Score = score,
                IsWinner = isWinner,
                SnakeLength = snakeLength,
                FoodEaten = foodEaten,
                GameDuration = gameDuration,
                Result = result,
                GameDate = DateTime.Now
            };

            _gameHistoryService.AddGame(snakeDTO);
        }
    }
}
