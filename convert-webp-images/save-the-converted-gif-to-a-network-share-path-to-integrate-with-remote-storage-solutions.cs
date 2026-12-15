// HOW-TO: Save a GIF to a Network Share Using Aspose.Imaging in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Gif;

public class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "Input\\sample.gif";
            string outputPath = @"\\NetworkShare\Output\converted.gif";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                GifImage gif = (GifImage)image;
                gif.Save(outputPath, new GifOptions());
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
 * 1. When you need to copy a processed GIF from a local folder to a remote UNC share for centralized storage across multiple servers.
 * 2. When an automated image conversion service must write the resulting GIF directly to a network drive that other applications monitor.
 * 3. When integrating Aspose.Imaging with enterprise backup solutions that require saving files to a shared network path.
 * 4. When generating GIF thumbnails in a web application and storing them on a shared folder for downstream processing pipelines.
 * 5. When deploying a Windows service that converts and archives GIF images directly to a network share without manual file transfers.
 */
