using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SadDay911
{
    public class Letadlo
    {
        public float speed;

        public Direction direction;
        public PointF directionVector = new PointF(0f, 0f);

        Point[] hitpoints;

        public PictureBox pictureBox;
        public Dictionary<Direction, Image> images
            = new Dictionary<Direction, Image>();


        public void Init(PictureBox pctbx, float speed) {
            images[Direction.Up] = Image.FromFile("images/planeW.png");
            images[Direction.Down] = Image.FromFile("images/planeS.png");
            images[Direction.Left] = Image.FromFile("images/planeA.png");
            images[Direction.Right] = Image.FromFile("images/planeD.png");
            
            this.pictureBox = pctbx;
            this.speed = speed;

            hitpoints = new Point[] { 
                new Point(pctbx.Width/2, 0),
                new Point(pctbx.Width, pctbx.Height/2),
                new Point(pctbx.Width/2, pctbx.Height),
                new Point(0, pctbx.Height/2)
            };
        }

        public void Move() {
            pictureBox.Location = new Point(
                (int)(pictureBox.Location.X + directionVector.X * speed),
                (int)(pictureBox.Location.Y + directionVector.Y * speed)
                );
        }

        public void ChangeDirection(Direction dir, float x, float y) {
            this.direction = dir;
            pictureBox.BackgroundImage = images[dir];
            directionVector = new PointF(x, y);
        }

        public bool CheckCollisions(PictureBox building)
        {
            
            var rect = building.DisplayRectangle;
            rect.X = building.Location.X;
            rect.Y = building.Location.Y;

            bool collides = false;
            for (int i = 0; i < hitpoints.Length; i++)
            {
                var pt = hitpoints[i];
                pt.Offset(pictureBox.Location);
                if (rect.Contains(pt))
                {
                    collides = true;
                    break;
                }
            }
            return collides;
        }
    }

    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }
}
