using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows;


public abstract class Figure
{
    public double X;
    public double Y;

    protected Canvas canvas;
    public Shape Shape;

    public double DX = 0;
    public double DY = 0;

    public double Size = 1.0;
    public ScaleTransform BaseScale = new ScaleTransform(1, 1);
    public ScaleTransform BounceScale = new ScaleTransform(1, 1);

    public double SpeedMultiplier = 1.0;
    public Brush FillColor = Brushes.LightGray;

    public Figure(double x, double y, Canvas canvas)
    {
        X = x;
        Y = y;
        this.canvas = canvas;
    }

    protected abstract Shape CreateShape();

    public void Init()
    {
        Shape = CreateShape();
        Shape.Fill = FillColor;

        Shape.RenderTransform = new TransformGroup
        {
            Children =
        {
            BaseScale,
            BounceScale
        }
        };

        Shape.RenderTransformOrigin = new Point(0.5, 0.5);
        canvas.Children.Add(Shape);
        UpdatePosition();
    }

    public async Task BounceDeform(string axis, double speed)
    {

        double intensity = Math.Min(0.5, speed / (8.0 * Math.Sqrt(Size)));

        double targetX = 1;
        double targetY = 1;

        if (axis == "X")
        {
            targetX = 1 - intensity;
            targetY = 1 + intensity;
        }
        else
        {
            targetX = 1 + intensity;
            targetY = 1 - intensity;
        }

        // squash
        for (int i = 0; i < 5; i++)
        {
            BounceScale.ScaleX = Lerp(BounceScale.ScaleX, targetX, 0.5);
            BounceScale.ScaleY = Lerp(BounceScale.ScaleY, targetY, 0.5);
            await Task.Delay(10);
        }

        // stretch back
        for (int i = 0; i < 5; i++)
        {
            BounceScale.ScaleX = Lerp(BounceScale.ScaleX, 1, 0.5);
            BounceScale.ScaleY = Lerp(BounceScale.ScaleY, 1, 0.5);
            await Task.Delay(10);
        }
    }


    private double Lerp(double a, double b, double t) => a + (b - a) * t;

    public void UpdatePosition()
    {
        Canvas.SetLeft(Shape, X);
        Canvas.SetTop(Shape, Y);
    }

    public void ApplyAppearance()
    {
        Shape.Fill = FillColor;
        ApplySize();
        UpdatePosition();
    }

    public async Task MoveLoop()
    {
        while (true)
        {
            if (DX != 0 || DY != 0)
            {
                X += DX * SpeedMultiplier;
                Y += DY * SpeedMultiplier;

                BounceFromWalls();
                UpdatePosition();
            }

            await Task.Delay(16);
        }
    }

    private void BounceFromWalls()
    {
        double width = canvas.ActualWidth;
        double height = canvas.ActualHeight;

        double w = Shape.Width * BaseScale.ScaleX;
        double h = Shape.Height * BaseScale.ScaleY;

        // Бокові стінки
        if (X <= 0 || X + w >= width)
        {
            double speed = Math.Abs(DX * SpeedMultiplier);

            _ = BounceDeform("X", speed);   // 🔥 deform
            DX = -DX;                       // відскок
        }

        // Верх/низ
        if (Y <= 0 || Y + h >= height)
        {
            double speed = Math.Abs(DY * SpeedMultiplier);

            _ = BounceDeform("Y", speed);
            DY = -DY;
        }
    }
    protected void ApplySize()
    {
        BaseScale.ScaleX = Size;
        BaseScale.ScaleY = Size;
    }
}
