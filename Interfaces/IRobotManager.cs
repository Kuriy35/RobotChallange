using Robot.Common;
using System.Collections.Generic;

namespace KozenkoYurii.RobotChallange.Interfaces
{
    public interface IRobotManager
    {
        bool ShouldCreateRobot(Robot.Common.Robot robot, IList<Robot.Common.Robot> robots);
        Position FindFreeAdjacentCell(Position position, IList<Robot.Common.Robot> robots);
    }
}
