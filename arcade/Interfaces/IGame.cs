using teste.sor.Models.DTOs;

namespace teste.sor.Interfaces
{
    public interface IGame
    {
        string Name { get; }
        string Description { get; }
        void Play();
        GameDTO GetGameResult();
        void DisplayRules();
    }
}
