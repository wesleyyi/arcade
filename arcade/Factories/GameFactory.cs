using teste.sor.Interfaces;
using teste.sor.Games;
using teste.sor.Models.Enums;

namespace teste.sor.Factories
{
    public class GameFactory
    {
        public static IGame CreateGame(GameType gameType)
        {
            return gameType switch
            {
                GameType.Jokenpo => new JokenpoGame(),
                GameType.Forca => new ForcaGame(),
                GameType.ParOuImpar => new ParOuImparGame(),
                GameType.Snake => new SnakeGame(),
                _ => throw new ArgumentException($"Tipo de jogo não suportado: {gameType}")
            };
        }

        public static IGame CreateGame(int gameNumber)
        {
            return gameNumber switch
            {
                1 => new JokenpoGame(),
                2 => new ForcaGame(),
                3 => new ParOuImparGame(),
                4 => new SnakeGame(),
                _ => throw new ArgumentException($"Número de jogo inválido: {gameNumber}")
            };
        }

        public static void DisplayAvailableGames()
        {
            Console.WriteLine("\n🎮 JOGOS DISPONÍVEIS 🎮");
            Console.WriteLine("1. Jokenpo - Pedra, Papel ou Tesoura");
            Console.WriteLine("2. Forca - Adivinhe a palavra secreta");
            Console.WriteLine("3. Par ou Ímpar - Adivinhe se a soma será par ou ímpar");
            Console.WriteLine("4. Snake - Jogo da cobrinha");
            Console.WriteLine("0. Sair");
            Console.WriteLine("================================");
        }
    }
}
