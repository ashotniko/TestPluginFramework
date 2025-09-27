namespace TestPluginFramework
{
    public class ImageContext
    {
        public string FileName { get; }
        public List<string> Effects { get; } = [];

        public ImageContext(string fileName)
        {
            this.FileName = fileName;
        }

    }

}
