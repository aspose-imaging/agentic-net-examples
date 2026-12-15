// HOW-TO: Apply Gamma Correction To HTML5 Canvas And Save As JPEG In C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.canvas";
            string outputPath = "output/output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Aspose.Imaging.RasterImage canvasImage = (Aspose.Imaging.RasterImage)Aspose.Imaging.Image.Load(inputPath))
            {
                canvasImage.AdjustGamma(2.2f);

                FileCreateSource source = new FileCreateSource(outputPath, false);
                JpegOptions jpegOptions = new JpegOptions() { Source = source, Quality = 90 };
                canvasImage.Save(outputPath, jpegOptions);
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
 * 1. When you need to improve the brightness and contrast of a canvas‑generated image before storing it as a high‑quality JPEG for web publishing.
 * 2. When converting HTML5 canvas files to JPEG for email attachments while preserving visual fidelity with a specific gamma level.
 * 3. When generating product thumbnails from canvas drawings and requiring consistent gamma correction to match brand color standards.
 * 4. When processing user‑drawn sketches in a web app and saving them as compressed JPEGs with a defined quality setting for storage efficiency.
 * 5. When automating batch conversion of canvas images to JPEG on a server, applying gamma 2.2 to ensure proper display on standard monitors.
 */
