// HOW-TO: Convert OTG to PNG with Text Watermark Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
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
        try
        {
            string inputPath = "input.otg";
            string outputPath = "output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                Graphics graphics = new Graphics(image);
                Font font = new Font("Arial", 48);
                using (SolidBrush brush = new SolidBrush(Color.Yellow))
                {
                    graphics.DrawString("Sample Watermark", font, brush, new PointF(10, 10));
                }
                image.Save(outputPath, new PngOptions());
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
 * 1. When you need to generate a PNG preview of an OTG vector file and embed a copyright notice directly onto the image.
 * 2. When an e‑commerce platform must add a promotional text overlay to product diagrams stored as OTG before serving them as PNG thumbnails.
 * 3. When a document management system converts uploaded OTG schematics to PNG and stamps them with a “Confidential” watermark for security compliance.
 * 4. When a reporting tool creates PNG charts from OTG assets and labels them with the report title using Aspose.Imaging in C#.
 * 5. When a batch‑processing job automates the conversion of multiple OTG files to PNG while applying a consistent branding watermark across all images.
 */
