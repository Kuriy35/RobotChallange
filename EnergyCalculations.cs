using Robot.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kozenko.Yurii.RobotChallange
{
    public class EnergyCalculations
    {
        private int AttackEnergyLoss = 0;
        
        //private int StolenEnergyAtAttack = 0;
        private int Min2D(int x1, int x2)
        {
            int[] source = new int[3]
            {
            (int)Math.Pow(x1 - x2, 2.0),
            (int)Math.Pow(x1 - x2 + 100, 2.0),
            (int)Math.Pow(x1 - x2 - 100, 2.0)
            };
            return source.Min();
        }
        public int CalculateEnergyLoss(Position start, Position dest, Robot.Common.Robot movingRobot, IList<Robot.Common.Robot> robots)
        {
            if (!IsCellFree(dest, movingRobot, robots))
            {
                AttackEnergyLoss = 10;
            }
            return Min2D(start.X, dest.X) + Min2D(start.Y, dest.Y) + AttackEnergyLoss;
        }
        private bool IsCellFree(Position cell, Robot.Common.Robot movingRobot, IList<Robot.Common.Robot> robots)
        {
            foreach (var robot in robots)
            {
                if (robot != movingRobot)
                {
                    if (robot.Position == cell)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        public bool HasEnoughEnergyForMove(Robot.Common.Robot robot, int potentialEnergyLoss)
        {
            return robot.Energy > potentialEnergyLoss;
        }

        public bool HasSameOwner (Robot.Common.Robot robot1, Robot.Common.Robot robot2)
        {
            return robot1.OwnerName == robot2.OwnerName;
        }

        //public int CalculateEnergyIncome(EnergyStation station)
        //{
        //    return 
        //}
    }
}
