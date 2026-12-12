# RayTracer in C#

A CPU ray tracer built from scratch in **C# (.NET 9)**. An educational project based on Peter Shirley's [*Ray Tracing in One Weekend*](https://raytracing.github.io/books/RayTracingInOneWeekend.html) and expanded.

![Main Render](docs/renders/main.png)

## Sample Renders

| Scene 1 | Scene 2 |
| :---: | :---: |
| ![Sample 1](docs/renders/sample1.png) | ![Sample 2](docs/renders/sample2.png) |
| *1280×720, 1000 SPP* | *1920×1080, 1000 SPP* |

## Features

- **Path Tracing Core** — Iterative Monte Carlo ray tracing with configurable bounce depth, multi-sample anti-aliasing (SPP).
- **Performance** — Bounding Volume Hierarchy (**BVH**) acceleration tree (scene-level and per-mesh), multi-threaded rendering.
- **Geometry & 3D Models** — Primitives (`Sphere`, `Plane`, `Quad`, `Triangle`) plus custom **Wavefront `.obj` and `.mtl` loaders** for 3D meshes.
- **Materials** — Diffuse matte (`Lambertian`), Mirror/Brushed reflections (`Metal`), and Light-Emitting (`EmissiveMaterial`).
- **Output** — Image export to `.png` (via [SkiaSharp](https://github.com/mono/SkiaSharp)) or `.ppm`.

## Project Structure

- **`RayTracer.Lib`** — Core rendering library.
- **`RayTracer.App`** — Console application that configures the 3D scene, camera, and render settings.

## Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## References

- Peter Shirley, Trevor David Black, Steve Hollasch — [*Ray Tracing in One Weekend*](https://raytracing.github.io/books/RayTracingInOneWeekend.html)

## Disclaimer

This project was created strictly for educational purposes and is provided "as is", without warranty of any kind .
