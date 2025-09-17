using KozenkoYurii.RobotChallange.Interfaces;
using Robot.Common;
using System.Collections.Generic;
using System;
using System.Linq;

namespace KozenkoYurii.RobotChallange.Services
{
    public class EnergyCalculator : IEnergyCalculator
    {
        private readonly int AttackEnergyLoss = 10;
        private readonly int CollectingDistance = 2;
        private readonly int MaxEnergyCanCollect = 40;

        public int CalculateMoveCost(Position start, Position dest, IList<Robot.Common.Robot> robots)
        {
            int dx = Math.Min(Math.Abs(start.X - dest.X), Math.Min(Math.Abs(start.X - dest.X - 100), Math.Abs(start.X - dest.X + 100)));
            int dy = Math.Min(Math.Abs(start.Y - dest.Y), Math.Min(Math.Abs(start.Y - dest.Y - 100), Math.Abs(start.Y - dest.Y + 100)));
            int cost = dx * dx + dy * dy;
            if (robots.Any(r => r.Position.Equals(dest)))
                cost += AttackEnergyLoss;
            return cost;
        }

        public int CalculateCollectableEnergy(Position position, IList<EnergyStation> stations)
        {
            int total = 0;
            foreach (var station in stations)
            {
                int distance = Math.Abs(position.X - station.Position.X) + Math.Abs(position.Y - station.Position.Y);
                if (distance <= CollectingDistance)
                    total += Math.Min(station.Energy, MaxEnergyCanCollect);
            }
            return total;
        }

        public bool HasEnoughEnergy(Robot.Common.Robot robot, int cost)
        {
            return robot.Energy >= cost;
        }
    }
}