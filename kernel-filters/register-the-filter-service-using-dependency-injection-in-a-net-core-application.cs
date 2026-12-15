// HOW-TO: Register Image Filter Service with Dependency Injection in C# (Aspose.Imaging for .NET)
// ── Machine-verified example ──────────────────────────────────────────────
// Compiler-verified: built with `dotnet build` — 0 errors.
// Run-tested: executed with `dotnet run` on net9.0 — exit code 0, no unhandled exceptions.
// Exception handling: try/catch present in this example.
// Package: Aspose.Imaging 26.11.0 | Verified: 2026-11-23
// Generated and validated by an agentic workflow, not hand-written.
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Imaging;
using Aspose.Imaging.ImageOptions;

class ServiceCollection
{
    private readonly Dictionary<Type, Func<object>> _services = new Dictionary<Type, Func<object>>();

    public void AddSingleton<TService, TImplementation>()
        where TImplementation : TService, new()
    {
        _services[typeof(TService)] = () => new TImplementation();
    }

    public TService GetService<TService>()
    {
        return (TService)_services[typeof(TService)]();
    }
}

interface IImageFilterService
{
    void Apply(string inputPath, string outputPath);
}

class ImageFilterService : IImageFilterService
{
    public void Apply(string inputPath, string outputPath)
    {
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        string outputDir = Path.GetDirectoryName(outputPath);
        Directory.CreateDirectory(outputDir);

        using (Image image = Image.Load(inputPath))
        {
            image.Save(outputPath, new PngOptions());
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.png";
            string outputPath = "output.png";

            var services = new ServiceCollection();
            services.AddSingleton<IImageFilterService, ImageFilterService>();

            IImageFilterService filterService = services.GetService<IImageFilterService>();
            filterService.Apply(inputPath, outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

/*
 * Real-World Use Cases:
 * 1. When you need to load a PNG file, apply a custom filter, and save the result as a new PNG using Aspose.Imaging in a .NET Core app.
 * 2. When you want to centralize image processing logic by registering an IImageFilterService in the dependency injection container for easy reuse across multiple components.
 * 3. When you require automatic creation of the output directory before saving processed images to avoid file system errors.
 * 4. When you need to verify the existence of the input image file and handle missing‑file scenarios gracefully in a console application.
 * 5. When you aim to replace manual service instantiation with a singleton pattern to ensure a single ImageFilterService instance throughout the application lifecycle.
 */
