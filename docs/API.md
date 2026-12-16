# GraphiteUi API Reference

Package `GraphiteUi`, `net11.0`, Blazor Razor Class Library. Requires Tailwind CSS v4 in consuming app (library CSS uses `@theme`, `@utility`, `@custom-variant`).

- Render modes: static SSR, Interactive Server, Interactive WebAssembly. Most components render usable markup under static SSR; JS enhances after load.
- Supported hosts: Blazor Web App. JS enhancement loads through the Blazor Web App initializer `GraphiteUi.lib.module.js` (`beforeWebStart` / `afterWebStarted`, re-run on `enhancedload`). Standalone WebAssembly and `blazor.server.js` hosts get no JS enhancement. No `<script>` tag needed.
- Namespaces: components and services in `GraphiteUi.Components`, enums in `GraphiteUi.Common`, `UiComponentBase` in `GraphiteUi.Components.Bases`. `AddGraphiteUi` is in `GraphiteUi.Extensions`.
- Known gaps at end. Read before relying on a parameter.

---

## 1. Setup

```bash
dotnet add package GraphiteUi --prerelease
```

```csharp
using GraphiteUi.Extensions;

builder.Services.AddGraphiteUi();
```

`AddGraphiteUi()` registers scoped `IDialogService` and `IToastService`. Call in every render-mode host project: server `Program.cs` and `.Client/Program.cs` for an Auto or WebAssembly app.

`_Imports.razor`: `@using GraphiteUi.Components` and `@using GraphiteUi.Common`.

CSS: import library entrypoint after Tailwind. Never scan GraphiteUi sources. `GraphiteUi.props` copies package CSS to `bin/GraphiteUi/Styles`; set MSBuild property `GraphiteUiThemeDir` to copy elsewhere, update path.

```css
@import "tailwindcss";
@import "../../bin/GraphiteUi/Styles/graphite-ui.css";
@source "../../../MyApp.Client/**/*.razor";
```

Import and `@source` paths are relative to your CSS file.

Layout hosts, both with an interactive render mode:

```razor
<DialogHost @rendermode="InteractiveServer" />
<UiToastHost @rendermode="InteractiveServer" />
```

Reconnect popup: once per app, directly in `App.razor` `<body>`, no render mode. Never inside layouts, `@Body` or interactive components: enhanced navigation can replace the element Blazor cached. Remove the Blazor Web App template `ReconnectModal`: duplicate `id="components-reconnect-modal"` breaks both. Replaces the framework default UI when the Interactive Server (or Auto, on the server circuit) circuit drops. Never shown in static SSR or WebAssembly.

```razor
<body>
    <UiReconnectModal />
    <Routes />
</body>
```

Missing host throws at call time: `InvalidOperationException("No DialogHost present. Place <DialogHost /> in your layout.")` (same shape for `UiToastHost`).

Dark theme: `class="dark"` or `data-theme="dark"` on `<html>`. Light is the default.

---

## 2. Shared types

| Enum | Members (in order) |
|---|---|
| `ThemeColor` | `Inherit`, `Primary`, `Secondary`, `Success`, `Warning`, `Danger`, `Info` |
| `Size` | `Small`, `Medium`, `Large` |
| `Align` | `Start`, `Center`, `End` |
| `AlignItems` | `None`, `Baseline`, `Center`, `Start`, `End`, `Stretch` |
| `ButtonType` | `Button`, `Submit`, `Reset` (native HTML reset semantics) |
| `ButtonVariant` | `Solid`, `Outline`, `Ghost`, `Link` (appearance only; `As` still selects the element) |
| `InputType` | `Text`, `Password`, `Email` |
| `ToastPlacement` (`GraphiteUi.Components`) | `TopRight`, `TopCenter`, `BottomRight` |

Base blocks list only parameters declared on that type; component block lists only its own.

### `UiComponentBase`

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `As` | `string` | `"div"` | Root tag. Most components set own default. |
| `Class` | `string?` | `null` | Passed to root unchanged. Library selectors low specificity, so consumer utilities override them. |
| `AdditionalAttributes` | `IReadOnlyDictionary<string, object>?` | `null` | `CaptureUnmatchedValues`; splatted on root. |

Members: `ElementReference?` (public, protected setter; set by wrapping components and `UiToastHost`), `Rerender()`.

### `UiInputBase<TValue>`

Derives from Blazor `InputBase<TValue>`. No `As` (an `As` attribute becomes a plain HTML attribute), no `ElementReference`, no `Rerender()`.

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Class` | `string?` | `null` | |
| `Disabled` | `bool` | `false` | |
| `ReadOnly` | `bool` | `false` | |
| `Required` | `bool` | `false` | |
| `Value` / `ValueChanged` / `ValueExpression` | `TValue` / `EventCallback<TValue>` / `Expression<Func<TValue>>?` | | Blazor; use `@bind-Value`. |
| `DisplayName` | `string?` | `null` | Blazor. Used in validation messages. |
| `AdditionalAttributes` | `IReadOnlyDictionary<string, object>?` | `null` | Blazor. Landing element differs per input; see each block. |

Members: cascading `EditContext`; `protected internal bool IsInvalid` (`EditContext is not null && !EditContext.IsValid(FieldIdentifier)`).

### `UiDebouncedInputBase<TValue>`

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `DebounceDelay` | `int` | `0` | Milliseconds. `<= 0` commits on every `oninput`. A newer input cancels the pending one. |

Members: `Task DebounceAsync(string?)`; does nothing when `Disabled` or `ReadOnly`.

### `UiInputFieldBase<TValue>`

Floating-label field of `UiTextbox`, `UiNumbox<TValue>`, `UiSelect<TValue>`.

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Label` | `string?` | `null` | Textbox and Numbox float it; Select shows it above the trigger. Names the input. |
| `Placeholder` | `string?` | `null` | Also keeps Textbox and Numbox labels floated. |
| `Description` | `string?` | `null` | Rendered below field; linked with `aria-describedby`. |
| `Size` | `Size` | `Medium` | Height 32 / 40 / 48 px. |

`Class` goes raw to the outer `<div data-ui="input-field">` of Textbox and Numbox. `AdditionalAttributes` go on the inner `<input>`, not the root. Select passes `Class` raw to its popup root.

---

## 3. Components

### `UiAlert`
Base: `UiComponentBase` · Root: `<section>` · Interactive: dismiss needs an interactive render mode; no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Color` | `ThemeColor` | `Primary` | `Danger` switches `role` from `status` to `alert`. |
| `Title` | `string?` | `null` | |
| `ChildContent` | `RenderFragment?` | `null` | Body. |
| `StartContent` | `RenderFragment?` | `null` | Leading icon slot. |
| `Dismissible` | `bool` | `false` | Renders the dismiss button. |
| `ShowDismissButton` | `bool` | `true` | `false` keeps the button in the DOM, `hidden`, `tabindex="-1"`. |
| `Visible` | `bool` | `true` | `false` renders nothing. Supports `@bind-Visible`. |
| `VisibleChanged` | `EventCallback<bool>` | | |
| `OnDismiss` | `EventCallback` | | Fires after `VisibleChanged(false)`. |

### `UiAvatar`
Base: `UiComponentBase` · Root: `<span>` · Interactive: no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Src` | `string?` | `null` | Non-blank renders `<img>`; otherwise initials. |
| `Alt` | `string` | `"Avatar"` | |
| `Name` | `string?` | `null` | Initials = first and last word initial, uppercased; `"?"` when empty. |
| `Size` | `Size` | `Medium` | |

### `UiBadge`
Base: `UiComponentBase` · Root: `<span>` · Interactive: no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Color` | `ThemeColor` | `Primary` | |
| `Size` | `Size` | `Small` | Not `Medium`. |
| `ChildContent` | `RenderFragment?` | `null` | |

### `UiBreadcrumb`
Base: `UiComponentBase` · Root: `<nav>` · Interactive: no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `AriaLabel` | `string` | `"Breadcrumb"` | |
| `ChildContent` | `RenderFragment?` | `null` | Inside an `<ol>`; holds `UiBreadcrumbItem`s. |

### `UiBreadcrumbItem`
Base: `ComponentBase` (no `Class` / `As` / `AdditionalAttributes`) · Root: `<li>` · Interactive: no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Href` | `string?` | `null` | Renders `<a>` only when not `Current` and `Href` non-blank. |
| `Target` / `Rel` | `string?` | `null` | |
| `Current` | `bool` | `false` | Renders `<span aria-current="page">`; suppresses trailing separator. |
| `ChildContent` | `RenderFragment?` | `null` | |

### `UiButton`
Base: `UiComponentBase` · Root: `<button>` · Interactive: `OnClick` needs an interactive render mode; no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `ChildContent` | `RenderFragment?` | `null` | |
| `StartContent` / `EndContent` | `RenderFragment?` | `null` | |
| `Type` | `ButtonType` | `Button` | Use `Submit` inside `EditForm`. |
| `Color` | `ThemeColor` | `Primary` | `Inherit` is kept as `inherit`. |
| `Size` | `Size` | `Medium` | |
| `Variant` | `ButtonVariant` | `Solid` | Appearance only. |
| `IconOnly` | `bool` | `false` | Square geometry; supply `aria-label` or `aria-labelledby`. |
| `Disabled` | `bool` | `false` | Suppresses `OnClick`. |
| `IsLoading` | `bool` | `false` | Caller-controlled busy state. Keeps content and accessible name, disables native buttons, suppresses `OnClick`. |
| `OnClick` | `EventCallback<MouseEventArgs>` | | |

Link form: `As="a"` with `href` (flows through `AdditionalAttributes`). For disabled or loading anchors caller supplies `href`, `aria-disabled` and `tabindex`; component does not rewrite them.

```razor
<UiButton Color="ThemeColor.Danger" Size="Size.Large" OnClick="Save">Save</UiButton>
<UiButton As="a" href="/docs" Variant="ButtonVariant.Link">Docs</UiButton>
```

### `UiCard`
Base: `UiComponentBase` · Root: `<section>` · Interactive: no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Title` | `string?` | `null` | Used only when `HeaderContent` is null. |
| `HeaderContent` | `RenderFragment?` | `null` | Takes precedence over `Title`. |
| `FooterContent` / `ChildContent` | `RenderFragment?` | `null` | |

### `UiCheckbox`
Base: `UiInputBase<bool>` · Root: `<label>` (`Class` and `AdditionalAttributes` land here) · Interactive: JS only for `ReadOnly`; works in static SSR forms

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `ChildContent` | `RenderFragment?` | `null` | Label text. |

Bind with `@bind-Value`. `TryParseValueFromString` throws `NotSupportedException`; never bind `CurrentValueAsString`.

### `UiComponent`
Base: `UiComponentBase` · Root: element named by `As` (default `div`) · Interactive: no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `ChildContent` | `RenderFragment?` | `null` | |
| `DataUi` | `string?` | `null` | Emitted as `data-ui` on root when not null. |

Polymorphic element primitive that other components render through. Rarely used directly.

### `UiDivider`
Base: `UiComponentBase` · Root: `<hr>`, or `<div role="separator" aria-orientation="vertical">` when `Vertical` · Interactive: no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Vertical` | `bool` | `false` | `As` is ignored. |

### `UiDrawer`
Base: `UiComponentBase` · Root: `<div data-ui="drawer">` around a hidden checkbox (pure CSS toggle; works in static SSR) · Interactive: JS handles Escape only

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Disabled` | `bool` | `false` | Disables the toggle checkbox. |
| `ShowBackdrop` | `bool` | `true` | |
| `CloseOnEscape` | `bool` | `true` | Emitted as `data-close-on-escape`; read by `uiDrawer.js`. |
| `Side` | `Align` | `Start` | |
| `Title` | `string?` | `null` | |
| `TriggerContent` | `RenderFragment?` | `null` | Rendered as `<label for>` for the toggle. |
| `ChildContent` | `RenderFragment?` | `null` | |

Keys: `Escape` closes open drawer and focuses its toggle, when `CloseOnEscape` is true. A `<dialog>` or open popup takes `Escape` first.

Uncontrolled: no `Open` / `OpenChanged`. `Class` and `AdditionalAttributes` land on the overlay element; `As` is ignored.

### `UiFileInput`
Base: `UiInputBase<IReadOnlyList<IBrowserFile>>` · Root: `<div data-ui="file-input">` (`Class` lands here; `AdditionalAttributes` go on the `<InputFile>`) · Interactive: `FilesChanged`, `MaxFiles`; form post binding works in static SSR

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Label` | `string?` | `null` | |
| `Multiple` | `bool` | `false` | |
| `MaxFiles` | `int` | `10` | Applied only when `Multiple`, as `Math.Max(1, MaxFiles)`. Selection over limit is rejected, not truncated: shows `role="alert"` message ("Select up to N files." or "Select 1 file."), leaves value unchanged, `FilesChanged` does not fire. |
| `FilesChanged` | `EventCallback<IReadOnlyList<IBrowserFile>>` | | Fires after `CurrentValue` is set. |

Static SSR: `<InputFile>` gets `name` from bound field; posted files bind to value. Form needs `enctype="multipart/form-data"` (`EditForm` does not set it). `Enhance` works. SSR no `MaxFiles` check.

`TryParseValueFromString` throws `NotSupportedException`; never bind `CurrentValueAsString` (same as `UiCheckbox`).

### `UiMenu`
Base: `UiComponentBase` · Root: the `UiPopup` root (`data-ui="popup"`, `data-menu="true"`); `As` ignored · Interactive: JS (`uiPopup.js`)

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `TriggerContent` / `ChildContent` | `RenderFragment?` | `null` | |
| `TriggerAs` | `string` | `"button"` | |
| `TriggerClass` / `ContentClass` / `BackdropClass` | `string?` | `null` | |
| `TriggerAttributes` / `ContentAttributes` / `BackdropAttributes` | `IReadOnlyDictionary<string, object>?` | `null` | |
| `Disabled` | `bool` | `false` | |
| `CloseOnOutsideClick` | `bool` | `true` | |
| `CloseOnEscape` | `bool` | `true` | |
| `ShowBackdrop` | `bool` | `false` | |

Slot classes, attributes and `TriggerAs` forward to `UiPopup`. `Class` and `AdditionalAttributes` land on the popup root.

Keys: `Escape` closes (when `CloseOnEscape`). No arrow-key navigation; no `menu` / `menuitem` roles.

### `UiMenuItem`
Base: `UiComponentBase` · Root: `<a>` when `Href` is set, otherwise `<button>`; `As` ignored · Interactive: `OnClick` needs an interactive render mode; no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Href` / `Target` / `Rel` | `string?` | `null` | `Disabled` nulls `href`. |
| `Disabled` | `bool` | `false` | Suppresses `OnClick`. |
| `StartContent` / `EndContent` / `ChildContent` | `RenderFragment?` | `null` | |
| `OnClick` | `EventCallback<MouseEventArgs>` | | |

### `UiNumbox<TValue>`
Base: `UiInputFieldBase<TValue>` (`where TValue : INumber<TValue>`) · Root: `<div data-ui="input-field">` · Interactive: JS (`uiInputField.js`)

No own parameters.

- Renders `type="number"`, default `inputmode` (`decimal` for float, double, decimal; else `numeric`) and default `step` (`any` for those types; else `1`). Caller `inputmode` and `step` win.
- Parses with `NumberStyles.Float` (no thousands grouping): `InvariantCulture` first, then `CurrentCulture`. Formats with `InvariantCulture`.
- Members: `public static readonly bool IsFloatingPoint`.

### `UiPopup`
Base: `UiComponentBase` · Root: `<div data-ui="popup">`; `As` ignored · Interactive: JS (`uiPopup.js` reads the `data-*` attributes)

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `TriggerContent` / `ChildContent` | `RenderFragment?` | `null` | |
| `TriggerAs` | `string` | `"button"` | |
| `TriggerMode` | `string` | `"toggle"` | `toggle`, `open` or `none` click behavior. |
| `TriggerAttributes` | `IReadOnlyDictionary<string, object>?` | `null` | |
| `TriggerClass` / `ContentClass` / `BackdropClass` | `string?` | `null` | |
| `ContentAttributes` / `BackdropAttributes` | `IReadOnlyDictionary<string, object>?` | `null` | |
| `Disabled` | `bool` | `false` | `data-disabled` |
| `CloseOnOutsideClick` | `bool` | `true` | `data-close-outside` |
| `CloseOnEscape` | `bool` | `true` | `data-close-escape` |
| `ShowBackdrop` | `bool` | `false` | `data-show-backdrop` |

Keys: `Escape` closes every open popup that has `CloseOnEscape`. Default trigger is a `<button>`, so Enter and Space use native click. Slots: `data-slot="popup-root" | "popup-trigger" | "popup-backdrop" | "popup-content"`.

### `UiRadioGroup<TValue>`
Base: `UiInputBase<TValue>` · Root: `<div role="radiogroup">` (`Class` and `AdditionalAttributes` land here) · Interactive: JS (`uiRadio.js`; `uiReadOnlyChoice.js` for `ReadOnly`); works in static SSR forms

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `ChildContent` | `RenderFragment?` | `null` | Holds `UiRadio<TValue>` children. |
| `Name` | `string?` | `null` | Form field name. Precedence: `name` attribute, then Blazor-generated field name (non-browser renders), then `Name`, then auto `radio-{guid}`. Effectively applies only under WebAssembly. |

Cascades itself (`IsFixed="true"`) to children. Needs explicit `TValue`; string literals in `Value` need `@("...")`.

```razor
<UiRadioGroup TValue="string" @bind-Value="Model.Plan">
    <UiRadio Value="@("free")">Free</UiRadio>
    <UiRadio Value="@("pro")">Pro</UiRadio>
</UiRadioGroup>
```

### `UiRadio<TValue>`
Base: `ComponentBase` (no `Class` / `As` / `AdditionalAttributes`) · Root: `<label data-ui="radio">` · Interactive: as `UiRadioGroup<TValue>`

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Value` | `TValue` | | `[EditorRequired]` |
| `ValueKey` | `string?` | `null` | Required when `Value` is not string-convertible; otherwise throws `InvalidOperationException`. |
| `Disabled` | `bool` | `false` | OR'd with the group's `Disabled`. |
| `ChildContent` | `RenderFragment?` | `null` | |

Throws `InvalidOperationException` in `OnInitialized` when not nested in a `UiRadioGroup<TValue>`.

### `UiReconnectModal`
Base: `UiComponentBase` · Root: `<dialog open id="components-reconnect-modal" data-ui="reconnect-modal">`; `open`, `id`, `data-ui`, `data-permanent` and `aria-label="Connection lost"` fixed after the attribute splat; `As` ignored · Interactive: none, pure CSS

No own parameters. Only `Class` and `AdditionalAttributes` from the base type; both land on the root. Text is fixed English.

Non-modal dialog, always `open`, hidden by CSS. Blazor sets state classes (`components-reconnect-show`, `-retrying`, `-failed`, `-rejected`, `-paused`, `-resume-failed`, `-hide`) on the root and fills the counter spans by id; CSS shows the fixed centered card and the matching message (`data-part="message"`). Backdrop is a box-shadow on the root; no `::backdrop`. A transparent `::before` layer blocks clicks on the page behind; `:root:has(...)` sets `overflow: hidden` to lock page scroll while a state class is set. `data-permanent` keeps state classes through enhanced navigation. No buttons: terminal states tell the user to reload.

### `UiSelect<TValue>`
Base: `UiInputFieldBase<TValue>` (`[CascadingTypeParameter]`) · Root: `<div data-ui="select">` around a `UiPopup` · Interactive: JS (`uiSelect.js` filters and handles keys)

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `ChildContent` | `RenderFragment?` | `null` | `UiSelectItem<TValue>` options. |
| `ClearText` | `string` | `"Clear value"` | |
| `NoSuggestionsText` | `string` | `"No suggestions"` | |

Also takes `Label`, `Placeholder`, `Description`, `Size`, `DebounceDelay`, `Disabled`, `ReadOnly`, `Required`, `Class`, `@bind-Value` from bases. `Class` goes to popup root. `id`, `aria-label` and `aria-describedby` in `AdditionalAttributes` apply to input; rest to popup root.

Needs explicit `TValue`; string literals in item `Value` need `@("...")`. Use a nullable `TValue` for optional value: a non-nullable value type (`int`, enum, `Guid`) always counts as selected.

Keys (on the input): `ArrowDown` / `ArrowUp` open the list and move the active item; `Enter` opens the list, or picks the active (else first visible) enabled item; `Escape` closes; `Tab` closes without refocusing.

```razor
<UiSelect TValue="string" Label="Country:" Placeholder="Select country" @bind-Value="Model.Country">
    <UiSelectItem Value="@("Kazakhstan")" Text="Kazakhstan" />
    <UiSelectItem Value="@("Korea")" Text="Korea" />
</UiSelect>
```

### `UiSelectItem<TValue>`
Base: `ComponentBase`, `IDisposable` (sealed; no `Class` / `As` / `AdditionalAttributes`) · Root: `<button role="option">` · Interactive: as `UiSelect<TValue>`

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Value` | `TValue` | | `[EditorRequired]` |
| `Text` | `string?` | `null` | Falls back to `Value?.ToString()`. |
| `Disabled` | `bool` | `false` | OR'd with the parent's `Disabled` and `ReadOnly`. |
| `Template` | `RenderFragment<TValue>?` | `null` | Highest precedence for item content. |
| `ChildContent` | `RenderFragment?` | `null` | Used when `Template` is null. |

Content precedence: `Template(Value)`, `ChildContent`, `Text` or `Value.ToString()`. Throws `InvalidOperationException` outside a `UiSelect<TValue>`.

### `UiSkeleton`
Base: `UiComponentBase` · Root: `<div>` · Interactive: no JS

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `IsLoading` | `bool` | `false` | `[EditorRequired]`. Drives `data-loading` and `aria-busy`. |
| `ChildContent` | `RenderFragment?` | `null` | Real content. While loading without `SkeletonContent`, auto-mimicked (`data-skeleton-mimic="true"`). |
| `SkeletonContent` | `RenderFragment?` | `null` | Custom placeholder shown instead of `ChildContent` while loading. |

```razor
<UiSkeleton IsLoading="@_isLoading">
    <SkeletonContent><UiSkeletonLine Class="h-4 w-28" /></SkeletonContent>
    <ChildContent>Loaded</ChildContent>
</UiSkeleton>
```

### `UiSkeletonBlock`
Base: `UiComponentBase` · Root: `<div aria-hidden="true">` · Interactive: no JS

No own parameters.

### `UiSkeletonLine`
Base: `UiComponentBase` · Root: `<div aria-hidden="true">` · Interactive: no JS

No own parameters.

### `UiSwitch`
Base: `UiInputBase<bool>` · Root: `<label>` (`Class` and `AdditionalAttributes` land here) · Interactive: JS only for `ReadOnly`; works in static SSR forms

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `ChildContent` | `RenderFragment?` | `null` | Label text. |

Bind with `@bind-Value`, never `CurrentValueAsString` (same as `UiCheckbox`).

### `UiTextbox`
Base: `UiInputFieldBase<string>` · Root: `<div data-ui="input-field">` · Interactive: JS (`uiInputField.js`); works in static SSR forms

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Type` | `InputType` | `Text` | Applied on every parameter update. |

```razor
<EditForm Model="@Model" FormName="profile" OnValidSubmit="Save">
    <UiTextbox Label="Name:" @bind-Value="Model.Name" />
    <UiButton Type="ButtonType.Submit">Submit</UiButton>
</EditForm>
```

### `UiToast`
Base: `UiComponentBase` · Root: `UiAlert` with `As="article"` · Interactive: created by `UiToastHost`; do not place yourself

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Id` | `int` | `0` | `[EditorRequired]` |
| `Options` | `ToastOptions` | `ToastOptions.Default` | `[EditorRequired]` |
| `Sticky` | `bool` | `false` | |
| `OnDismiss` | `EventCallback` | | |

Root class from `Options.Class`; `Class` and `As` parameters ignored. `AdditionalAttributes` forwarded.

### `UiToastHost`
Base: `UiComponentBase`, `IAsyncDisposable` · Root: `<div data-ui="toast-host">` · Interactive: JS (`uiToast.js`, loaded after first render); needs an interactive render mode

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Placement` | `ToastPlacement` | `TopRight` | |
| `MaxVisible` | `int` | `4` | Clamped to `>= 1`; the oldest toast is evicted on overflow. |
| `DangerStickyByDefault` | `bool` | `true` | `Danger` toasts with no explicit duration become sticky. |
| `NewestOnTop` | `bool` | `true` | Insert at index 0 instead of appending. |

Members: `Show(ToastOptions)` (throws `ArgumentNullException` on null), `Clear()`, `DisposeAsync()`. `Class` and `AdditionalAttributes` land on root; `As` ignored.

Duration: explicit `DurationMs` clamps to `>= 0`, where `0` is sticky. Otherwise `Danger` plus `DangerStickyByDefault` is sticky. Otherwise 4000 ms. `ThemeColor.Inherit` becomes `Primary`.

### `UiTooltip`
Base: `UiComponentBase` · Root: `<span tabindex="0">` · Interactive: CSS shows the bubble on hover and keyboard focus; JS (`uiTooltip.js`) keeps it inside the viewport

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `Text` | `string?` | `null` | Bubble text. No bubble when blank. |
| `Align` | `Align` | `Center` | Preferred placement; adjusted near viewport edges (8 px gutter). |
| `Bottom` | `bool` | `false` | Bubble below instead of above. |
| `ChildContent` | `RenderFragment?` | `null` | The hover target. |

Bubble wraps text within 14rem, limited by viewport. Keys: none; bubble cannot be dismissed with `Escape`.

### `DialogHost`
Base: `UiComponentBase` (sealed) · Root: none; ignores `As`, `Class` and `AdditionalAttributes` · Interactive: needs an interactive render mode

No own parameters. Place once in layout. Exposes same two `ShowAsync` methods as `IDialogService`.

---

## 4. Dialogs

### `IDialogService`

```csharp
public interface IDialogService
{
    Task<DialogResult<TResult>> ShowAsync<TDialog, TResult>(DialogOptions options,
        IReadOnlyDictionary<string, object>? parameters, CancellationToken ct = default)
        where TDialog : BaseDialog<TResult>;

    Task ShowAsync<TDialog>(DialogOptions options,    // no result
        IReadOnlyDictionary<string, object>? parameters, CancellationToken ct = default)
        where TDialog : BaseDialog;

    void RegisterHost(DialogHost host);
}
```

`options` and `parameters` are required positional arguments; no overload omits them. Pass `null` for `parameters` when dialog takes none. Call `ShowAsync` on renderer's dispatcher; from background thread wrap in `InvokeAsync`.

| Type | Members |
|---|---|
| `DialogOptions` | `CloseOnEscape` = `true`, `DismissOnOverlayClick` = `true`, `Classes` = `""` (extra classes on the `<dialog>`), `static Default`. Never mutate `DialogOptions.Default`: `Classes` is settable on the shared instance. |
| `DialogResult<TResult>` | `readonly record struct (TResult? Value, bool IsCancelled)`; value equality. `IsCancelled` has `[MemberNotNullWhen(false, nameof(Value))]`. Completed: `new DialogResult<TResult>(value, false)`. Cancelled: `new DialogResult<TResult>(default, true)`. |
| `BaseDialog` | `protected IJSRuntime JsRuntime`, `[CascadingParameter] protected IDialogInstance DialogInstance`, `protected void Close()` |
| `BaseDialog<TResult>` | adds `protected IDialogInstance<TResult> DialogInstance`, `protected void SetResult(TResult)` |

Rendered as native `<dialog>` opened with `showModal()`; body scroll locked while open. Escape, overlay click and native close all yield cancelled `DialogResult<T>` (`IsCancelled` = `true`). Dialog parameters are ordinary `[Parameter]` properties supplied through `parameters` dictionary.

Define dialog, show it, read result:

```razor
@* ConfirmDialog.razor *@
@inherits BaseDialog<bool>
<UiButton OnClick="@(() => SetResult(true))">Delete</UiButton>
<UiButton OnClick="Close">Cancel</UiButton>
```

```csharp
var result = await DialogService.ShowAsync<ConfirmDialog, bool>(
    new DialogOptions { Classes = "md:max-w-md" },
    new Dictionary<string, object> { ["ItemName"] = "report.pdf" });

if (!result.IsCancelled && result.Value) { /* confirmed */ }
```

---

## 5. Toasts

### `IToastService`

```csharp
public interface IToastService
{
    void Show(ToastOptions options);
    void Clear();
    void RegisterHost(UiToastHost host);
    void UnregisterHost(UiToastHost host);
}
```

`Show` and `Clear` throw `InvalidOperationException` until `UiToastHost` has rendered interactively once. Do not call during prerender or from `OnInitialized` of first render.

`ToastOptions` (all `init`): `Color` = `Primary`, `Title` = `null`, `Content` = `null` (`RenderFragment`), `DurationMs` = `null`, `Class` = `null`; `static Default`. No plain-string message API; minimum body is `RenderFragment` lambda:

```csharp
ToastService.Show(new ToastOptions
{
    Color = ThemeColor.Success,
    Title = "Saved",
    Content = builder => builder.AddContent(0, "Changes were saved."),
    DurationMs = 0,   // 0 = never auto-dismiss
});
```

---

## 6. Theme tokens

Roles are utility classes named for what color means; write these. Primitives (`--graphite-*` custom properties) are the raw palette that roles resolve to; override these. Primitives are not utility classes. Light values live at `:root` in `Styles/_theme.css`; `Styles/_dark.css` overrides them under `:root.dark, :root[data-theme="dark"]`. `@theme static inline` inlines primitive references into every utility, so redefining primitive after library import retints library at runtime with no library rebuild.

| Group | Tailwind class stems |
|---|---|
| Page | `background`, `foreground` |
| Surfaces | `surface1`, `surface2`, `surface3` (+ `-foreground` each), `divider`, `scrim` |
| Surface states | `surface-hover`, `surface-active`, `disabled-surface`, `selected`, `selected-foreground`, `skeleton` |
| Content | `foreground` (body), `muted-foreground` (secondary), `subtle-foreground` (tertiary), `disabled-foreground` |
| Validation | `error-foreground` (text), `invalid` (border), `focus-invalid` (ring) |
| Borders | `border`, `border-strong`, `control`, `control-hover`, `disabled`, `focus`, `invalid`, all as `border-*` |
| Focus | `focus` (neutral ring), `focus-invalid` |
| Controls | `control-track`, `control-track-hover`, `control-thumb`, `control-thumb-disabled`, `control-checked`, `control-checked-hover`, `control-checked-foreground` |
| Accent (`ThemeColor.Primary`) | `accent`, `accent-hover`, `accent-active`, `accent-foreground`, `accent-subtle`, `accent-subtle-foreground`, `accent-border` |
| Secondary (`ThemeColor.Secondary`) | `secondary`, `secondary-hover`, `secondary-active`, `secondary-foreground`, `secondary-border`, `secondary-border-hover`, `secondary-subtle`, `secondary-subtle-foreground`, `secondary-border-subtle`, `secondary-indicator` |
| Success / Warning / Danger / Info | `<name>`, `<name>-hover`, `<name>-active`, `<name>-foreground`, `<name>-subtle`, `<name>-subtle-foreground`, `<name>-border` |
| Shimmer | `shimmer-from`, `shimmer-via` |
| Text scale | `text-h1`...`text-h6`, `text-body-lg`, `text-body`, `text-body-sm`, `text-caption`, `text-heading` |
| Radius | `rounded-sm/md/lg/xl`: controls `md`, containers `lg`, dialog `md` |
| Shadows | `shadow-xs/sm/md/lg/xl/2xl` |

Usage: `class="text-body-sm text-muted-foreground bg-surface1"`. Hover and active are roles, not shades: use `hover:bg-accent-hover`, never a numbered step. Border roles read `border-border`, `border-control`, `border-focus`, `border-invalid` and so on; doubled word in `border-border` is Tailwind prefix plus role name. Adding role: Tailwind builds `bg-X`, `text-X`, `border-X` and `ring-X` from one `--color-X`, so border role is `--color-control`, not `--color-border-control` (compiles to `border-border-control` and leaves `border-control` undefined).

Primitives: `--graphite-background`, `--graphite-foreground`, `--graphite-surface1/2/3` (+ `-foreground`), `--graphite-neutral-5/10/15/20/30/50/60/70`, `--graphite-overlay-5/10/15/20/30/50/90`, `--graphite-accent-50` ... `--graphite-accent-950`, `--graphite-accent` (+ `-hover`, `-active`, `-foreground`, `-subtle`, `-subtle-foreground`, `-border`), `--graphite-divider`, `--graphite-control-border`, `--graphite-scrim`, `--graphite-success/warning/danger/info` (+ `-foreground`, `-subtle`, `-subtle-foreground`, `-border`, `-hover`, `-active`), `--graphite-focus`, `--graphite-shimmer-from/via`, `--graphite-shadow-xs` ... `-2xl`. `neutral-*` is dark-alpha in light and light-alpha in dark; `overlay-*` reverse.

Tailwind v4 ships own `neutral-50` ... `neutral-950` palette and GraphiteUi defines no `--color-neutral-*`: `text-neutral-50` resolves to Tailwind's near-white instead of failing. Use roles.

Retint with primitives (after library import), or rebind a role:

```css
:root { --graphite-accent-900: #1D4ED8; --graphite-accent-800: #1E40AF; --graphite-accent-700: #1E3A8A; }

@theme static inline { --color-disabled-foreground: var(--graphite-neutral-20); }
```

Inherited CSS properties; override after stylesheet import or on containing element:

| Property | Default | Applies to |
|---|---|---|
| `--control-height-sm` | `calc(var(--spacing, 0.25rem) * 8)` | Small buttons and input wrappers |
| `--control-height-md` | `calc(var(--spacing, 0.25rem) * 10)` | Medium buttons and input wrappers; popup, drawer, menu and select triggers |
| `--control-height-lg` | `calc(var(--spacing, 0.25rem) * 12)` | Large buttons and input wrappers |
| `--popup-backdrop-duration` | `220ms` | Popup backdrop transitions |
| `--popup-content-duration` | `240ms` | Popup and menu content transitions |
| `--popup-easing` | `cubic-bezier(0.16, 1, 0.3, 1)` | Popup backdrop and content easing |

Reduced-motion preferences still disable popup transitions.

Rules:

- Light page warm off-white `#F3F2F1`, dimmest layer; `surface1` inputs and `surface3` floating layers sit brighter, `surface2` sunken fill. Dark page `#242424`, surfaces lighter as they rise.
- `ThemeColor.Primary` is graphite, not hue: near-black fill (`#201D1A`) with light text in light, white fill (`#F5F5F5`) with dark text in dark. `ThemeColor.Secondary` uses neutral surface role with visible border.
- `border-control` holds 3:1 contrast (WCAG 1.4.11) for interactive controls. `border-border` is decorative hairline at about 1.2:1; never use as control boundary.
- Component roots carry stable `data-ui` identities and styled children carry `data-part`. Enum state attributes lowercase kebab-case; boolean state attributes `true` or `false`. Component `Class` and part-class parameters pass through unchanged; library selectors use the `components` layer with low specificity.

---

## 7. Known gaps

Parameters that compile but do nothing; behaviors that surprise consumers. Do not write code depending on them.

| Item | Detail |
|---|---|
| `UiSelect<TValue>` non-nullable `TValue` | `int`, enum or `Guid` always counts as selected. Use a nullable `TValue` for an optional value. |
| `IToastService` before the host renders | `Show` and `Clear` throw `InvalidOperationException` until `UiToastHost` has rendered interactively once. Not usable during prerender. |
| `IDialogService.ShowAsync` threading | Call on the renderer's dispatcher. From a background thread wrap it in `InvokeAsync`. |
| `UiAlert` dismiss | Dismiss only raises `VisibleChanged` and `OnDismiss`. Without `@bind-Visible` the alert stays visible. |
| `DialogOptions.Default` | `Classes` is settable on the shared instance. Never mutate `DialogOptions.Default`. |
| `UiDrawer` open state | No `Open` / `OpenChanged`. `@bind-Open` compiles (falls into `AdditionalAttributes`) and does nothing. |
| `As` ignored | `UiDivider`, `UiDrawer`, `UiMenu`, `UiMenuItem`, `UiPopup`, `UiReconnectModal`, `UiToast`, `UiToastHost`, `DialogHost`. |
| `UiReconnectModal` text | Fixed English; no localization parameter. |
| `UiReconnectModal` buttons | No Retry or Resume button; user must reload. |
| `UiReconnectModal` layering | Non-modal dialog, not in the top layer; an already-open `UiDialog` (native modal) renders above it. |
| `Class` ignored | `UiToast` (use `ToastOptions.Class`) and `DialogHost`. |
| `AdditionalAttributes` ignored | `DialogHost`. |
| No `Class` / `As` / `AdditionalAttributes` parameters | `UiBreadcrumbItem`, `UiRadio<TValue>`, `UiSelectItem<TValue>`. An attribute on them fails at runtime, not at compile time. |
| `UiSelectItem.Dispose()` | `UiSelect.UnregisterItem` has an empty body, so `UiSelectItem.Dispose()` does nothing. |
| Keyboard | `UiMenu` has no arrow-key navigation and no `menu` / `menuitem` roles. `UiTooltip` cannot be dismissed with `Escape`. |
| `UiRadioGroup<TValue>.Name` | Ignored outside browser (static SSR, prerender, Interactive Server): Blazor-generated `NameAttributeValue` wins. Applies only under WebAssembly or with `EditContext.ShouldUseFieldIdentifiers = false`. `name` attribute always wins. Posted field name can differ between prerender and WebAssembly. |
