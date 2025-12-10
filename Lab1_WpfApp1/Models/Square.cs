using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FiguresWPF.Models
{
    public class Square : Figure
    {
        private double sideLength;

        public Square(double x, double y, double side, Canvas canvas)
            : base(x, y, canvas)
        {
            sideLength = side;
        }

        protected override Shape CreateShape()
        {
            return new Rectangle()
            {
                Width = sideLength,
                Height = sideLength,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
            };
        }
    }
}
