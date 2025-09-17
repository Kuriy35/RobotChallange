using Robot.Common;
using System.Collections.Generic;

namespace KozenkoYurii.RobotChallange.Interfaces
{
    public interface IEnergyCalculator
    {
        int CalculateMoveCost(Position start, Position dest, IList<Robot.Common.Robot> robots);
        int CalculateCollectableEnergy(Position position, IList<EnergyStation> stations);
        bool HasEnoughEnergy(Robot.Common.Robot robot, int cost);
    }
}
