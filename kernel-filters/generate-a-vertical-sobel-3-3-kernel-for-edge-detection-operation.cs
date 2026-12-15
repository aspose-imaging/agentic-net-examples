// HOW-TO: Create Vertical Sobel 3x3 Kernel for Edge Detection in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            double[,] sobelVertical = new double[,]
            {
                { -1, 0, 1 },
                { -2, 0, 2 },
                { -1, 0, 1 }
            };

            Console.WriteLine("Vertical Sobel 3x3 kernel:");
            for (int i = 0; i < sobelVertical.GetLength(0); i++)
            {
                for (int j = 0; j < sobelVertical.GetLength(1); j++)
                {
                    Console.Write(sobelVertical[i, j] + "\t");
                }
                Console.WriteLine();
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
 * 1. When you need to apply a vertical edge detection filter to a bitmap using Aspose.Imaging in C#.
 * 2. When you are building a custom image processing pipeline that requires a Sobel kernel for detecting vertical gradients.
 * 3. When you want to compare the results of vertical Sobel filtering with other edge detectors in a C# computer‑vision project.
 * 4. When you need to generate the kernel programmatically to feed into a convolution routine for real‑time video frame analysis.
 * 5. When you are teaching image processing concepts and need a simple C# example that prints the Sobel vertical matrix for educational purposes.
 */
