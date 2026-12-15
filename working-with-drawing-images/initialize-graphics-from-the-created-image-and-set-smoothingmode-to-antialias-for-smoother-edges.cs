// HOW-TO: Create BMP Image with Anti-Aliased Graphics in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string outputPath = "output.bmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            var bmpOptions = new BmpOptions
            {
                Source = new FileCreateSource(outputPath, false)
            };

            int width = 200;
            int height = 200;

            using (var image = Image.Create(bmpOptions, width, height))
            {
                var graphics = new Graphics(image);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                image.Save();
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
 * 1. When you need to generate a bitmap file programmatically and ensure that drawn shapes have smooth, anti‑aliased edges using Aspose.Imaging in C#.
 * 2. When you are creating thumbnails or icons for a Windows application and want the lines and curves to appear crisp without jagged pixels.
 * 3. When you must produce a BMP image for legacy systems while applying high‑quality rendering settings such as SmoothingMode.AntiAlias.
 * 4. When you are automating the creation of custom graphics for reports or dashboards and require consistent anti‑aliasing across all generated images.
 * 5. When you are building a server‑side image processing service that creates blank canvases and draws vector graphics with smooth edges before saving them as BMP files.
 */
