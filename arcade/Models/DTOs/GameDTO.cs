namespace teste.sor.Models.DTOs
{
    public abstract class GameDTO
    {
        public string PlayerName { get; set; } = string.Empty;
        public int Score { get; set; }
        public DateTime GameDate { get; set; } = DateTime.Now;
        public bool IsWinner { get; set; }
    }

    public class JokenpoDTO : GameDTO
    {
        public string PlayerChoice { get; set; } = string.Empty;
        public string ComputerChoice { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
    }

    public class ForcaDTO : GameDTO
    {
        public string Word { get; set; } = string.Empty;
        public string HiddenWord { get; set; } = string.Empty;
        public int AttemptsLeft { get; set; } = 6;
        public List<char> UsedLetters { get; set; } = new List<char>();
        public bool WordGuessed { get; set; }
    }

    public class ParOuImparDTO : GameDTO
    {
        public int PlayerNumber { get; set; }
        public int ComputerNumber { get; set; }
        public string PlayerChoice { get; set; } = string.Empty; // "par" ou "impar"
        public int Sum { get; set; }
        public string Result { get; set; } = string.Empty;
    }

    public class SnakeDTO : GameDTO
    {
        public int SnakeLength { get; set; }
        public int FoodEaten { get; set; }
        public int GameDuration { get; set; } // em segundos
        public string Result { get; set; } = string.Empty;
    }
}
