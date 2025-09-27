namespace TestPluginFramework
{
    public class ResizeEffect : IImageEffect
    {
        public string EffectName => "Resize";

        public void Apply(ImageContext context, object? parameter = null)
        {
            context.Effects.Add($"Resized to {parameter}px");
        }
    }

    public class BlurEffect : IImageEffect
    {
        public string EffectName => "Blur";

        public void Apply(ImageContext context, object? parameter = null)
        {
            context.Effects.Add($"Blur applied with radius {parameter}");
        }
    }

    public class GrayscaleEffect : IImageEffect
    {
        public string EffectName => "Grayscale";

        public void Apply(ImageContext context, object? parameter = null)
        {
            context.Effects.Add("Converted to grayscale");
        }
    }

}
