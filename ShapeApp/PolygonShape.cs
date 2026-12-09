using System;
using System.Drawing;

namespace ShapeApp
{
    public class PolygonShape : Shape
    {
        private readonly Point[] points;

        public PolygonShape(Rectangle b, Color c)
            : base(b, c)
        {
            int count = Rnd.Next(3, 8);

            points = new Point[count];

            double angleStep = 2 * Math.PI / count;
            double startAngle = Rnd.Next(0, 360) * Math.PI / 180;

            for (int i = 0; i < count; i++)
            {
                double angle = startAngle + i * angleStep;

                int px = X + Width / 2 +
                    (int)(Math.Cos(angle) * Width * 0.45);

                int py = Y + Height / 2 +
                    (int)(Math.Sin(angle) * Height * 0.45);

                points[i] = new Point(px, py);
            }
        }

        public override string Name
        {
            get { return "Олон өнцөгт"; }
        }

        public override void Draw(Graphics g)
        {
            using (var brush = MakeFill())
            using (var pen = MakePen())
            {
                g.FillPolygon(brush, points);
                g.DrawPolygon(pen, points);
            }
        }
    }
}