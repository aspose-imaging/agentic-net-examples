// HOW-TO: Draw Subpixel Accurate Line on BMP Using Aspose.Imaging C# (Aspose.Imaging for .NET)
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

            var bmpOptions = new BmpOptions();
            bmpOptions.Source = new FileCreateSource(outputPath, false);

            int width = 200;
            int height = 200;

            using (Image image = Image.Create(bmpOptions, width, height))
            {
                var graphics = new Graphics(image);
                graphics.Clear(Aspose.Imaging.Color.White);

                var pen = new Pen(Aspose.Imaging.Color.Blue, 1);
                graphics.DrawLine(pen, 10.5f, 20.5f, 180.3f, 150.7f);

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
 * 1. When you need to generate a BMP diagram with precisely positioned lines for technical documentation.
 * 2. When creating a high‑resolution map overlay where sub‑pixel line placement improves visual alignment.
 * 3. When programmatically drawing anti‑aliased graphics on a BMP for a Windows desktop application.
 * 4. When exporting vector‑style line art to BMP while preserving exact coordinate accuracy in a C# service.
 * 5. When automating the production of custom UI mockups that require floating‑point line coordinates in Aspose.Imaging.
 */
