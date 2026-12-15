// HOW-TO: Create BMP Image with Green Ellipse and Get Byte Array in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-27
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Bmp;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output\\ellipse.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            int width = 200;
            int height = 200;

            BmpOptions bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                Graphics graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                Pen pen = new Pen(Aspose.Imaging.Color.Green, 5);
                RectangleF rect = new RectangleF(10, 10, width - 20, height - 20);
                graphics.DrawEllipse(pen, rect);

                image.Save();
            }

            byte[] imageBytes = File.ReadAllBytes(outputPath);
            Console.WriteLine($"Byte array length: {imageBytes.Length}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to generate a BMP thumbnail with a highlighted green ellipse for a reporting dashboard and send it over a web API as a byte array.
 * 2. When an automated testing tool must create a sample BMP file with a specific shape to validate image‑processing pipelines without using external assets.
 * 3. When a desktop application requires on‑the‑fly creation of a BMP icon containing a green ellipse and needs the raw bytes to embed in a custom file format.
 * 4. When a server‑side service has to produce a BMP graphic with a thick ellipse for a PDF watermark and store the image data in a database as a byte array.
 * 5. When a game engine needs to generate a simple BMP texture with a green ellipse at runtime and pass the pixel data directly to the rendering engine.
 */
