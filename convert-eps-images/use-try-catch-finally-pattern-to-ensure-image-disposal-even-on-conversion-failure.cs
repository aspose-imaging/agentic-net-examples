// HOW-TO: Convert PNG to JPEG in C# with Safe Disposal (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "Input/input.png";
        string outputPath = "Output/output.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        Image image = null;
        try
        {
            image = Image.Load(inputPath);
            image.Save(outputPath, new JpegOptions());
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            if (image != null)
                image.Dispose();
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When an application must batch‑convert user‑uploaded PNG images to JPEG for web delivery while guaranteeing that image resources are released even if a conversion error occurs.
 * 2. When a background service processes scanned PNG files and stores compressed JPEG versions, using try‑catch‑finally to handle missing files and ensure proper cleanup.
 * 3. When a desktop tool needs to resize and re‑encode PNG assets to JPEG, creating the output folder automatically and protecting against exceptions that could leak memory.
 * 4. When integrating image conversion into a CI pipeline, you want to verify PNG inputs exist, convert them to JPEG, and always dispose the Image object to avoid file locks.
 * 5. When building a microservice that receives PNG payloads, converts them to JPEG with default options, and must log errors without crashing while ensuring the image object is disposed in the finally block.
 */
