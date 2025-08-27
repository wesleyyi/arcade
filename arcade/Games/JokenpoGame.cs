using teste.sor.Interfaces;
using teste.sor.Models.DTOs;

namespace teste.sor.Games
{
    public class JokenpoGame : IGame
    {
        private JokenpoDTO _gameResult;
        private readonly Random _random;

        public string Name => "Jokenpo";
        public string Description => "Pedra, Papel ou Tesoura";

        public JokenpoGame()
        {
            _random = new Random();
            _gameResult = new JokenpoDTO();
        }

        public void DisplayRules()
        {
            Console.WriteLine("\n=== REGRAS DO JOKENPO ===");
            Console.WriteLine("• Pedra vence Tesoura");
            Console.WriteLine("• Tesoura vence Papel");
            Console.WriteLine("• Papel vence Pedra");
            Console.WriteLine("• Escolha: 1-Pedra, 2-Papel, 3-Tesoura");
            Console.WriteLine("========================\n");
        }

        public void Play()
        {
            Console.WriteLine($"\n🎮 JOGANDO {Name.ToUpper()} 🎮");
            DisplayRules();

            Console.Write("Digite seu nome: ");
            _gameResult.PlayerName = Console.ReadLine() ?? "Jogador";

            Console.Write("Escolha (1-Pedra, 2-Papel, 3-Tesoura): ");
            if (!int.TryParse(Console.ReadLine(), out int playerChoice) || playerChoice < 1 || playerChoice > 3)
            {
                Console.WriteLine("Escolha inválida! Usando Pedra como padrão.");
                playerChoice = 1;
            }

            int computerChoice = _random.Next(1, 4);

            _gameResult.PlayerChoice = GetChoiceName(playerChoice);
            _gameResult.ComputerChoice = GetChoiceName(computerChoice);

            string result = DetermineWinner(playerChoice, computerChoice);
            _gameResult.Result = result;

            if (result.Contains("Venceu"))
            {
                _gameResult.Score = 10;
                _gameResult.IsWinner = true;
            }
            else if (result.Contains("Empate"))
            {
                _gameResult.Score = 5;
                _gameResult.IsWinner = false;
            }
            else
            {
                _gameResult.Score = 0;
                _gameResult.IsWinner = false;
            }

            DisplayResult();
        }

        public GameDTO GetGameResult()
        {
            return _gameResult;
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

        private string DetermineWinner(int player, int computer)
        {
            if (player == computer)
                return "Empate!";

            if ((player == 1 && computer == 3) || // Pedra vence Tesoura
                (player == 3 && computer == 2) || // Tesoura vence Papel
                (player == 2 && computer == 1))   // Papel vence Pedra
            {
                return "Você Venceu!";
            }

            return "Computador Venceu!";
        }

        private void DisplayResult()
        {
            Console.WriteLine($"\n🎯 RESULTADO:");
            Console.WriteLine($"Você escolheu: {_gameResult.PlayerChoice}");
            Console.WriteLine($"Computador escolheu: {_gameResult.ComputerChoice}");
            Console.WriteLine($"Resultado: {_gameResult.Result}");
            Console.WriteLine($"Pontuação: {_gameResult.Score} pontos");
            Console.WriteLine($"Data: {_gameResult.GameDate:dd/MM/yyyy HH:mm:ss}");
        }
    }
}
