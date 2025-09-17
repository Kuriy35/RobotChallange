using Robot.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kozenko.Yurii.RobotChallange
{
    public class StationFinder
    {
        public static Position FindNewStation(Robot.Common.Robot movingRobot, Map map,
               IList<Robot.Common.Robot> robots)
        {
            Position bestPos = movingRobot.Position;
            int lowestPotentialEnergyLoss = int.MaxValue;
            foreach (var station in map.Stations)
            {
                var energyCalculator = new EnergyCalculations();

                var robotAtStation = robots.FirstOrDefault(r => r.Position == station.Position);

                int potentialEnergyLoss = energyCalculator.CalculateEnergyLoss(movingRobot.Position, station.Position, movingRobot, robots);

                if (robotAtStation != null && robotAtStation != movingRobot)
                {
                    if (energyCalculator.HasSameOwner(movingRobot, robotAtStation))
                    continue;
                }

                if (potentialEnergyLoss < lowestPotentialEnergyLoss && energyCalculator.HasEnoughEnergyForMove(movingRobot, potentialEnergyLoss))
                {
                    lowestPotentialEnergyLoss = potentialEnergyLoss;
                    bestPos = station.Position;
                }
            }
            return bestPos == null ? null : bestPos;
        }
    }
}
