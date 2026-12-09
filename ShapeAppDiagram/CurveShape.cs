using System;
using System.Drawing;

namespace ShapeApp
{
    public class CurveShape : Shape
    {
        private readonly Point[] points;

        public CurveShape(Rectangle b, Color c)
            : base(b, c)
        {
            points = new Point[5];

            for (int i = 0; i < points.Length; i++)
            {
                int px = X + Width * i / (points.Length - 1);

                int py = Y + Rnd.Next(
                    0,
                    Math.Max(1, Height)
                );

                points[i] = new Point(px, py);
            }
        }

        public override string Name
        {
            get { return "Муруй"; }
        }

        public override void Draw(Graphics g)
        {
            using (Pen pen = MakePen())
            {
                g.DrawCurve(pen, points);
            }
        }
    }
}