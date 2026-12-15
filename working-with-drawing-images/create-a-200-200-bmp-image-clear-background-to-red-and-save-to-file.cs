// HOW-TO: Create 200x200 Red BMP Image and Save to File in C# (Aspose.Imaging for .NET)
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
        try
        {
            string outputPath = "output.bmp";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            Source source = new FileCreateSource(outputPath, false);
            BmpOptions options = new BmpOptions() { Source = source };

            using (RasterImage canvas = (RasterImage)Image.Create(options, 200, 200))
            {
                Graphics graphics = new Graphics(canvas);
                graphics.Clear(Color.Red);
                canvas.Save();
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
 * 1. When you need to generate a solid‑color placeholder BMP for testing image pipelines in a .NET application.
 * 2. When you want to programmatically create a red thumbnail of a fixed size for UI icons without using external design tools.
 * 3. When an automated report requires a simple red bitmap as a background for overlaying dynamic graphics.
 * 4. When a legacy system only accepts BMP files and you must produce them on‑the‑fly from C# code.
 * 5. When you are benchmarking Aspose.Imaging performance by creating and saving a basic raster image repeatedly.
 */
