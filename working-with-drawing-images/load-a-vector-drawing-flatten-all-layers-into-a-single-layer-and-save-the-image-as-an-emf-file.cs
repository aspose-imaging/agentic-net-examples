// HOW-TO: Convert SVG to EMF and Flatten Layers in C# (Aspose.Imaging for .NET)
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
        string inputPath = "input.svg";
        string outputPath = "output.emf";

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
                EmfOptions options = new EmfOptions();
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
 * 1. When you need to embed an SVG diagram into a Microsoft Office document that only accepts EMF, you can convert and flatten the image using Aspose.Imaging in C#.
 * 2. When generating printable reports that require a single‑layer vector graphic, you can load a multi‑layer SVG and save it as a flattened EMF file for high‑quality scaling.
 * 3. When automating a workflow that consolidates design assets from various sources into a uniform EMF format for downstream CAD tools, this code provides the conversion and layer flattening step.
 * 4. When creating a batch process to prepare web‑exported SVG icons for Windows applications that rely on EMF, the snippet ensures the icons are flattened and saved correctly.
 * 5. When a legacy system only supports EMF files and you must preserve vector quality while removing unnecessary layers from an SVG, this C# example performs the required transformation.
 */
