# Build & Runtime Instructions

This project was built successfully, but you may encounter an issue where the compiled .exe does not run. This is a common problem related to missing native dependencies for the `LibUsbDotNet` library.

## The Problem

The `LibUsbDotNet` library requires a native USB library (e.g., `libusb-1.0.dll`) to function. The NuGet package includes these native libraries, but they are not always automatically copied to the final output directory (`bin/Debug` or `bin/Release`) during the build process.

When you run the .exe, the application immediately tries to load the native library, fails to find it, and crashes without an error message.

## The Solution

To fix this, you must manually copy the required native files to the output directory.

1.  **Find the NuGet Package Folder**: Locate the `LibUsbDotNet` package on your computer. If your solution has a `packages` folder, the path will be similar to this:
    `[Your Solution Folder]\packages\LibUsbDotNet.2.2.29\`

2.  **Locate the Native Libraries**: Inside the package folder, find the subdirectories for different system architectures (e.g., `lib\win-x86`, `lib\win-x64`).

3.  **Copy the DLLs**: Open the folder that matches your system's architecture (most modern systems are x64). Copy all the `.dll` files you find there.

4.  **Paste into Output Directory**: Paste the copied DLLs into your project's output directory, which is located at:
    `[Your Project Folder]\SPFlashToolV6_CSharp\bin\Debug\`

After copying the files, the .exe should run correctly.
