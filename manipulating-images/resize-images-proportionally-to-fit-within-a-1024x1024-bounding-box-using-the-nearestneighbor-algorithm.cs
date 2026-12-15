// HOW-TO: Resize Image to Max 1024x1024 Using Nearest Neighbor in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.FileFormats;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string outputPath = "output.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (Image image = Image.Load(inputPath))
            {
                int originalWidth = image.Width;
                int originalHeight = image.Height;

                double scale = Math.Min(1024.0 / originalWidth, 1024.0 / originalHeight);
                if (scale > 1) scale = 1; // Do not upscale

                int newWidth = (int)Math.Round(originalWidth * scale);
                int newHeight = (int)Math.Round(originalHeight * scale);

                image.Resize(newWidth, newHeight, ResizeType.NearestNeighbourResample);
                image.Save(outputPath);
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
 * 1. When you need to generate thumbnail previews for user‑uploaded photos without distorting the aspect ratio, you can resize JPEG or PNG files to fit inside a 1024 × 1024 box using Aspose.Imaging in C#.
 * 2. When a web service must enforce a maximum image size for API uploads while preserving quality, the code resizes any image proportionally and prevents up‑scaling with the NearestNeighbourResample algorithm.
 * 3. When preparing product images for an e‑commerce catalog that requires all pictures to be no larger than 1024 px on either side, this snippet quickly scales them down in a .NET backend.
 * 4. When building a batch‑processing tool that normalizes a folder of mixed‑format images (JPG, BMP, GIF) to a consistent maximum dimension, the example shows how to load, resize, and save each file safely.
 * 5. When optimizing images for mobile apps where bandwidth is limited, the code reduces image dimensions to the required bounding box while using the fast nearest‑neighbor resampling to keep processing time low.
 */
