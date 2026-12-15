// HOW-TO: Compare JPEG File Size Using Different Resize Types in C# (Aspose.Imaging for .NET)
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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string[] inputPaths = { "input1.png", "input2.jpg" };
            string outputDir = "Output";
            int newWidth = 200;
            int newHeight = 200;
            ResizeType[] resizeTypes = { ResizeType.NearestNeighbourResample, ResizeType.LanczosResample };
            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    return;
                }
                foreach (ResizeType rt in resizeTypes)
                {
                    using (Image img = Image.Load(inputPath))
                    {
                        img.Resize(newWidth, newHeight, rt);
                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                        string outputPath = Path.Combine(outputDir, $"{fileNameWithoutExt}_{rt}.jpg");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                        JpegOptions jpegOptions = new JpegOptions();
                        jpegOptions.Quality = 90;
                        img.Save(outputPath, jpegOptions);
                        long size = new FileInfo(outputPath).Length;
                        Console.WriteLine($"{outputPath}: {size} bytes (ResizeType: {rt})");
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
 * 1. When you need to generate thumbnail images for a web gallery and want to see which resampling algorithm gives the smallest JPEG file while maintaining acceptable quality.
 * 2. When optimizing product photos for an e‑commerce site and comparing NearestNeighbour and Lanczos resizing to balance load time and visual fidelity.
 * 3. When building an automated batch processor that creates multiple versions of the same image with different resize methods to evaluate storage savings.
 * 4. When preparing images for mobile apps and need to choose the resize algorithm that produces the lowest file size at a fixed JPEG quality.
 * 5. When performing a performance test on image‑processing pipelines to measure how different ResizeType settings affect output file size.
 */
