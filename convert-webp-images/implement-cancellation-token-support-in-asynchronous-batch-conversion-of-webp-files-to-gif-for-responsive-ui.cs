// HOW-TO: Asynchronously Convert WebP Files to GIF with Cancellation Token in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-21
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Imaging;
using Aspose.Imaging.FileFormats.Webp;
using Aspose.Imaging.ImageOptions;

namespace WebpToGifBatch
{
    class Program
    {
        static async Task Main()
        {
            try
            {
                string inputDirectory = @"C:\Images\Input";
                string outputDirectory = @"C:\Images\Output";

                Directory.CreateDirectory(outputDirectory);

                var cts = new CancellationTokenSource();

                Task.Run(() =>
                {
                    Console.WriteLine("Press 'c' to cancel.");
                    while (Console.ReadKey(true).KeyChar != 'c')
                    {
                    }
                    cts.Cancel();
                });

                var token = cts.Token;

                var webpFiles = Directory.GetFiles(inputDirectory, "*.webp", SearchOption.TopDirectoryOnly);
                var tasks = new Task[webpFiles.Length];
                int i = 0;
                foreach (var inputPath in webpFiles)
                {
                    tasks[i++] = ProcessFileAsync(inputPath, outputDirectory, token);
                }

                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }

        static async Task ProcessFileAsync(string inputPath, string outputDirectory, CancellationToken token)
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".gif");

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();

                using (var webpImage = (WebPImage)Image.Load(inputPath))
                {
                    token.ThrowIfCancellationRequested();

                    var gifOptions = new GifOptions();
                    webpImage.Save(outputPath, gifOptions);
                }
            }, token);
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to batch‑convert a folder of WebP images to GIFs without freezing a desktop UI, you can run the conversion asynchronously and let the user cancel if it takes too long.
 * 2. When building a web service that processes user‑uploaded WebP pictures into GIFs on the server, you can use the cancellation token to abort the operation if the client disconnects.
 * 3. When creating a background task in a desktop application that monitors a directory and converts new WebP files to GIFs, the token lets you stop the task gracefully when the app shuts down.
 * 4. When implementing a responsive image‑processing pipeline that must respect user‑initiated cancellation (e.g., pressing a “Cancel” button) during large batch conversions, this code demonstrates the pattern.
 * 5. When optimizing resource usage in a multi‑threaded batch job that converts many WebP files to GIF, the cancellation token prevents unnecessary CPU work if the operation is no longer needed.
 */
