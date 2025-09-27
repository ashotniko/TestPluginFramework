namespace TestPluginFramework
{
    public interface IImageEffect
    {
        string EffectName { get; }
        void Apply(ImageContext context, object? parameter = null);
    }

}
