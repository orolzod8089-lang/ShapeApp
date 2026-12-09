using System.Drawing;

namespace ShapeApp
{
    public class LineShape : Shape
    {
        public LineShape(Rectangle b, Color c)
            : base(b, c)
        {
        }

        public override string Name
        {
            get { return "Шулуун"; }
        }

        public override void Draw(Graphics g)
        {
            using (Pen pen = MakePen())
            {
                g.DrawLine(
                    pen,
                    X,
                    Y,
                    X + Width,
                    Y + Height
                );
            }
        }
    }
}