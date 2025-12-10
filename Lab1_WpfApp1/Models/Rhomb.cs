using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows;

namespace FiguresWPF.Models
{
    public class Rhomb : Figure
    {
        private double horDiagLen;
        private double vertDiagLen;

        public Rhomb(double x, double y, double hor, double vert, Canvas canvas)
            : base(x, y, canvas)
        {
            horDiagLen = hor;
            vertDiagLen = vert;
        }

        protected override Shape CreateShape()
        {
            Polygon poly = new Polygon()
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2,
            };

            poly.Points = new PointCollection()
            {
                new Point(horDiagLen/2, 0),
                new Point(horDiagLen, vertDiagLen/2),
                new Point(horDiagLen/2, vertDiagLen),
                new Point(0, vertDiagLen/2)
            };

            poly.Width = horDiagLen;
            poly.Height = vertDiagLen;

            return poly;
        }
    }
}
