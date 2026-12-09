using System;
using System.Drawing;

namespace ShapeApp
{
    public class PieShape : Shape
    {
        private readonly float startAngle;
        private readonly float sweepAngle;

        public PieShape(Rectangle b, Color c)
            : base(b, c)
        {
            startAngle = Rnd.Next(0, 360);
            sweepAngle = Rnd.Next(45, 300);
        }

        public override string Name
        {
            get { return "Pie"; }
        }

        public override void Draw(Graphics g)
        {
            using (var brush = MakeFill())
            using (var pen = MakePen())
            {
                g.FillPie(brush, Bounds, startAngle, sweepAngle);
                g.DrawPie(pen, Bounds, startAngle, sweepAngle);
            }
        }
    }
}