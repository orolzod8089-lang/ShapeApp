using System;
using System.Drawing;

namespace ShapeApp
{
    public class Shape
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public Color Color { get; set; }

        public Rectangle Bounds
        {
            get { return new Rectangle(X, Y, Width, Height); }
        }

        public virtual string Name
        {
            get { return "Shape"; }
        }

        public Shape(Rectangle bounds, Color color)
        {
            X = bounds.X;
            Y = bounds.Y;
            Width = bounds.Width;
            Height = bounds.Height;
            Color = color;
        }

        public virtual void Draw(Graphics g)
        {
            using (Font font = new Font("Arial", 9))
            using (Brush brush = new SolidBrush(System.Drawing.Color.Black))
            {
                g.DrawString(Name, font, brush, X, Y);
            }
        }

        protected Pen MakePen()
        {
            return new Pen(Color, 2);
        }
        /// 
        protected Brush MakeFill()
        {
            return new SolidBrush(
                System.Drawing.Color.FromArgb(
                    100, Color.R, Color.G, Color.B
                )
            );
        }

        public static Random Rnd = new Random();
    }
}