using teste.sor.Models.DTOs;

namespace teste.sor.Services
{
    public class GameHistoryService
    {
        private readonly List<GameDTO> _gameHistory;

        public GameHistoryService()
        {
            _gameHistory = new List<GameDTO>();
        }

        public void AddGame(GameDTO game)
        {
            _gameHistory.Add(game);
        }

        public List<GameDTO> GetAllGames()
        {
            return _gameHistory.ToList();
        }

        public List<GameDTO> GetGamesByPlayer(string playerName)
        {
            return _gameHistory.Where(g => g.PlayerName.Equals(playerName, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<GameDTO> GetWinningGames()
        {
            return _gameHistory.Where(g => g.IsWinner).ToList();
        }

        public int GetTotalScore()
        {
            return _gameHistory.Sum(g => g.Score);
        }

        public double GetAverageScore()
        {
            return _gameHistory.Any() ? _gameHistory.Average(g => g.Score) : 0;
        }

        public void DisplayGameHistory()
        {
            if (!_gameHistory.Any())
            {
                Console.WriteLine("\n📊 Nenhum jogo registrado ainda!");
                return;
            }

            Console.WriteLine("\n📊 HISTÓRICO DE JOGOS 📊");
            Console.WriteLine("=".PadRight(50, '='));

            foreach (var game in _gameHistory)
            {
                Console.WriteLine($"Jogador: {game.PlayerName}");
                Console.WriteLine($"Data: {game.GameDate:dd/MM/yyyy HH:mm:ss}");
                Console.WriteLine($"Pontuação: {game.Score} pontos");
                Console.WriteLine($"Resultado: {(game.IsWinner ? "VITÓRIA" : "DERROTA")}");
                
                // Informações específicas do jogo
                switch (game)
                {
                    case JokenpoDTO jokenpo:
                        Console.WriteLine($"Jogo: Jokenpo - {jokenpo.PlayerChoice} vs {jokenpo.ComputerChoice}");
                        break;
                    case ForcaDTO forca:
                        Console.WriteLine($"Jogo: Forca - Palavra: {forca.Word}");
                        break;
                    case ParOuImparDTO parImpar:
                        Console.WriteLine($"Jogo: Par ou Ímpar - {parImpar.PlayerChoice} ({parImpar.Sum})");
                        break;
                    case SnakeDTO snake:
                        Console.WriteLine($"Jogo: Snake - Tamanho: {snake.SnakeLength}, Comida: {snake.FoodEaten}");
                        break;
                }
                Console.WriteLine("-".PadRight(50, '-'));
            }

            Console.WriteLine($"\n📈 ESTATÍSTICAS:");
            Console.WriteLine($"Total de jogos: {_gameHistory.Count}");
            Console.WriteLine($"Vitórias: {GetWinningGames().Count}");
            Console.WriteLine($"Derrotas: {_gameHistory.Count - GetWinningGames().Count}");
            Console.WriteLine($"Pontuação total: {GetTotalScore()}");
            Console.WriteLine($"Pontuação média: {GetAverageScore():F1}");
        }
    }
}
