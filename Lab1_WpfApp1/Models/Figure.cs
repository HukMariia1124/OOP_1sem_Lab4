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


    public void ApplyAppearance()
    {
        Shape.Fill = FillColor;

        ApplySize();
        UpdatePosition();
    }
    protected void ApplySize()
    {
        BaseScale.ScaleX = Size;
        BaseScale.ScaleY = Size;
    }
    public void UpdatePosition()
    {
        double left = X - (Shape.Width / 2.0);
        double top = Y - (Shape.Height / 2.0);

        Canvas.SetLeft(Shape, left);
        Canvas.SetTop(Shape, top);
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
        double canvasWidth = canvas.ActualWidth;
        double canvasHeight = canvas.ActualHeight;

        double halfShapeWidth = (Shape.Width * BaseScale.ScaleX) / 2.0;
        double halfShapeHeight = (Shape.Height * BaseScale.ScaleY) / 2.0;

        // 1. Ліва стінка
        if (X - halfShapeWidth <= 0)
        {
            X = halfShapeWidth; // Жорстка корекція, щоб не застрягло в стіні
            _ = BounceDeform("X", Math.Abs(DX * SpeedMultiplier));
            DX = -DX;
        }
        // 2. Права стінка
        else if (X + halfShapeWidth >= canvasWidth)
        {
            X = canvasWidth - halfShapeWidth; // Корекція
            _ = BounceDeform("X", Math.Abs(DX * SpeedMultiplier));
            DX = -DX;
        }

        // 3. Верхня стінка
        if (Y - halfShapeHeight <= 0)
        {
            Y = halfShapeHeight;
            _ = BounceDeform("Y", Math.Abs(DY * SpeedMultiplier));
            DY = -DY;
        }
        // 4. Нижня стінка
        else if (Y + halfShapeHeight >= canvasHeight)
        {
            Y = canvasHeight - halfShapeHeight;
            _ = BounceDeform("Y", Math.Abs(DY * SpeedMultiplier));
            DY = -DY;
        }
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

        for (int i = 0; i < 5; i++)
        {
            BounceScale.ScaleX = Lerp(BounceScale.ScaleX, targetX, 0.5);
            BounceScale.ScaleY = Lerp(BounceScale.ScaleY, targetY, 0.5);
            await Task.Delay(10);
        }

        for (int i = 0; i < 5; i++)
        {
            BounceScale.ScaleX = Lerp(BounceScale.ScaleX, 1, 0.5);
            BounceScale.ScaleY = Lerp(BounceScale.ScaleY, 1, 0.5);
            await Task.Delay(10);
        }
    }
    private double Lerp(double a, double b, double t) => a + (b - a) * t;
}
