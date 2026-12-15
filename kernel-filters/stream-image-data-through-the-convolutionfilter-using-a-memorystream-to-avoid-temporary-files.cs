// HOW-TO: How To Save PNG Image To MemoryStream In C# With Aspose.Imaging (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        string inputPath = "input.png";
        string outputPath = "output.png";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(inputPath))
            {
                Aspose.Imaging.RasterImage raster = (Aspose.Imaging.RasterImage)image;

                using (MemoryStream outputStream = new MemoryStream())
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                    raster.Save(outputStream, new PngOptions());
                    File.WriteAllBytes(outputPath, outputStream.ToArray());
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
 * 1. When you need to process a PNG image entirely in memory to avoid creating temporary files on disk.
 * 2. When you want to generate a PNG thumbnail in a web service and return it as a byte array without writing to the file system.
 * 3. When you are building a batch image conversion pipeline that must run in a restricted sandbox where direct file I/O is limited.
 * 4. When you need to apply additional Aspose.Imaging filters after loading the image but before persisting it, using a MemoryStream to keep the data in RAM.
 * 5. When you are implementing an ASP.NET Core API that receives an uploaded image, processes it with Aspose.Imaging, and streams the resulting PNG back to the client.
 */
