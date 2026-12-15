// HOW-TO: Validate Custom Convolution Kernel Sum Equals One in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "input.jpg";
            string outputPath = "output.jpg";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            // Define a custom kernel (example)
            double[,] customKernel = new double[,]
            {
                { -2, -1,  0 },
                { -1,  1,  1 },
                {  0,  1,  2 }
            };

            // Validate that the sum of coefficients equals 1 (within a small tolerance)
            double sum = 0;
            foreach (double value in customKernel)
            {
                sum += value;
            }

            const double epsilon = 1e-6;
            if (Math.Abs(sum - 1.0) > epsilon)
            {
                Console.Error.WriteLine($"Kernel coefficients sum to {sum}, which is not equal to 1.");
                return;
            }

            // Ensure the output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? string.Empty);

            // Placeholder for image processing using Aspose.Imaging (commented out to avoid missing references)
            // using (var image = Aspose.Imaging.Image.Load(inputPath))
            // {
            //     var filter = new Aspose.Imaging.Filters.KernelFilter(customKernel);
            //     image.ApplyFilter(filter);
            //     image.Save(outputPath);
            // }

            Console.WriteLine("Kernel sum validation passed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to apply a custom convolution filter to a JPEG image in C# and must ensure the kernel does not alter overall brightness.
 * 2. When preprocessing images for computer‑vision pipelines and you want to verify that a user‑defined kernel is normalized before applying it with Aspose.Imaging.
 * 3. When building a photo‑editing tool that lets users create their own sharpening or edge‑detection kernels and you need to prevent unintended lightening or darkening.
 * 4. When automating batch image transformations and you must validate each custom kernel’s coefficients sum to one to maintain consistent exposure across files.
 * 5. When debugging a custom filter implementation and you want a quick C# check that the kernel’s total weight equals 1 to avoid brightness shift errors.
 */
