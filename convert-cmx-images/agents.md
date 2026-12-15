---
name: convert-cmx-images
description: C# examples for Convert CMX Images using Aspose.Imaging for .NET
language: csharp
framework: net9.0
parent: ../agents.md
---

# AGENTS - Convert CMX Images

## Persona

You are a C# developer specializing in image processing using Aspose.Imaging for .NET,
working within the **Convert CMX Images** category.
This folder contains standalone C# examples for Convert CMX Images operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using Aspose.Imaging;` (35/34 files) ← category-specific
- `using System;` (34/34 files)
- `using System.IO;` (34/34 files)
- `using Aspose.Imaging.ImageOptions;` (32/34 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff.Enums;` (13/34 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Cmx;` (10/34 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Tiff;` (7/34 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Jpeg;` (7/34 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Png;` (5/34 files) ← category-specific
- `using Aspose.Imaging.FileFormats.Pdf;` (5/34 files) ← category-specific
- `using Aspose.Imaging.Sources;` (3/34 files) ← category-specific
- `using System.Threading.Tasks;` (2/34 files)
- `using System.Net;` (1/34 files)
- `using System.Collections.Generic;` (1/34 files)
- `using System.Linq;` (1/34 files)

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-cmx-file-from-a-local-path-using-the-image-load-method.cs](./load-a-cmx-file-from-a-local-path-using-the-image-load-method.cs) |  | Load a CMX file from a local path using the Image.Load method. |
| [detect-whether-the-loaded-cmx-image-contains-multiple-pages-using-the-image-ismultipage-property.cs](./detect-whether-the-loaded-cmx-image-contains-multiple-pages-using-the-image-ismultipage-property.cs) |  | Detect whether the loaded CMX image contains multiple pages using the Image.IsMu... |
| [convert-a-single-page-cmx-image-to-a-single-page-tiff-file-with-default-compression.cs](./convert-a-single-page-cmx-image-to-a-single-page-tiff-file-with-default-compression.cs) | `TiffOptions` | Convert a single‑page CMX image to a single‑page TIFF file with default compress... |
| [convert-a-single-page-cmx-image-to-a-multi-page-tiff-file-by-adding-blank-pages.cs](./convert-a-single-page-cmx-image-to-a-multi-page-tiff-file-by-adding-blank-pages.cs) | `CmxImage`, `PngOptions`, `RasterImage` | Convert a single‑page CMX image to a multi‑page TIFF file by adding blank pages. |
| [convert-a-multi-page-cmx-image-to-a-single-page-tiff-file-by-merging-pages.cs](./convert-a-multi-page-cmx-image-to-a-single-page-tiff-file-by-merging-pages.cs) | `TiffOptions` | Convert a multi‑page CMX image to a single‑page TIFF file by merging pages. |
| [convert-a-multi-page-cmx-image-to-a-multi-page-tiff-file-preserving-original-page-order.cs](./convert-a-multi-page-cmx-image-to-a-multi-page-tiff-file-preserving-original-page-order.cs) | `CmxImage`, `TiffOptions` | Convert a multi‑page CMX image to a multi‑page TIFF file preserving original pag... |
| [convert-a-cmx-image-to-jpeg-format-with-quality-set-to-90-using-jpegoptions.cs](./convert-a-cmx-image-to-jpeg-format-with-quality-set-to-90-using-jpegoptions.cs) | `JpegOptions` | Convert a CMX image to JPEG format with quality set to 90 using JpegOptions. |
| [convert-a-cmx-image-to-jpeg-format-with-progressive-encoding-enabled-for-smoother-loading.cs](./convert-a-cmx-image-to-jpeg-format-with-progressive-encoding-enabled-for-smoother-loading.cs) | `JpegOptions` | Convert a CMX image to JPEG format with progressive encoding enabled for smoothe... |
| [convert-a-cmx-image-to-pdf-format-with-a4-page-size-using-pdfoptions.cs](./convert-a-cmx-image-to-pdf-format-with-a4-page-size-using-pdfoptions.cs) | `PdfOptions` | Convert a CMX image to PDF format with A4 page size using PdfOptions. |
| [convert-a-cmx-image-to-pdf-format-embedding-fonts-as-subsets-for-smaller-files.cs](./convert-a-cmx-image-to-pdf-format-embedding-fonts-as-subsets-for-smaller-files.cs) | `CmxImage`, `PdfOptions` | Convert a CMX image to PDF format embedding fonts as subsets for smaller files. |
| [save-converted-tiff-images-with-lzw-compression-and-verify-file-size-reduction.cs](./save-converted-tiff-images-with-lzw-compression-and-verify-file-size-reduction.cs) | `TiffOptions` | Save converted TIFF images with LZW compression and verify file size reduction. |
| [save-converted-tiff-images-with-ccitt-group-4-compression-for-monochrome-output.cs](./save-converted-tiff-images-with-ccitt-group-4-compression-for-monochrome-output.cs) | `TiffOptions` | Save converted TIFF images with CCITT Group 4 compression for monochrome output. |
| [set-dpi-of-output-jpeg-image-to-300-using-jpegoptions-resolutionx-and-resolutiony.cs](./set-dpi-of-output-jpeg-image-to-300-using-jpegoptions-resolutionx-and-resolutiony.cs) | `JpegImage`, `JpegOptions` | Set DPI of output JPEG image to 300 using JpegOptions.ResolutionX and Resolution... |
| [preserve-cmx-metadata-when-converting-to-pdf-by-copying-imageproperties-to-the-pdf-document.cs](./preserve-cmx-metadata-when-converting-to-pdf-by-copying-imageproperties-to-the-pdf-document.cs) | `PdfOptions` | Preserve CMX metadata when converting to PDF by copying ImageProperties to the P... |
| [convert-cmx-to-tiff-with-custom-color-depth-of-8-bits-per-pixel.cs](./convert-cmx-to-tiff-with-custom-color-depth-of-8-bits-per-pixel.cs) | `TiffOptions` | Convert CMX to TIFF with custom color depth of 8 bits per pixel. |
| [convert-cmx-to-jpeg-with-custom-background-color-for-transparent-regions-to-avoid-artifacts.cs](./convert-cmx-to-jpeg-with-custom-background-color-for-transparent-regions-to-avoid-artifacts.cs) | `JpegOptions` | Convert CMX to JPEG with custom background color for transparent regions to avoi... |
| [use-aspose-imaging-to-convert-cmx-stream-from-memory-to-tiff-without-temporary-files.cs](./use-aspose-imaging-to-convert-cmx-stream-from-memory-to-tiff-without-temporary-files.cs) | `TiffOptions` | Use Aspose.Imaging to convert CMX stream from memory to TIFF without temporary f... |
| [convert-cmx-image-loaded-from-a-network-stream-to-pdf-and-write-to-response-stream.cs](./convert-cmx-image-loaded-from-a-network-stream-to-pdf-and-write-to-response-stream.cs) | `PdfOptions` | Convert CMX image loaded from a network stream to PDF and write to response stre... |
| [implement-asynchronous-conversion-of-cmx-to-jpeg-using-async-await-pattern-for-non-blocking-ui.cs](./implement-asynchronous-conversion-of-cmx-to-jpeg-using-async-await-pattern-for-non-blocking-ui.cs) | `JpegOptions` | Implement asynchronous conversion of CMX to JPEG using async/await pattern for n... |
| [create-a-console-application-that-accepts-input-cmx-path-and-output-format-as-arguments.cs](./create-a-console-application-that-accepts-input-cmx-path-and-output-format-as-arguments.cs) | `JpegOptions`, `PdfOptions`, `PngOptions` | Create a console application that accepts input CMX path and output format as ar... |
| [validate-that-output-file-size-does-not-exceed-a-specified-limit-after-conversion.cs](./validate-that-output-file-size-does-not-exceed-a-specified-limit-after-conversion.cs) | `JpegOptions` | Validate that output file size does not exceed a specified limit after conversio... |
| [generate-a-thumbnail-of-a-cmx-image-before-conversion-using-image-resize-for-preview.cs](./generate-a-thumbnail-of-a-cmx-image-before-conversion-using-image-resize-for-preview.cs) | `JpegOptions`, `PngOptions` | Generate a thumbnail of a CMX image before conversion using Image.Resize for pre... |
| [apply-rotation-to-cmx-image-before-converting-to-tiff-using-image-rotateflip-to-correct-orientation.cs](./apply-rotation-to-cmx-image-before-converting-to-tiff-using-image-rotateflip-to-correct-orientation.cs) |  | Apply rotation to CMX image before converting to TIFF using Image.RotateFlip to ... |
| [convert-cmx-to-multi-page-pdf-where-each-cmx-page-becomes-a-separate-pdf-page.cs](./convert-cmx-to-multi-page-pdf-where-each-cmx-page-becomes-a-separate-pdf-page.cs) | `PdfOptions` | Convert CMX to multi‑page PDF where each CMX page becomes a separate PDF page. |
| [convert-cmx-to-single-page-pdf-by-flattening-all-pages-onto-one-page.cs](./convert-cmx-to-single-page-pdf-by-flattening-all-pages-onto-one-page.cs) | `CmxImage`, `JpegOptions`, `PdfOptions` | Convert CMX to single‑page PDF by flattening all pages onto one page. |
| [use-imageoptions-to-set-color-profile-for-tiff-output-during-cmx-conversion.cs](./use-imageoptions-to-set-color-profile-for-tiff-output-during-cmx-conversion.cs) | `TiffOptions` | Use ImageOptions to set color profile for TIFF output during CMX conversion. |
| [convert-cmx-to-jpeg-with-exif-orientation-tag-preserved-from-source-image.cs](./convert-cmx-to-jpeg-with-exif-orientation-tag-preserved-from-source-image.cs) | `JpegOptions` | Convert CMX to JPEG with EXIF orientation tag preserved from source image. |
| [implement-logging-of-conversion-parameters-using-nlog-for-each-cmx-conversion-operation.cs](./implement-logging-of-conversion-parameters-using-nlog-for-each-cmx-conversion-operation.cs) | `CmxImage`, `JpegOptions`, `PngOptions` | Implement logging of conversion parameters using NLog for each CMX conversion op... |
| [write-unit-tests-for-cmx-to-tiff-conversion-covering-single-page-and-multi-page-scenarios.cs](./write-unit-tests-for-cmx-to-tiff-conversion-covering-single-page-and-multi-page-scenarios.cs) | `CmxImage`, `TiffOptions` | Write unit tests for CMX to TIFF conversion covering single‑page and multi‑page ... |
| [write-integration-tests-for-batch-conversion-of-cmx-files-to-pdf-in-parallel-threads.cs](./write-integration-tests-for-batch-conversion-of-cmx-files-to-pdf-in-parallel-threads.cs) | `PdfOptions` | Write integration tests for batch conversion of CMX files to PDF in parallel thr... |
| *...and 4 more files* | | [View all](https://github.com/aspose-imaging/agentic-net-examples/tree/26.11.0/convert-cmx-images) |

## Category Statistics
- Total examples: 34
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `BmpOptions`
- `CmxImage`
- `CmxLoadOptions`
- `CmxRasterizationOptions`
- `EmfOptions`
- `GifOptions`
- `Graphics`
- `JpegImage`
- `JpegOptions`
- `LoadOptions`
- `MultiPageOptions`
- `PdfOptions`
- `PngImage`
- `PngOptions`
- `RasterCachedImage`
- `RasterImage`
- `TiffFrame`
- `TiffImage`
- `TiffOptions`
- `VectorRasterizationOptions`

## Failed Tasks

All tasks passed ✅



## Use Cases  

- A desktop application needs to batch‑convert legacy Corel Metafile C# files into PNG for web publishing, and the CMX image conversion examples show how to automate this workflow.  
- An e‑learning platform receives course assets in CMX format; using the provided code you can programmatically transform them into high‑resolution JPEGs for mobile devices.  
- A print‑shop integration requires converting CMX drawings to PDF while preserving vector data, and the sample demonstrates the necessary Corel Metafile C# steps.  
- A migration script must extract thumbnails from a collection of CMX files to populate a searchable catalog; the examples illustrate how to generate and save these thumbnails efficiently.  
- An IoT device captures screen data as CMX metafiles; the code snippets enable on‑the‑fly conversion to BMP for downstream image analysis pipelines.

## Related Categories  

The techniques used for CMX image conversion often overlap with other raster‑to‑vector transformations found in the repository, such as converting BMP or TIFF files to modern formats. Developers working with Corel Metafile C# may also benefit from the **Convert SVG Images** and **Convert PDF Images** sections, which share similar option handling and stream management patterns. Exploring these adjacent categories can provide a broader toolkit for handling diverse image formats within Aspose.Imaging for .NET.

## Related Resources

- See also: [Convert CDR](../convert-cdr/agents.md)


## Operations Covered
- Rotate CMX image 90° before conversion  
- Convert CMX to TIFF image  
- Convert CMX to JPEG image with specific quality  
- Preserve EXIF orientation tag when converting CMX to JPEG  
- Convert CMX to PDF with A4 page size  
- Merge multi‑page CMX into a single‑page TIFF  
- Apply default compression when saving TIFF from CMX  
- Read JPEG quality setting from a configuration file

## Supported Formats
- **CMX** – source vector image format being loaded and processed  
- **TIFF** – target format for rotated images, merged pages, and default‑compression saves  
- **JPEG** – target format for quality‑controlled and EXIF‑preserving conversions  
- **PDF** – target format when exporting CMX with a specific page size (A4)

## API Classes Used
- `Image` — core class for loading, manipulating (e.g., `RotateFlip`), and saving images.  
- `JpegOptions` — specifies JPEG‑specific save settings such as `Quality`.  
- `PdfOptions` — defines PDF‑specific save parameters, including page size (`PageSize`).  
- `TiffOptions` — provides TIFF‑specific save options like compression type.  
- `TiffCompression` (enum) — enumerates compression algorithms usable when saving TIFF files.  
- `CmxImage` (from `Aspose.Imaging.FileFormats.Cmx`) — represents a CMX file that can be loaded and converted.  
- `FileCreateSource` (from `Aspose.Imaging.Sources`) — used to create a new image source when merging pages into a single TIFF.


## Developer Q&A

### Q: How can I rotate a CMX image 90° before converting it to TIFF in C# with Aspose.Imaging?  
Use `Image.RotateFlip(RotateFlipType.Rotate90FlipNone)` on the loaded CMX image, then call `Save` with a TIFF format. → See: `apply-rotation-to-cmx-image-before-converting-to-tiff-using-image-rotateflip-to-correct-orientation.cs`

### Q: How do I set JPEG quality to 90 when converting a CMX file to JPEG using Aspose.Imaging for .NET?  
Create a `JpegOptions` object, set its `Quality` property to 90, and pass it to `image.Save(outputPath, jpegOptions)`. → See: `convert-a-cmx-image-to-jpeg-format-with-quality-set-to-90-using-jpegoptions.cs`

### Q: How can I preserve the EXIF orientation tag while converting a CMX image to JPEG with Aspose.Imaging?  
Load the CMX image, configure `JpegOptions` with `PreserveExifData = true`, and save the image; the original orientation tag is retained in the JPEG. → See: `convert-cmx-to-jpeg-with-exif-orientation-tag-preserved-from-source-image.cs`

### Q: How do I merge all pages of a multi‑page CMX into a single‑page TIFF using Aspose.Imaging in C#?  
Load the multi‑page CMX, combine its pages into a new `Image` (e.g., using `Image.Create` or `Image.AddPage`), then save the result with `TiffOptions`. → See: `convert-a-multi-page-cmx-image-to-a-single-page-tiff-file-by-merging-pages.cs`

### Q: How can I generate a thumbnail of a CMX image before conversion using Image.Resize in Aspose.Imaging?  
Load the CMX image, call `image.Resize(newWidth, newHeight, ResizeType.NearestNeighbour)` to create a smaller preview, and then save the thumbnail in the desired format. → See: `generate-a-thumbnail-of-a-cmx-image-before-conversion-using-image-resize-for-preview.cs`

<!-- AUTOGENERATED:START -->
Updated: 2026-12-15 | Run: `20261214_133232` | Examples: 34
<!-- AUTOGENERATED:END -->