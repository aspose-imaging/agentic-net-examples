// HOW-TO: Create Multiple BMP Images with Centered Square Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputDirectory = "Output";
            Directory.CreateDirectory(outputDirectory);

            int[] sizes = new int[] { 100, 200, 300 };

            foreach (int size in sizes)
            {
                string outputPath = Path.Combine(outputDirectory, $"image_{size}.bmp");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                Source source = new FileCreateSource(outputPath, false);
                BmpOptions options = new BmpOptions() { Source = source };

                using (RasterImage canvas = (RasterImage)Image.Create(options, size, size))
                {
                    Graphics graphics = new Graphics(canvas);
                    graphics.Clear(Color.White);

                    int squareSize = size / 2;
                    int offset = (size - squareSize) / 2;

                    using (SolidBrush brush = new SolidBrush(Color.Black))
                    {
                        graphics.FillRectangle(brush, new Rectangle(offset, offset, squareSize, squareSize));
                    }

                    canvas.Save();
                }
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
 * 1. When you need to generate a set of placeholder BMP files of different dimensions with a centered logo or marker for testing UI layouts.
 * 2. When an automated build creates thumbnail sprites for game assets, each image must be a square BMP with a black square centered for alignment verification.
 * 3. When a reporting tool requires a series of uniformly sized bitmap charts where a central shape represents data points, and the sizes are defined at runtime.
 * 4. When a batch job must produce printable BMP templates of varying sizes, each containing a centered black square as a cut‑out guide.
 * 5. When a migration script converts legacy size specifications into actual bitmap files, using Aspose.Imaging to draw a centered square for each specified dimension.
 */
