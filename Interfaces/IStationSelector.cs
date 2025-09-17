using Robot.Common;
using System.Collections.Generic;

namespace KozenkoYurii.RobotChallange.Interfaces
{
    public interface IStationSelector
    {
        Position SelectBestPosition(Robot.Common.Robot robot, IList<Robot.Common.Robot> robots, Map map);
    }
}
