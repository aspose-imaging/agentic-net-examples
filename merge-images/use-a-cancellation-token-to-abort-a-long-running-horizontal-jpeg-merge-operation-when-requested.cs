// HOW-TO: Cancel Long Running Horizontal JPEG Merge with CancellationToken in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-24
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded paths
            string inputDirectory = "InputImages";
            string outputPath = "Output/merged.jpg";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Cancellation token setup
            var cts = new CancellationTokenSource();
            Task.Run(() =>
            {
                Console.WriteLine("Press any key to cancel the operation...");
                Console.ReadKey(true);
                cts.Cancel();
            });

            // Collect JPEG files
            string[] imageFiles = Directory.GetFiles(inputDirectory, "*.jpg");
            if (imageFiles.Length == 0)
            {
                Console.Error.WriteLine($"No JPEG files found in directory: {inputDirectory}");
                return;
            }

            // Validate each input file exists
            foreach (string file in imageFiles)
            {
                if (!File.Exists(file))
                {
                    Console.Error.WriteLine($"File not found: {file}");
                    return;
                }
            }

            // Gather sizes
            List<Size> sizes = new List<Size>();
            foreach (string file in imageFiles)
            {
                if (cts.Token.IsCancellationRequested)
                {
                    Console.WriteLine("Operation cancelled before size collection.");
                    return;
                }

                using (RasterImage img = (RasterImage)Image.Load(file))
                {
                    sizes.Add(img.Size);
                }
            }

            int totalWidth = sizes.Sum(s => s.Width);
            int maxHeight = sizes.Max(s => s.Height);

            // Create JPEG options with bound output source
            Source outputSource = new FileCreateSource(outputPath, false);
            JpegOptions jpegOptions = new JpegOptions() { Source = outputSource, Quality = 100 };

            // Create canvas
            using (JpegImage canvas = (JpegImage)Image.Create(jpegOptions, totalWidth, maxHeight))
            {
                int offsetX = 0;
                foreach (string file in imageFiles)
                {
                    if (cts.Token.IsCancellationRequested)
                    {
                        Console.WriteLine("Operation cancelled during merging.");
                        return;
                    }

                    using (RasterImage img = (RasterImage)Image.Load(file))
                    {
                        Rectangle bounds = new Rectangle(offsetX, 0, img.Width, img.Height);
                        canvas.SaveArgb32Pixels(bounds, img.LoadArgb32Pixels(img.Bounds));
                        offsetX += img.Width;
                    }
                }

                // Save the bound image
                canvas.Save();
            }

            Console.WriteLine($"Horizontal merge completed. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a desktop application needs to combine dozens of high‑resolution JPEG photos side‑by‑side but must let the user abort the operation if it takes too long.
 * 2. When a server‑side service creates panoramic images from a folder of JPEG tiles and wants to stop processing on a timeout or user request.
 * 3. When an automated batch job merges product catalog images horizontally and requires graceful cancellation to avoid wasting resources during a deployment rollback.
 * 4. When a photo‑editing tool offers a “Merge Images” feature and needs to monitor a cancellation token to respond to a cancel button press.
 * 5. When a cloud function processes large JPEG collections for a slideshow and must terminate the merge early if the function exceeds its execution limit.
 */
