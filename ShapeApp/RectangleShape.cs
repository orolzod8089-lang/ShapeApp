using System.Drawing;

namespace ShapeApp
{
    public class RectangleShape : Shape
    {
        public RectangleShape(Rectangle b, Color c)
            : base(b, c)
        {
        }

        public override string Name
        {
            get { return "Тэгш өнцөгт"; }
        }

        public override void Draw(Graphics g)
        {
            using (var brush = MakeFill())
            using (var pen = MakePen())
            {
                g.FillRectangle(brush, Bounds);
                g.DrawRectangle(pen, Bounds);
            }
        }
    }
}