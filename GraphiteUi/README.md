# GraphiteUi

Blazor UI component library with static SSR and interactive rendering support.

Requirements: .NET 11, a Blazor Web App host, Tailwind CSS v4.

## Install

```bash
dotnet add package GraphiteUi
dotnet add package GraphiteUi --prerelease
```

Use the second command while only prerelease versions are published.

## Setup

1. Register services (note the `GraphiteUI` casing):

   ```csharp
   using GraphiteUI.Extensions;

   builder.Services.AddGraphiteUi();
   ```

2. Add to `_Imports.razor`: `@using GraphiteUi.Components` and `@using GraphiteUi.Common`.
3. Import the library stylesheet after Tailwind in your app CSS. `GraphiteUi.props` copies it to `bin/GraphiteUi/Styles`:

   ```css
   @import "tailwindcss";
   @import "../bin/GraphiteUi/Styles/graphite-ui.css";
   ```

   The import path is relative to your CSS file.

4. Place `<DialogHost @rendermode="InteractiveServer" />` and `<UiToastHost @rendermode="InteractiveServer" />` in your layout.

## Usage

```razor
<UiButton Color="ThemeColor.Primary">Click me</UiButton>
```

## Reference

Full component, parameter, service and theme reference: https://github.com/IvanDmitriev1/GraphiteUi/blob/master/docs/API.md. The same file ships in the package as `API.md` at `~/.nuget/packages/graphiteui/<version>/API.md`.

## Development builds

Development builds are published to the GitHub Packages feed `https://nuget.pkg.github.com/IvanDmitriev1/index.json`. Reading it requires a GitHub token with `read:packages`.
