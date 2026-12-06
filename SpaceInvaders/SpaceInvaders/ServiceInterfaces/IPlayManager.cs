using SpaceInvaders.SpaceInvaders.GameEntities.Ships;

namespace Infrastructure.ServiceInterfaces
{
    public interface IPlayManager
    {
        int NumberOfPlayers { get; set; }

        int PlayDifficultyLevel { get; set; }

        void IncreaseDifficultyLevel();

        void ResetLives();

        void LifeLost(PlayerFormation.ePlayer i_Player);

        int GetNumberOfLives(PlayerFormation.ePlayer i_Player);

        int ToggleNumberOfPlayers();

        int GetEffectiveDifficultyLevel();
    }
}
