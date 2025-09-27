namespace TestPluginFramework
{
    public class ImageProcessor
    {
        private readonly PluginManager pluginManager;

        public ImageProcessor(PluginManager pluginManager)
        {
            this.pluginManager = pluginManager;
        }

        public void ApplyEffect(ImageContext context, List<(string effect, object? param)> effects)
        {
            foreach (var (effect, param) in effects)
            {
                var plugin = this.pluginManager.GetPluggin(effect);
                try
                {
                    plugin?.Apply(context, param);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error applying effect {effect}: {ex.Message}");
                }
            }
        }
    }
}
