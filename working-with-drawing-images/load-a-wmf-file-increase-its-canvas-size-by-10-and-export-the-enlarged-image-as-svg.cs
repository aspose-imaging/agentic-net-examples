// HOW-TO: Increase WMF Canvas Size by 10% and Export to SVG in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-30
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.wmf";
            string outputPath = "output/output.svg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image wmfImage = Image.Load(inputPath))
            {
                int newWidth = (int)(wmfImage.Width * 1.1);
                int newHeight = (int)(wmfImage.Height * 1.1);

                wmfImage.Resize(newWidth, newHeight);
                wmfImage.Save(outputPath, new SvgOptions());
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
 * 1. When you need to embed a legacy WMF diagram into a web page that only supports SVG, you can enlarge the canvas and convert it to SVG using C#.
 * 2. When preparing print‑ready assets, a developer may want to increase the size of a WMF logo by 10 % before converting it to scalable SVG for high‑resolution output.
 * 3. When integrating old WMF icons into a modern UI, you can programmatically resize them and export as SVG to maintain crispness on high‑DPI screens.
 * 4. When automating batch processing of WMF files, you might need to uniformly enlarge each image and save them as SVG for downstream vector editing tools.
 * 5. When a client requests a slightly larger version of a WMF illustration for a presentation, you can use C# to resize the canvas and deliver the result in SVG format.
 */
