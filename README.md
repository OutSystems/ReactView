# ReactView

ReactView is a framework for building react.js based UIs that can be hosted in Avalonia/WPF applications.
Using this framework you can build .NET desktop applications that run on Windows or macOS (using the Avalonia version) and mix TypeScript and .NET code in the same app in a seamless way.

## Documentation

See the [Sample.Avalonia](Sample.Avalonia) project for an example of a Task List application that showcases most of the functionalities provided by this framework.

<p align="center">
  <img src="docs/images/screenshot.png" height="400">
</p>

## Getting Started

1) Add the ReactViewControl-Avalonia (or ReactViewControl-WPF) and ViewGenerator Nuget packages to your WPF/Avalonia project.
2) Follow [these](ViewGenerator/readme.txt "Instructions") intructions 
3) For more details check the Sample project.

## Web view engine

ReactView renders using the **native web view of the operating system** instead of a bundled Chromium (CefGlue is no longer used):

| OS | Web view | Avalonia | WPF |
|----|----------|----------|-----|
| macOS | WKWebView | ✔️ | - |
| Windows | WebView2 | ✔️ | ✔️ |
| Linux | - | Not supported | - |

✔️ Supported and verified | - Not applicable

Windows requires the Evergreen [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2) (preinstalled on Windows 11).
The web view lives in the [WebView](https://github.com/OutSystems/WebView) repository (`WebViewControl-Avalonia` and `WebViewControl-WPF` packages, which share the same WebView2 backend), see its README and `docs/NativeWebView.md`.

### Breaking changes

- **Web security is no longer disabled by default**: the web views of the operating system have no equivalent of the CORS headers that the CefGlue based control added to the `http(s)` fonts, stylesheets and frames, so the only option is to turn the same origin policy off for the whole view. Views that load cross origin resources must opt in with `ReactViewFactory.DisableWebSecurity`.
- **Linux is no longer supported**: creating a view throws `PlatformNotSupportedException`.
- `ReactView.ExternalResourceRequested` is not raised on macOS.
- `ReactView.TextDragging` is not raised on Windows, and `ReactView.FilesDragging` gets empty paths on Windows until the files are dropped.
- Synchronous `IExecutionEngine.EvaluateMethod` calls made from the UI thread process application events while waiting, so handlers can be re-entered. Prefer `EvaluateMethodAsync`.

## Running the tests

The tests are in [Tests.ReactView](Tests.ReactView) (NUnit). They create real web views, so they need a window and a web view runtime.

**Windows**

- Needs the Evergreen [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2). Build agents that do not have it can run [install-webview2-runtime.ps1](Tests.ReactView/scripts/install-webview2-runtime.ps1) in a step before the tests: it downloads a pinned Fixed Version runtime and sets `WEBVIEW2_BROWSER_EXECUTABLE_FOLDER`.
- Run them with `dotnet test` or from the IDE test runner:

```
dotnet test Tests.ReactView/Tests.ReactView.csproj
```

**macOS**

- Avalonia has to run in the main thread of the process, which the test host of `dotnet test` (and of the IDE test runners) does not give. There the tests are skipped with a message. Run them with `dotnet run` instead, which starts Avalonia in the main thread and runs the tests in another one:

```
dotnet run --project Tests.ReactView
```

- Use `-p:Platform=ARM64` on Apple silicon. Arguments of NUnitLite go after `--`, for example to run one fixture:

```
dotnet run --project Tests.ReactView -p:Platform=ARM64 -- --where "class == Tests.ReactView.CommonTests"
```

- In Rider use a *.NET Project* run configuration for `Tests.ReactView`, not the unit test runner.

## Releases
Stable binaries are released on NuGet, and contain everything you need to start creating ReactView based apps.
- [![ReactViewControl-Avalonia](https://img.shields.io/nuget/v/ReactViewControl-Avalonia.svg?style=flat&label=ReactView-Avalonia)](https://www.nuget.org/packages/ReactViewControl-Avalonia/)
- [![ReactViewControl-WPF](https://img.shields.io/nuget/v/ReactViewControl-WPF.svg?style=flat&label=ReactView-WPF)](https://www.nuget.org/packages/ReactViewControl-WPF/)
- [![ViewGenerator](https://img.shields.io/nuget/v/ViewGenerator.svg?style=flat&label=ViewGenerator)](https://www.nuget.org/packages/ViewGenerator/)

# View Generator

ViewGenerator is the companion tool of the ReactView framework which generates the C# code from the TypeScript declarations and is responsible for compiling and packing all the application assets into the app bundle.

## Build pre-requisites
- NodeJS

## ViewPacker

We have a node package, _**node-sass**_ which creates a folder of vendors for each OS. However, to generate these vendors, the following command needs to run in each OS:
Inside ViewPacker with node_modules installed, the user should run `node scripts/install.js` which will generate a new vendor folder inside `node_modules/node_sass/vendor/` for the user's selected OS. This new vendor folder (e.g. `darwin-x64-72/`) and its **binding.node** content file shall then be added to ViewPacker's `build/node-sass-vendors/`.

For now we are using the following node versions:
- 10.16.3
- 12.18.4

**Note:** If you wish to upgrade the node version at use, don't forget to delete/replace any previous bindings related to the OS (`darwin-x64-72/` represents node 12.X.X's version).

## Versioning
The versioning system works as follows:

`<major>.<minor>.<patch>`

Whenever you fix a bug, please increase the patch version. \
Whenever you bring a new feature, please increase the major version. \
Use the minor version for backwards compatible changes.


# TODO
- Improve documentation
