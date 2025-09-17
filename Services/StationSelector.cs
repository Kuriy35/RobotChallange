using KozenkoYurii.RobotChallange.Interfaces;
using Robot.Common;
using System.Collections.Generic;

namespace KozenkoYurii.RobotChallange.Services
{
    public class StationSelector : IStationSelector
    {
        private readonly int SearchRadius = 10;
        private readonly int MinEnergyToAct = 20;

        private readonly IEnergyCalculator _energyCalculator;

        public StationSelector(IEnergyCalculator energyCalculator)
        {
            _energyCalculator = energyCalculator;
        }

        public Position SelectBestPosition(Robot.Common.Robot robot, IList<Robot.Common.Robot> robots, Map map)
        {
            Position bestPosition = null;
            double bestScore = _energyCalculator.CalculateCollectableEnergy(robot.Position, map.Stations);
            int radius = SearchRadius;

            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                {
                    var newPos = new Position(robot.Position.X + dx, robot.Position.Y + dy);
                    if (!map.IsValid(newPos)) continue;

                    int moveCost = _energyCalculator.CalculateMoveCost(robot.Position, newPos, robots);
                    if (!_energyCalculator.HasEnoughEnergy(robot, moveCost + MinEnergyToAct)) continue;

                    int collectableEnergy = _energyCalculator.CalculateCollectableEnergy(newPos, map.Stations);
                    double score = moveCost > 0 ? collectableEnergy / (double)moveCost : collectableEnergy;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestPosition = newPos;
                    }
                }

            return bestPosition;
        }
    }
}