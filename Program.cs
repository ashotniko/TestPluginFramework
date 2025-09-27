namespace TestPluginFramework
{
    internal partial class Program
    {
        private static void Main(string[] args)
        {
            var pluginManager = new PluginManager();
            pluginManager.AddPlugin(new ResizeEffect());
            pluginManager.AddPlugin(new BlurEffect());
            pluginManager.AddPlugin(new GrayscaleEffect());

            var imageProcessor = new ImageProcessor(pluginManager);

            var imageContexts = new List<(ImageContext image, List<(string effect, object? param)> effects)>();

            while (true)
            {
                Console.Write("Enter image file name (or just press Enter to finish): ");
                var imageName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(imageName))
                {
                    break;
                }

                var image = new ImageContext(imageName.Trim());
                var effects = new List<(string effect, object? param)>();

                Console.WriteLine($"Adding effects for '{image.FileName}'.");
                while (true)
                {
                    Console.WriteLine("Choose effect:");
                    Console.WriteLine("  1) Resize (needs integer px)");
                    Console.WriteLine("  2) Blur   (needs integer radius)");
                    Console.WriteLine("  3) Grayscale (no parameter)");
                    Console.WriteLine("  4) Finish effects for this image");
                    Console.Write("Your choice: ");
                    var cmd = Console.ReadLine();

                    if (cmd == "4")
                    {
                        break;
                    }

                    switch (cmd)
                    {
                        case "1":
                        {
                            var px = InputHelper.ReadInt("Enter size in px (e.g., 100): ");
                            effects.Add(("Resize", px));
                            Console.WriteLine($"Added: Resize -> {px}px");
                            break;
                        }
                        case "2":
                        {
                            var radius = InputHelper.ReadInt("Enter blur radius (e.g., 2): ");
                            effects.Add(("Blur", radius));
                            Console.WriteLine($"Added: Blur -> radius {radius}");
                            break;
                        }
                        case "3":
                        {
                            effects.Add(("Grayscale", null));
                            Console.WriteLine("Added: Grayscale");
                            break;
                        }
                        default:
                            Console.WriteLine("Invalid choice. Try again.");
                            break;
                    }
                }

                if (effects.Count == 0)
                {
                    Console.WriteLine("No effects chosen for this image; skipping it.");
                }
                else
                {
                    imageContexts.Add((image, effects));
                    Console.WriteLine($"Saved pipeline for '{image.FileName}'.");
                }

                if (!InputHelper.YesNo("Add another image? (y/n): "))
                {
                    break;
                }
            }

            if (imageContexts.Count == 0)
            {
                Console.WriteLine("No images to process. Exiting.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Processing");
            foreach (var (image, effects) in imageContexts)
            {
                imageProcessor.ApplyEffect(image, effects);
                Console.WriteLine($"Processed {image.FileName}");
            }

            Console.WriteLine();
            Console.WriteLine("Result Logs");
            foreach (var (image, _) in imageContexts)
            {
                Console.WriteLine(image.FileName + ":");
                if (image.Effects is not null && image.Effects.Count > 0)
                {
                    foreach (var ef in image.Effects)
                    {
                        Console.WriteLine("  - " + ef);
                    }
                }
                else
                {
                    Console.WriteLine("  (no log available)");
                }
            }
        }
    }
}
