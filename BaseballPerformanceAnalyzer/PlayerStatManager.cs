using BaseballPerformanceAnalyzer.Models;
using BaseballPerformanceAnalyzer.Persistence;

namespace BaseballPerformanceAnalyzer.Services;

public class PlayerStatManager
{
    private readonly JsonStorageService<PlayerGameStat> _storage;

    public List<PlayerGameStat> PlayerStats { get; private set; }

    public PlayerStatManager()
    {
        _storage = new JsonStorageService<PlayerGameStat>("playerStats.json");
        PlayerStats = _storage.Load();
    }

    public void AddStat(PlayerGameStat stat)
    { 
        stat.Id = PlayerStats.Count == 0 ? 1 : PlayerStats.Max(s => s.Id) + 1;
        stat.DateEntered = DateTime.Now;

        PlayerStats.Add(stat);
        _storage.Save(PlayerStats);
    }

    public PlayerGameStat? FindById(int id)
    { 
        return PlayerStats.FirstOrDefault(s => s.Id == id);
    }

    public List<PlayerGameStat> SearchByPlayerName(string playerName)
    {
        return PlayerStats.Where(s => s.PlayerName.Contains(playerName, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}