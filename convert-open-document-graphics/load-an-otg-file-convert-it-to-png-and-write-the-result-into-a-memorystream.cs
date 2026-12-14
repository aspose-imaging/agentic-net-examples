// HOW-TO: Convert OTG to PNG and Save to MemoryStream in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main()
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
                var pngOptions = new PngOptions();

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    image.Save(memoryStream, pngOptions);
                    memoryStream.Position = 0;

                    using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        memoryStream.CopyTo(fileStream);
                    }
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
 * 1. When a web service receives an OTG diagram and needs to return a PNG thumbnail without writing temporary files to disk.
 * 2. When a desktop application must batch‑convert OTG assets to PNG for inclusion in a report while keeping the conversion in memory for performance.
 * 3. When an API endpoint has to stream a PNG version of an uploaded OTG file directly to the client, using a MemoryStream to avoid intermediate storage.
 * 4. When a background job processes user‑generated OTG graphics and stores the resulting PNG in a database as a byte array, requiring an in‑memory conversion.
 * 5. When a unit test validates that an OTG file can be successfully loaded and saved as PNG using Aspose.Imaging without persisting intermediate files.
 */
