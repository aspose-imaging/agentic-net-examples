// HOW-TO: Limit Concurrency While Batch Converting Images to BMP in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-17
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";
            int maxConcurrency = 4;

            string[] inputFiles = Directory.GetFiles(inputFolder, "*.*", SearchOption.TopDirectoryOnly);

            SemaphoreSlim semaphore = new SemaphoreSlim(maxConcurrency);

            var tasks = new Task[inputFiles.Length];
            for (int i = 0; i < inputFiles.Length; i++)
            {
                string inputPath = inputFiles[i];
                tasks[i] = Task.Run(async () =>
                {
                    await semaphore.WaitAsync();
                    try
                    {
                        if (!File.Exists(inputPath))
                        {
                            Console.Error.WriteLine($"File not found: {inputPath}");
                            return;
                        }

                        string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".bmp");
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                        using (Image image = Image.Load(inputPath))
                        {
                            image.Save(outputPath, new BmpOptions());
                        }
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });
            }

            Task.WaitAll(tasks);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When a server needs to convert thousands of user‑uploaded photos to BMP without exhausting RAM, this code throttles the parallel conversions.
 * 2. When an automated nightly job processes a folder of mixed‑format images and must keep CPU and memory usage predictable, the semaphore limits the number of simultaneous loads.
 * 3. When integrating Aspose.Imaging into a desktop utility that resizes and saves images, limiting concurrency prevents out‑of‑memory crashes on low‑end machines.
 * 4. When deploying a cloud function that transforms incoming image files to BMP, controlling the parallelism ensures the function stays within the allocated memory quota.
 * 5. When building a migration script that moves legacy image assets to a new BMP‑based repository, the code safeguards against excessive memory consumption during bulk processing.
 */
