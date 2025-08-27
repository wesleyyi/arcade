using teste.sor.Interfaces;
using teste.sor.Models.DTOs;

namespace teste.sor.Games
{
    public class ForcaGame : IGame
    {
        private ForcaDTO _gameResult;
        private readonly string[] _words = {
            "PROGRAMACAO", "COMPUTADOR", "ALGORITMO", "INTERFACE", "DATABASE",
            "FRAMEWORK", "VARIABLE", "FUNCTION", "CLASS", "OBJECT",
            "METHOD", "PROPERTY", "EVENT", "DELEGATE", "NAMESPACE"
        };
        private readonly Random _random;

        public string Name => "Forca";
        public string Description => "Adivinhe a palavra secreta";

        public ForcaGame()
        {
            _random = new Random();
            _gameResult = new ForcaDTO();
        }

        public void DisplayRules()
        {
            Console.WriteLine("\n=== REGRAS DA FORCA ===");
            Console.WriteLine("• Você tem 6 tentativas para adivinhar a palavra");
            Console.WriteLine("• Digite uma letra por vez");
            Console.WriteLine("• Palavras são sempre em maiúsculo");
            Console.WriteLine("• Não há acentos ou caracteres especiais");
            Console.WriteLine("========================\n");
        }

        public void Play()
        {
            Console.WriteLine($"\n🎮 JOGANDO {Name.ToUpper()} 🎮");
            DisplayRules();

            Console.Write("Digite seu nome: ");
            _gameResult.PlayerName = Console.ReadLine() ?? "Jogador";

            _gameResult.Word = _words[_random.Next(_words.Length)];
            _gameResult.HiddenWord = new string('_', _gameResult.Word.Length);
            _gameResult.AttemptsLeft = 6;
            _gameResult.UsedLetters.Clear();

            Console.WriteLine($"\nPalavra: {_gameResult.HiddenWord}");
            Console.WriteLine($"Tentativas restantes: {_gameResult.AttemptsLeft}");

            while (_gameResult.AttemptsLeft > 0 && !_gameResult.WordGuessed)
            {
                Console.Write("\nDigite uma letra: ");
                string input = Console.ReadLine()?.ToUpper() ?? "";

                if (string.IsNullOrEmpty(input) || input.Length != 1)
                {
                    Console.WriteLine("Por favor, digite apenas uma letra!");
                    continue;
                }

                char letter = input[0];
                if (!char.IsLetter(letter))
                {
                    Console.WriteLine("Por favor, digite apenas letras!");
                    continue;
                }

                if (_gameResult.UsedLetters.Contains(letter))
                {
                    Console.WriteLine($"Você já usou a letra '{letter}'!");
                    continue;
                }

                _gameResult.UsedLetters.Add(letter);

                if (_gameResult.Word.Contains(letter))
                {
                    Console.WriteLine($"Boa! A letra '{letter}' está na palavra!");
                    _gameResult.HiddenWord = RevealLetter(_gameResult.Word, _gameResult.HiddenWord, letter);
                    
                    if (_gameResult.HiddenWord == _gameResult.Word)
                    {
                        _gameResult.WordGuessed = true;
                    }
                }
                else
                {
                    _gameResult.AttemptsLeft--;
                    Console.WriteLine($"Ops! A letra '{letter}' não está na palavra.");
                    Console.WriteLine($"Tentativas restantes: {_gameResult.AttemptsLeft}");
                }

                DisplayGameState();
            }

            DetermineResult();
            DisplayResult();
        }

        public GameDTO GetGameResult()
        {
            return _gameResult;
        }

        private string RevealLetter(string word, string hiddenWord, char letter)
        {
            char[] hiddenArray = hiddenWord.ToCharArray();
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == letter)
                {
                    hiddenArray[i] = letter;
                }
            }
            return new string(hiddenArray);
        }

        private void DisplayGameState()
        {
            Console.WriteLine($"\nPalavra: {_gameResult.HiddenWord}");
            Console.WriteLine($"Letras usadas: {string.Join(", ", _gameResult.UsedLetters)}");
            Console.WriteLine($"Tentativas restantes: {_gameResult.AttemptsLeft}");
        }

        private void DetermineResult()
        {
            if (_gameResult.WordGuessed)
            {
                _gameResult.Score = 100 - (_gameResult.UsedLetters.Count * 5);
                _gameResult.IsWinner = true;
            }
            else
            {
                _gameResult.Score = 0;
                _gameResult.IsWinner = false;
            }
        }

        private void DisplayResult()
        {
            Console.WriteLine("\n🎯 RESULTADO:");
            if (_gameResult.WordGuessed)
            {
                Console.WriteLine("🎉 PARABÉNS! Você adivinhou a palavra!");
                Console.WriteLine($"Palavra: {_gameResult.Word}");
            }
            else
            {
                Console.WriteLine("💀 GAME OVER! Você perdeu!");
                Console.WriteLine($"A palavra era: {_gameResult.Word}");
            }
            
            Console.WriteLine($"Pontuação: {_gameResult.Score} pontos");
            Console.WriteLine($"Tentativas usadas: {_gameResult.UsedLetters.Count}");
            Console.WriteLine($"Data: {_gameResult.GameDate:dd/MM/yyyy HH:mm:ss}");
        }
    }
}
