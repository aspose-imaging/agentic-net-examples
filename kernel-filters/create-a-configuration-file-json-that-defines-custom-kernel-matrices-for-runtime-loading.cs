// HOW-TO: Generate JSON Kernel Configuration File for Custom Image Filters in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace KernelConfigGenerator
{
    public class KernelDefinition
    {
        public string Name { get; set; }
        public double[][] Matrix { get; set; }
    }

    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded output path for the JSON configuration file
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output", "kernels.json");

                // Ensure the output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Define custom kernels
                var kernels = new List<KernelDefinition>
                {
                    new KernelDefinition
                    {
                        Name = "MotionBlur5x5",
                        Matrix = new double[][]
                        {
                            new double[] { 0.25, 0,    0,    0,    0    },
                            new double[] { 0,    0.2,  0,    0,    0    },
                            new double[] { 0,    0,    0.1,  0,    0    },
                            new double[] { 0,    0,    0,    0.2,  0    },
                            new double[] { 0,    0,    0,    0,    0.25 }
                        }
                    },
                    new KernelDefinition
                    {
                        Name = "Emboss3x3",
                        Matrix = new double[][]
                        {
                            new double[] { -2, -1, 0 },
                            new double[] { -1,  1, 1 },
                            new double[] {  0,  1, 2 }
                        }
                    },
                    new KernelDefinition
                    {
                        Name = "Sharpen3x3",
                        Matrix = new double[][]
                        {
                            new double[] {  0, -1,  0 },
                            new double[] { -1,  5, -1 },
                            new double[] {  0, -1,  0 }
                        }
                    },
                    new KernelDefinition
                    {
                        Name = "BlurBox5x5",
                        Matrix = new double[][]
                        {
                            new double[] { 0.04, 0.04, 0.04, 0.04, 0.04 },
                            new double[] { 0.04, 0.04, 0.04, 0.04, 0.04 },
                            new double[] { 0.04, 0.04, 0.04, 0.04, 0.04 },
                            new double[] { 0.04, 0.04, 0.04, 0.04, 0.04 },
                            new double[] { 0.04, 0.04, 0.04, 0.04, 0.04 }
                        }
                    },
                    new KernelDefinition
                    {
                        Name = "EdgeDetection3x3",
                        Matrix = new double[][]
                        {
                            new double[] { -1, -1, -1 },
                            new double[] { -1,  8, -1 },
                            new double[] { -1, -1, -1 }
                        }
                    }
                };

                // Serialize to JSON
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(kernels, options);

                // Write JSON to file
                File.WriteAllText(outputPath, json);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to define motion blur, emboss, and sharpen kernels in a JSON file to load at runtime for Aspose.Imaging filters.
 * 2. When you want to programmatically create a configuration directory and ensure it exists before saving kernel definitions.
 * 3. When you need to serialize complex double matrix data into a portable JSON format for cross‑platform image processing pipelines.
 * 4. When you want to add new custom convolution kernels without recompiling the application by editing the generated kernels.json.
 * 5. When you are building a batch image processing service that reads kernel settings from a JSON file to apply different effects dynamically.
 */
