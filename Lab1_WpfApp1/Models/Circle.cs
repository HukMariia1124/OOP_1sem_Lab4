using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Controls;

namespace FiguresWPF.Models
{
    public class Circle : Figure
    {
        private double radius;

        public Circle(double x, double y, double radius, Canvas canvas)
            : base(x, y, canvas)
        {
            this.radius = radius;
        }

        protected override Shape CreateShape()
        {
            return new Ellipse()
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
            };
        }
    }
}
