using teste.sor.Interfaces;
using teste.sor.Models.DTOs;

namespace teste.sor.Games
{
    public class ParOuImparGame : IGame
    {
        private ParOuImparDTO _gameResult;
        private readonly Random _random;

        public string Name => "Par ou Ímpar";
        public string Description => "Adivinhe se a soma será par ou ímpar";

        public ParOuImparGame()
        {
            _random = new Random();
            _gameResult = new ParOuImparDTO();
        }

        public void DisplayRules()
        {
            Console.WriteLine("\n=== REGRAS DO PAR OU ÍMPAR ===");
            Console.WriteLine("• Você escolhe par ou ímpar");
            Console.WriteLine("• Você escolhe um número de 0 a 10");
            Console.WriteLine("• O computador escolhe um número de 0 a 10");
            Console.WriteLine("• Se a soma for par e você escolheu par, você vence");
            Console.WriteLine("• Se a soma for ímpar e você escolheu ímpar, você vence");
            Console.WriteLine("================================\n");
        }

        public void Play()
        {
            Console.WriteLine($"\n🎮 JOGANDO {Name.ToUpper()} 🎮");
            DisplayRules();

            Console.Write("Digite seu nome: ");
            _gameResult.PlayerName = Console.ReadLine() ?? "Jogador";

            // Escolha par ou ímpar
            Console.Write("Escolha (par/ímpar): ");
            string choice = Console.ReadLine()?.ToLower() ?? "";
            
            if (choice != "par" && choice != "ímpar" && choice != "impar")
            {
                Console.WriteLine("Escolha inválida! Usando 'par' como padrão.");
                choice = "par";
            }

            _gameResult.PlayerChoice = choice;

            // Escolha do número do jogador
            Console.Write("Digite um número (0-10): ");
            if (!int.TryParse(Console.ReadLine(), out int playerNumber) || playerNumber < 0 || playerNumber > 10)
            {
                Console.WriteLine("Número inválido! Usando 5 como padrão.");
                playerNumber = 5;
            }

            _gameResult.PlayerNumber = playerNumber;

            // Número do computador
            int computerNumber = _random.Next(0, 11);
            _gameResult.ComputerNumber = computerNumber;

            // Calcular soma
            _gameResult.Sum = playerNumber + computerNumber;

            // Determinar resultado
            bool isSumEven = _gameResult.Sum % 2 == 0;
            bool playerWins = (isSumEven && choice == "par") || (!isSumEven && (choice == "ímpar" || choice == "impar"));

            if (playerWins)
            {
                _gameResult.Result = "Você Venceu!";
                _gameResult.Score = 10;
                _gameResult.IsWinner = true;
            }
            else
            {
                _gameResult.Result = "Computador Venceu!";
                _gameResult.Score = 0;
                _gameResult.IsWinner = false;
            }

            DisplayResult();
        }

        public GameDTO GetGameResult()
        {
            return _gameResult;
        }

        private void DisplayResult()
        {
            Console.WriteLine("\n🎯 RESULTADO:");
            Console.WriteLine($"Você escolheu: {_gameResult.PlayerChoice}");
            Console.WriteLine($"Seu número: {_gameResult.PlayerNumber}");
            Console.WriteLine($"Número do computador: {_gameResult.ComputerNumber}");
            Console.WriteLine($"Soma: {_gameResult.Sum}");
            Console.WriteLine($"A soma é: {(_gameResult.Sum % 2 == 0 ? "PAR" : "ÍMPAR")}");
            Console.WriteLine($"Resultado: {_gameResult.Result}");
            Console.WriteLine($"Pontuação: {_gameResult.Score} pontos");
            Console.WriteLine($"Data: {_gameResult.GameDate:dd/MM/yyyy HH:mm:ss}");
        }
    }
}
