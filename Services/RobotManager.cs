using KozenkoYurii.RobotChallange.Interfaces;
using Robot.Common;
using System.Collections.Generic;
using System.Linq;

namespace KozenkoYurii.RobotChallange.Services
{
    public class RobotManager : IRobotManager
    {
        private readonly int MaxRobots = 100;
        private readonly int EnergyToCreateRobot = 200;
        private readonly int RemainEnergy = 100;

        public bool ShouldCreateRobot(Robot.Common.Robot robot, IList<Robot.Common.Robot> robots)
        {
            return robot.Energy >= (EnergyToCreateRobot + RemainEnergy) &&
                   robots.Count(r => r.OwnerName == robot.OwnerName) < MaxRobots;
        }

        public Position FindFreeAdjacentCell(Position position, IList<Robot.Common.Robot> robots)
        {
            var directions = new Position[] { new Position(0, -1), new Position(0, 1),
                                              new Position(-1, 0), new Position(1, 0)};
            foreach (var direction in directions)
            {
                var newPos = new Position(position.X + direction.X, position.Y + direction.Y);
                if (newPos.X >= 0 && newPos.X < 100 && newPos.Y >= 0 && newPos.Y < 100 &&
                    !robots.Any(r => r.Position.Equals(newPos)))
                    return newPos;
            }
            return null;
        }
    }
}