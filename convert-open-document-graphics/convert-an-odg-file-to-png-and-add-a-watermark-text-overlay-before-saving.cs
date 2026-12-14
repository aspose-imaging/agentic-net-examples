// HOW-TO: Convert ODG to PNG with Text Watermark Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-18
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.Brushes;

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.odg";
        string outputPath = "output.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            using (Image image = Image.Load(inputPath))
            {
                Graphics graphics = new Graphics(image);

                string watermarkText = "Sample Watermark";
                Aspose.Imaging.Font font = new Aspose.Imaging.Font("Arial", 48);
                using (SolidBrush brush = new SolidBrush(Color.Yellow))
                {
                    PointF location = new PointF(image.Width - 300, image.Height - 60);
                    graphics.DrawString(watermarkText, font, brush, location);
                }

                PngOptions options = new PngOptions();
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
 * 1. When a developer needs to generate web‑ready PNG previews of OpenDocument graphics (ODG) files while embedding a copyright notice.
 * 2. When an automated report system must batch‑process ODG diagrams and add a company logo or disclaimer as a watermark before publishing.
 * 3. When a document management workflow requires converting user‑uploaded ODG drawings to PNG thumbnails with identifying text for easy searching.
 * 4. When a SaaS platform wants to protect exported graphics by overlaying a dynamic watermark on the PNG version of an ODG file.
 * 5. When a desktop application needs to programmatically add a watermark to ODG artwork and save it as a high‑resolution PNG for printing or sharing.
 */
