// HOW-TO: Crop Central 200x200 Region From WebP Image Using Aspose.Imaging C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Webp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.webp";
            string outputPath = "output/output.webp";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.Image img = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.FileFormats.Webp.WebPImage webp = img as Aspose.Imaging.FileFormats.Webp.WebPImage;
                if (webp == null)
                {
                    Console.Error.WriteLine("Input file is not a WebP image.");
                    return;
                }

                int cropWidth = 200;
                int cropHeight = 200;
                int x = (webp.Width - cropWidth) / 2;
                int y = (webp.Height - cropHeight) / 2;
                Aspose.Imaging.Rectangle rect = new Aspose.Imaging.Rectangle(x, y, cropWidth, cropHeight);
                webp.Crop(rect);

                WebPOptions options = new WebPOptions();
                webp.Save(outputPath, options);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate a 200 × 200 thumbnail from the center of a WebP picture for a gallery preview.
 * 2. When you must extract a central square region from a WebP asset to use as a profile avatar in a web application.
 * 3. When you are preprocessing WebP graphics for a responsive design and require a consistent 200 × 200 crop before further processing.
 * 4. When you want to automate cropping of uploaded WebP files on a server to ensure uniform dimensions for downstream image pipelines.
 * 5. When you need to replace part of an existing WebP file with a centered crop while preserving the original format and default encoding settings.
 */
