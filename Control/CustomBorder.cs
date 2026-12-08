using Microsoft.Maui.Controls.Shapes;

namespace PropertyApp.Control
{
    public class CustomBorder : Border
    {
        private static readonly Random _random = new Random();

        public CustomBorder()
        {
            StrokeThickness = 0;
            StrokeShape = new RoundRectangle
            {
                CornerRadius = new CornerRadius(
                    _random.Next(15, 45),
                    _random.Next(15, 45),
                    _random.Next(15, 45),
                    _random.Next(15, 45))
            };

            Loaded += OnBorderLoaded;
        }

        private async void OnBorderLoaded(object? sender, EventArgs e)
        {
            Opacity = 0;
            TranslationY = 40;
            Rotation = _random.Next(-4, 5);

            await Task.WhenAll(
                this.FadeTo(1, 450, Easing.CubicOut),
                this.TranslateTo(0, 0, 450, Easing.CubicOut),
                this.RotateTo(0, 450, Easing.CubicOut)
            );
        }
    }
}
