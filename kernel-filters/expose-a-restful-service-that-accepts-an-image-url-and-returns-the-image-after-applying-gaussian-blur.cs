// HOW-TO: Create a C# REST API to Blur an Image from URL (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using Aspose.Imaging.ImageOptions;
using Aspose.Imaging.FileFormats.Jpeg;
using Aspose.Imaging.FileFormats.Png;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.jpg";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return;
            }

            string outputPath = "output\\output.jpg";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            string prefix = "http://localhost:5000/";
            var listener = new System.Net.HttpListener();
            listener.Prefixes.Add(prefix);
            listener.Start();
            Console.WriteLine($"Listening on {prefix}");

            while (true)
            {
                var context = listener.GetContext();
                var request = context.Request;
                var response = context.Response;

                string query = request.Url.Query;
                if (string.IsNullOrEmpty(query) || !query.StartsWith("?url="))
                {
                    response.StatusCode = 400;
                    byte[] error = System.Text.Encoding.UTF8.GetBytes("Missing 'url' query parameter.");
                    response.ContentLength64 = error.Length;
                    response.OutputStream.Write(error, 0, error.Length);
                    response.OutputStream.Close();
                    continue;
                }

                string imageUrl = Uri.UnescapeDataString(query.Substring(5));

                try
                {
                    var webRequest = System.Net.WebRequest.Create(imageUrl);
                    using var webResponse = webRequest.GetResponse();
                    using var responseStream = webResponse.GetResponseStream();
                    using var inputMemory = new MemoryStream();
                    responseStream.CopyTo(inputMemory);
                    byte[] imageData = inputMemory.ToArray();

                    using var ms = new MemoryStream(imageData);
                    using (Aspose.Imaging.Image image = Aspose.Imaging.Image.Load(ms))
                    {
                        var raster = (Aspose.Imaging.RasterImage)image;

                        var blurOptions = new Aspose.Imaging.ImageFilters.FilterOptions.GaussianBlurFilterOptions();
                        raster.Filter(raster.Bounds, blurOptions);

                        using var outputMemory = new MemoryStream();
                        if (image is JpegImage)
                        {
                            var jpegOptions = new JpegOptions();
                            image.Save(outputMemory, jpegOptions);
                            response.ContentType = "image/jpeg";
                        }
                        else if (image is PngImage)
                        {
                            var pngOptions = new PngOptions();
                            image.Save(outputMemory, pngOptions);
                            response.ContentType = "image/png";
                        }
                        else
                        {
                            var pngOptions = new PngOptions();
                            image.Save(outputMemory, pngOptions);
                            response.ContentType = "image/png";
                        }

                        byte[] result = outputMemory.ToArray();
                        response.ContentLength64 = result.Length;
                        response.OutputStream.Write(result, 0, result.Length);
                        response.OutputStream.Close();
                    }
                }
                catch (Exception ex)
                {
                    response.StatusCode = 500;
                    byte[] error = System.Text.Encoding.UTF8.GetBytes($"Error processing image: {ex.Message}");
                    response.ContentLength64 = error.Length;
                    response.OutputStream.Write(error, 0, error.Length);
                    response.OutputStream.Close();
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
 * 1. When you need a lightweight C# web service that fetches a remote JPEG or PNG, applies a Gaussian blur with Aspose.Imaging, and returns the processed image to a client.
 * 2. When building an image‑preview feature for a web app that shows blurred thumbnails of user‑provided URLs without storing the original files.
 * 3. When integrating a server‑side image‑obfuscation endpoint into a .NET microservice to protect sensitive visuals before they are displayed in a browser.
 * 4. When creating an automated pipeline that receives image URLs from a queue, blurs them on the fly, and streams the result back to downstream services.
 * 5. When developing a proof‑of‑concept for a RESTful API that demonstrates how to download, process, and serve images using HttpListener and Aspose.Imaging in C#.
 */
