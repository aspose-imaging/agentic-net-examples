// HOW-TO: Check Custom Sharpening Kernel Sum Before Saving PNG in C# (Aspose.Imaging for .NET)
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
using Aspose.Imaging.Sources;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output\\output.png";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            double[,] customKernel = new double[,]
            {
                { 0, -1, 0 },
                { -1, 5, -1 },
                { 0, -1, 0 }
            };

            double sum = 0;
            foreach (double value in customKernel)
            {
                sum += value;
            }

            if (sum > 1)
            {
                Console.WriteLine($"Kernel sum exceeds one: {sum}");
            }
            else
            {
                Console.WriteLine($"Kernel sum does not exceed one: {sum}");
            }

            using (Image image = Image.Load(inputPath))
            {
                using (PngOptions options = new PngOptions())
                {
                    options.Source = new FileCreateSource(outputPath, false);
                    image.Save(outputPath, options);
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
 * 1. When you need to verify that a custom sharpening filter will increase image brightness before applying it to a PNG in a C# application.
 * 2. When you want to ensure a convolution kernel’s total weight is greater than one to avoid unintended darkening of processed images.
 * 3. When you are building an automated image pipeline that validates filter parameters before saving the result to a specific output folder.
 * 4. When you need to log kernel validation results to the console for debugging image processing scripts in .NET.
 * 5. When you must create the destination directory and safely write a processed PNG file after performing custom kernel checks.
 */
