// HOW-TO: Convert PNG to HTML5 Canvas with Embedded Canvas Element in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        string inputPath = "input.png";
        string outputPath = "output/output.html";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new Html5CanvasOptions();
                image.Save(outputPath, options);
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
 * 1. When you need to display a server‑side PNG image on a web page without using an <img> tag, you can convert it to an HTML5 canvas element with Aspose.Imaging in C#.
 * 2. When building a reporting dashboard that embeds dynamically generated charts as raster graphics, you can export the chart image to a canvas‑based HTML snippet for seamless integration.
 * 3. When creating an offline HTML documentation that must include high‑resolution screenshots, converting the PNG files to canvas elements ensures they render correctly across browsers.
 * 4. When developing a web‑based image editor that loads existing PNG files into a canvas for further client‑side manipulation, this code provides the initial HTML5 canvas markup.
 * 5. When automating the generation of interactive tutorials that embed step‑by‑step images directly into HTML5 canvas elements, the conversion from PNG to canvas simplifies the workflow.
 */
