using teste.sor.Interfaces;
using teste.sor.Models.DTOs;
using System.Drawing;
using System.Windows.Forms;

namespace teste.sor.Games
{
    public class SnakeGame : IGame
    {
        private SnakeDTO _gameResult;
        private readonly Random _random;

        public string Name => "Snake";
        public string Description => "Jogo da cobrinha - coma e cresça";

        public SnakeGame()
        {
            _random = new Random();
            _gameResult = new SnakeDTO();
        }

        public void DisplayRules()
        {
            Console.WriteLine("\n=== REGRAS DO SNAKE ===");
            Console.WriteLine("• Use as setas para mover a cobra");
            Console.WriteLine("• Coma a comida para crescer");
            Console.WriteLine("• Evite bater nas paredes ou em si mesmo");
            Console.WriteLine("• Quanto mais você comer, mais pontos ganha");
            Console.WriteLine("========================\n");
        }

        public void Play()
        {
            Console.WriteLine($"\n🎮 JOGANDO {Name.ToUpper()} 🎮");
            DisplayRules();

            Console.Write("Digite seu nome: ");
            _gameResult.PlayerName = Console.ReadLine() ?? "Jogador";

            // Simular um jogo básico do Snake
            int snakeLength = 1;
            int foodEaten = 0;
            int gameDuration = 0;

            Console.WriteLine("Iniciando jogo...");
            Console.WriteLine("Use as setas para mover (simulação)");

            // Simulação simples do jogo
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Movimento {i + 1}: Cobra se move...");
                Thread.Sleep(500);

                if (_random.Next(1, 4) == 1) // 33% de chance de comer
                {
                    foodEaten++;
                    snakeLength++;
                    Console.WriteLine($"🍎 Comeu comida! Tamanho: {snakeLength}");
                }

                gameDuration++;
            }

            // Determinar resultado
            if (foodEaten > 0)
            {
                _gameResult.Result = "Você sobreviveu!";
                _gameResult.Score = foodEaten * 10;
                _gameResult.IsWinner = true;
            }
            else
            {
                _gameResult.Result = "Game Over!";
                _gameResult.Score = 0;
                _gameResult.IsWinner = false;
            }

            _gameResult.SnakeLength = snakeLength;
            _gameResult.FoodEaten = foodEaten;
            _gameResult.GameDuration = gameDuration;

            DisplayResult();
        }

        public GameDTO GetGameResult()
        {
            return _gameResult;
        }

        private void DisplayResult()
        {
            Console.WriteLine("\n🎯 RESULTADO:");
            Console.WriteLine($"Tamanho final da cobra: {_gameResult.SnakeLength}");
            Console.WriteLine($"Comida comida: {_gameResult.FoodEaten}");
            Console.WriteLine($"Duração do jogo: {_gameResult.GameDuration} segundos");
            Console.WriteLine($"Resultado: {_gameResult.Result}");
            Console.WriteLine($"Pontuação: {_gameResult.Score} pontos");
            Console.WriteLine($"Data: {_gameResult.GameDate:dd/MM/yyyy HH:mm:ss}");
        }
    }

    // Classe para o jogo Snake visual
    public class SnakeVisualGame : Form
    {
        private List<Point> snake = new List<Point>();
        private Point food;
        private Direction direction = Direction.Right;
        private System.Windows.Forms.Timer gameTimer;
        private Random random = new Random();
        private int score = 0;
        private bool gameOver = false;
        private Label scoreLabel;
        private Label gameOverLabel;
        private Button restartButton;
        private string playerName;

        private const int GRID_SIZE = 20;
        private const int GAME_WIDTH = 30;
        private const int GAME_HEIGHT = 20;

        public enum Direction
        {
            Up, Down, Left, Right
        }

        public SnakeVisualGame(string playerName)
        {
            this.playerName = playerName;
            InitializeGame();
        }

        private void InitializeGame()
        {
            this.Text = "🐍 Snake Game";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.KeyPreview = true;
            this.KeyDown += SnakeVisualGame_KeyDown;

            // Inicializar cobra
            snake.Clear();
            snake.Add(new Point(5, 5));
            snake.Add(new Point(4, 5));
            snake.Add(new Point(3, 5));

            // Gerar comida
            GenerateFood();

            // Timer do jogo
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 150; // Velocidade do jogo
            gameTimer.Tick += GameTimer_Tick;

            // Labels
            scoreLabel = new Label
            {
                Text = $"Pontuação: {score} | Jogador: {playerName}",
                ForeColor = Color.White,
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            gameOverLabel = new Label
            {
                Text = "GAME OVER!",
                ForeColor = Color.Red,
                Font = new Font("Arial", 24, FontStyle.Bold),
                Location = new Point(300, 250),
                AutoSize = true,
                Visible = false
            };

            restartButton = new Button
            {
                Text = "Jogar Novamente",
                Location = new Point(320, 300),
                Size = new Size(120, 30),
                Visible = false
            };
            restartButton.Click += RestartButton_Click;

            this.Controls.AddRange(new Control[] { scoreLabel, gameOverLabel, restartButton });

            // Iniciar jogo
            gameTimer.Start();
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (gameOver) return;

            MoveSnake();
            CheckCollision();
            CheckFood();
            this.Invalidate(); // Redesenhar
        }

        private void MoveSnake()
        {
            Point head = snake[0];
            Point newHead = direction switch
            {
                Direction.Up => new Point(head.X, head.Y - 1),
                Direction.Down => new Point(head.X, head.Y + 1),
                Direction.Left => new Point(head.X - 1, head.Y),
                Direction.Right => new Point(head.X + 1, head.Y),
                _ => head
            };

            snake.Insert(0, newHead);
            snake.RemoveAt(snake.Count - 1);
        }

        private void CheckCollision()
        {
            Point head = snake[0];

            // Colisão com paredes
            if (head.X < 0 || head.X >= GAME_WIDTH || head.Y < 0 || head.Y >= GAME_HEIGHT)
            {
                GameOver();
                return;
            }

            // Colisão com o próprio corpo
            for (int i = 1; i < snake.Count; i++)
            {
                if (head == snake[i])
                {
                    GameOver();
                    return;
                }
            }
        }

        private void CheckFood()
        {
            if (snake[0] == food)
            {
                score += 10;
                scoreLabel.Text = $"Pontuação: {score} | Jogador: {playerName}";
                
                // Adicionar segmento à cobra
                snake.Add(snake[snake.Count - 1]);
                
                // Gerar nova comida
                GenerateFood();
            }
        }

        private void GenerateFood()
        {
            do
            {
                food = new Point(random.Next(0, GAME_WIDTH), random.Next(0, GAME_HEIGHT));
            } while (snake.Contains(food));
        }

        private void GameOver()
        {
            gameOver = true;
            gameTimer.Stop();
            gameOverLabel.Visible = true;
            restartButton.Visible = true;
        }

        private void RestartButton_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void SnakeVisualGame_KeyDown(object? sender, KeyEventArgs e)
        {
            if (gameOver) return;

            switch (e.KeyCode)
            {
                case Keys.Up:
                    if (direction != Direction.Down)
                        direction = Direction.Up;
                    break;
                case Keys.Down:
                    if (direction != Direction.Up)
                        direction = Direction.Down;
                    break;
                case Keys.Left:
                    if (direction != Direction.Right)
                        direction = Direction.Left;
                    break;
                case Keys.Right:
                    if (direction != Direction.Left)
                        direction = Direction.Right;
                    break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Desenhar grade
            g.Clear(Color.Black);

            // Desenhar cobra
            foreach (Point segment in snake)
            {
                g.FillRectangle(Brushes.Green, 
                    segment.X * GRID_SIZE + 50, 
                    segment.Y * GRID_SIZE + 50, 
                    GRID_SIZE - 1, 
                    GRID_SIZE - 1);
            }

            // Desenhar cabeça da cobra
            if (snake.Count > 0)
            {
                Point head = snake[0];
                g.FillRectangle(Brushes.DarkGreen, 
                    head.X * GRID_SIZE + 50, 
                    head.Y * GRID_SIZE + 50, 
                    GRID_SIZE - 1, 
                    GRID_SIZE - 1);
            }

            // Desenhar comida
            g.FillEllipse(Brushes.Red, 
                food.X * GRID_SIZE + 50, 
                food.Y * GRID_SIZE + 50, 
                GRID_SIZE - 1, 
                GRID_SIZE - 1);
        }

        public SnakeDTO GetGameResult()
        {
            return new SnakeDTO
            {
                PlayerName = playerName,
                Score = score,
                IsWinner = !gameOver && score > 0,
                SnakeLength = snake.Count,
                FoodEaten = score / 10,
                GameDuration = 0, // Seria calculado com base no tempo real
                Result = gameOver ? "Game Over!" : "Você sobreviveu!",
                GameDate = DateTime.Now
            };
        }
    }
}
