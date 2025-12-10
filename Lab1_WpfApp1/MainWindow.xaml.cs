using FiguresWPF.Models;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace FiguresWPF
{
    public partial class MainWindow : Window
    {
        List<Figure> figures = new();
        Figure selectedFigure = null;


        public MainWindow()
        {
            InitializeComponent();
        }

        private async void AddFigure(Figure fig)
        {
            fig.Init();
            figures.Add(fig);

            fig.Shape.MouseLeftButtonDown += (s, e) =>
            {
                selectedFigure = fig;

                fig.Shape.Stroke = Brushes.Red;

                foreach (var f in figures)
                    if (f != fig)
                        f.Shape.Stroke = Brushes.Black;

                SizeSlider.Value = fig.Size;
                SpeedSlider.Value = fig.SpeedMultiplier;
                foreach (ComboBoxItem item in ColorPicker.Items)
                {
                    string colorName = (string)item.Tag;
                    Brush brush = (Brush)new BrushConverter().ConvertFromString(colorName);
                    if (brush.ToString() == fig.FillColor.ToString())
                    {
                        ColorPicker.SelectedItem = item;
                        break;
                    }
                }
                e.Handled = true;
            };

            await fig.MoveLoop();
        }

        private void AddCircle_Click(object sender, RoutedEventArgs e)
        {
            AddFigure(new Circle(DrawCanvas.ActualWidth / 2,
                                 DrawCanvas.ActualHeight / 2,
                                 30, DrawCanvas));
        }

        private void AddSquare_Click(object sender, RoutedEventArgs e)
        {
            AddFigure(new Square(DrawCanvas.ActualWidth / 2,
                                 DrawCanvas.ActualHeight / 2,
                                 60, DrawCanvas));
        }

        private void AddRhomb_Click(object sender, RoutedEventArgs e)
        {
            AddFigure(new Rhomb(DrawCanvas.ActualWidth / 2,
                                DrawCanvas.ActualHeight / 2,
                                80, 50, DrawCanvas));
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (selectedFigure == null) return;

            switch (e.Key)
            {
                case Key.A:
                    selectedFigure.DX = -3;
                    selectedFigure.DY = 0;
                    break;

                case Key.D:
                    selectedFigure.DX = 3;
                    selectedFigure.DY = 0;
                    break;

                case Key.W:
                    selectedFigure.DX = 0;
                    selectedFigure.DY = -3;
                    break;

                case Key.S:
                    selectedFigure.DX = 0;
                    selectedFigure.DY = 3;
                    break;
            }
        }
        private void ColorPicker_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (selectedFigure == null) return;

            ComboBoxItem item = (ComboBoxItem)ColorPicker.SelectedItem;
            string colorName = (string)item.Tag;

            selectedFigure.FillColor = (Brush)new BrushConverter().ConvertFromString(colorName);
            selectedFigure.ApplyAppearance();
        }

        private void SizeSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (selectedFigure == null) return;

            selectedFigure.Size = SizeSlider.Value;
            selectedFigure.ApplyAppearance();
        }
        private void SpeedSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (selectedFigure == null) return;

            selectedFigure.SpeedMultiplier = SpeedSlider.Value;
        }
        private void MyCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (selectedFigure != null)
            {
                selectedFigure.Shape.Stroke = Brushes.Black;
                selectedFigure = null;
            }
        }
    }
}
