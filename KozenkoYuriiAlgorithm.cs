using KozenkoYurii.RobotChallange.Interfaces;
using KozenkoYurii.RobotChallange.Services;
using Robot.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kozenko.Yurii.RobotChallange
{
    public class KozenkoYuriiAlgorithm : IRobotAlgorithm
    {
        private readonly IStationSelector _stationSelector;
        private readonly IEnergyCalculator _energyCalculator;
        private readonly IRobotManager _robotManager;
        private readonly int MinEnergyToAct = 20;
        private readonly int MinEnergyToCollect = 40;

        public string Author
        {
            get { return "Kozenko Yurii"; }
        }

        public KozenkoYuriiAlgorithm()
        {
            _energyCalculator = new EnergyCalculator();
            _stationSelector = new StationSelector(_energyCalculator);
            _robotManager = new RobotManager();
        }

        public RobotCommand DoStep(IList<Robot.Common.Robot> robots, int robotToMoveIndex, Map map)
        {
            var robot = robots[robotToMoveIndex];

            if (robot.Energy < MinEnergyToAct)
                return new CollectEnergyCommand();

            if (_robotManager.ShouldCreateRobot(robot, robots))
            {
                return new CreateNewRobotCommand();
            }

            int collectableEnergy = _energyCalculator.CalculateCollectableEnergy(robot.Position, map.Stations);
            if (collectableEnergy >= MinEnergyToCollect)
                return new CollectEnergyCommand();

            var bestPosition = _stationSelector.SelectBestPosition(robot, robots, map);
            if (bestPosition != null && !bestPosition.Equals(robot.Position))
            {
                int moveCost = _energyCalculator.CalculateMoveCost(robot.Position, bestPosition, robots);
                if (_energyCalculator.HasEnoughEnergy(robot, moveCost))
                    return new MoveCommand { NewPosition = bestPosition };
            }

            return new CollectEnergyCommand();
        }
    }
}
