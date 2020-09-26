//*** Guy Ronen © 2008-2011 ***//
using System;
using C20_Ex03_Lior_REDACTED_Eitan_REDACTED.GameEntities.Ships;
using Microsoft.Xna.Framework;

namespace Infrastructure.ServiceInterfaces
{
    public interface IScoreManager
    {
        Action<int, PlayerShip.ePlayer> ScoreChanged { get; set; }
        void UpdateScoreForHit(int i_Points, PlayerShip.ePlayer i_Player);
        void UpdateScoreForLosingLife(PlayerShip.ePlayer i_Player);
        void AddScoreBoardToUpdate(Action<int, PlayerShip.ePlayer> i_Action);
    }
}
