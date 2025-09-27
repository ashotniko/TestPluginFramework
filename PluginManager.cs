namespace TestPluginFramework
{
    public class PluginManager
    {
        private readonly Dictionary<string, IImageEffect> pluggins = [];

        public void AddPlugin(IImageEffect plugin)
        {
            try
            {
                this.pluggins[plugin.EffectName] = plugin;
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"Plugin with name {plugin.EffectName} is already registered.");
            }
        }

        public void RemovePlugin(IImageEffect plugin)
        {
            try
            {
                this.pluggins.Remove(plugin.EffectName);
            }
            catch (KeyNotFoundException)
            {
                Console.WriteLine($"Plugin with name {plugin.EffectName} not found.");
            }
        }

        public IImageEffect? GetPluggin(string name)
        {
            try
            {
                return this.pluggins[name];
            }
            catch (KeyNotFoundException)
            {
                Console.WriteLine($"Plugin with name {name} not found.");
                return null;
            }
        }

        public IEnumerable<string> ListOfPlugins()
        {
            return this.pluggins.Keys;
        }
    }
}
