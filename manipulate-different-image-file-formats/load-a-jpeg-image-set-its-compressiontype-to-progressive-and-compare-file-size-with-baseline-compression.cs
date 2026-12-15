// HOW-TO: Compare Baseline and Progressive JPEG File Sizes in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.jpg";
            string baselinePath = "output/baseline.jpg";
            string progressivePath = "output/progressive.jpg";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(baselinePath));
            Directory.CreateDirectory(Path.GetDirectoryName(progressivePath));

            using (Image image = Image.Load(inputPath))
            {
                var baselineOptions = new JpegOptions();
                image.Save(baselinePath, baselineOptions);
            }

            using (Image image = Image.Load(inputPath))
            {
                var progressiveOptions = new JpegOptions
                {
                    CompressionType = JpegCompressionMode.Progressive
                };
                image.Save(progressivePath, progressiveOptions);
            }

            long baselineSize = new FileInfo(baselinePath).Length;
            long progressiveSize = new FileInfo(progressivePath).Length;

            Console.WriteLine($"Baseline JPEG size: {baselineSize} bytes");
            Console.WriteLine($"Progressive JPEG size: {progressiveSize} bytes");
            Console.WriteLine($"Size difference (progressive - baseline): {progressiveSize - baselineSize} bytes");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to decide whether to use progressive JPEGs to reduce bandwidth for web pages, you can compare their file sizes against baseline JPEGs using this code.
 * 2. When optimizing image assets for mobile apps, you can generate both standard and progressive JPEGs in C# and measure which format yields a smaller download size.
 * 3. When creating an automated image processing pipeline, you may want to log the size difference between baseline and progressive JPEG compression to monitor storage savings.
 * 4. When evaluating the impact of progressive JPEG compression on image quality versus file size, this code lets you generate both versions and compare their byte counts.
 * 5. When building a reporting tool that tracks image compression efficiency across a product catalog, you can use this snippet to save baseline and progressive JPEGs and record their size differences.
 */
