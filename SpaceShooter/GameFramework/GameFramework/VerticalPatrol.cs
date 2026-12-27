using System;
using System.Collections.Generic;
using System.Text;

namespace GameFramework
{
    public class VerticalPatrol : IMovement
    {
        private int speed;
        private Point boundary;
        private string direction;
        private int offset = 90;
        public VerticalPatrol(int speed, Point boundary, string direction)
        {
            this.speed = speed;
            this.boundary = boundary;
            this.direction = direction;
        }
        public Point move(Point location)
        {
            if ((location.Y + offset) >= boundary.Y)
            {
                direction = "Up";
            }
            else if (location.Y - speed <= 0)
            {
                direction = "Down";
            }
            if (direction == "Up")
            {
                location.Y -= speed;
            }
            else
            {
                location.Y += speed;
            }
            return location;
        }
    }
}
