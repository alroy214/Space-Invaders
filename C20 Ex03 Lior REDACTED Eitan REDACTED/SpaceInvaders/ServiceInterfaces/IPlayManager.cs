//*** Guy Ronen © 2008-2011 ***//
using System;
using C20_Ex03_Lior_REDACTED_Eitan_REDACTED.GameEntities.Ships;

namespace Infrastructure.ServiceInterfaces
{
    public interface IPlayManager
    {
        int NumberOfPlayers { get; set; }

        int PlayDifficultyLevel { get; set; }

        void IncreaseDifficultyLevel();

        int ToggleNumberOfPlayers();

        int GetEffectiveDifficultyLevel();
    }
}
