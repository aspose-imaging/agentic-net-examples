// HOW-TO: Convert EPS to PSD While Keeping Separate Layers in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Psd;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = Path.Combine("Input", "sample.eps");
            string outputPath = Path.Combine("Output", "sample.psd");

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                var options = new PsdOptions
                {
                    VectorizationOptions = new PsdVectorizationOptions
                    {
                        VectorDataCompositionMode = VectorDataCompositionMode.SeparateLayers
                    }
                };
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
 * 1. When you need to edit an EPS illustration in Photoshop without flattening the artwork, you can convert it to a PSD that retains each vector element as its own layer.
 * 2. When automating a graphics pipeline that receives EPS files from designers and must produce layered PSD files for further compositing, this code enables batch processing in C#.
 * 3. When preserving editability of vector graphics for a web‑to‑print workflow, converting EPS to PSD with separate layers ensures designers can adjust colors and positions later.
 * 4. When integrating Aspose.Imaging into a desktop application that imports EPS logos and exports them as layered PSDs for marketing teams, the code maintains the original layer structure.
 * 5. When migrating legacy EPS assets to a Photoshop‑based asset library while keeping the ability to isolate individual elements, this conversion keeps each vector component on its own PSD layer.
 */
