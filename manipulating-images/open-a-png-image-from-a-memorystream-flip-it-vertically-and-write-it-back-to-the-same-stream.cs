// HOW-TO: Flip PNG Vertically From MemoryStream And Save Back In C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "input.png";
            string outputPath = "output.png";

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load file into a MemoryStream
            using (MemoryStream memoryStream = new MemoryStream())
            {
                using (FileStream fileStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
                {
                    fileStream.CopyTo(memoryStream);
                }

                // Reset stream position for reading
                memoryStream.Position = 0;

                // Load image from the MemoryStream
                using (Image image = Image.Load(memoryStream))
                {
                    // Flip vertically
                    image.RotateFlip(RotateFlipType.RotateNoneFlipY);

                    // Prepare stream for writing back
                    memoryStream.SetLength(0);
                    memoryStream.Position = 0;

                    // Save back to the same MemoryStream
                    image.Save(memoryStream);
                }

                // Optionally write the result to an output file
                memoryStream.Position = 0;
                using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    memoryStream.CopyTo(outFile);
                }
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
 * 1. When you need to flip a PNG image upside‑down in memory before sending it over a network.
 * 2. When processing user‑uploaded PNG files on a server and you must store the vertically flipped version without creating temporary files.
 * 3. When generating thumbnails for a PDF where the source PNG must be mirrored vertically using a stream‑based workflow.
 * 4. When integrating image manipulation into a Windows service that reads PNG data from a database BLOB, flips it, and writes it back to the same stream.
 * 5. When performing batch image transformations in a cloud function that reads PNGs into MemoryStream, applies a vertical flip, and saves the result to another location.
 */
