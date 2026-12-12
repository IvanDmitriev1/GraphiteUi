# GraphiteUi - Agent Guide

GraphiteUi: Blazor UI component library (.NET 11). Every change must work in static SSR (with client enhancement), Interactive Server and Interactive WebAssembly. Read `docs/API.md` before writing GraphiteUi markup.

Keep logic in component or service that owns data. Prefer simplest design that works in all three render modes.

## Commands

- Prerequisite: .NET 11 SDK.
- Required before merge: `dotnet build GraphiteUi.slnx`.
- Component-only change: `dotnet build GraphiteUi/GraphiteUi.csproj`.
- Optional, when UX or samples change: build `GraphiteUi.Docs`.
- Library CSS sources are checked in. Generated docs CSS is build output.

## Repo map

- `docs/API.md` - consumer API reference (components, parameters, services, theme tokens, known gaps).
- `GraphiteUi/` - Razor Class Library.
- `GraphiteUi/Components/**` - components (`Ui*.razor` + `.razor.cs`); base types in `Components/Bases`.
- `GraphiteUi/Styles/*.css` - theme and per-family component styles; `graphite-ui.css` is the entrypoint.
- `GraphiteUi/wwwroot/js/*.js` - interop modules.
- `GraphiteUi/wwwroot/GraphiteUi.lib.module.js` - JS boot hooks for web start and enhanced navigation.
- `GraphiteUi/GraphiteUi.props` - copies theme assets to consumer output.
- `GraphiteUi/Extensions/ServiceCollectionExtensions.cs` - `AddGraphiteUi` DI entrypoint.
- `GraphiteUi.Docs/**` - docs and examples app.

## Components

- Render usable HTML under static SSR first; JS only enhances after load.
- Use paired files `UiThing.razor` + `UiThing.razor.cs`. Prefix names with `Ui`.
- Derive from `UiComponentBase` (general), `UiInputBase<TValue>` or `UiInputFieldBase<TValue>` (form inputs). Use `UiDebouncedInputBase<TValue>` for debounced input; never write ad-hoc debounce.
- Pass through common parameters where applicable: `As`, `Class`, `AdditionalAttributes`, `ChildContent`, `Disabled`, `ReadOnly`, `Required`.
- Use semantic HTML that matches intent (`button`, `label`, `input`, `nav`, `dialog`).
- Prefer direct-child structure. No wrapper element that exists only for spacing or grouping; style the existing element.
- DOM nesting target: at most 4 levels. 5 levels needs a rationale in the PR. This is a review budget, not a CI blocker.
- Keep root attributes, classes and accessibility metadata predictable. Keep stable `data-slot` names for elements that styles or JS depend on.
- Use `ToAttributeValue()` when a boolean must be a string attribute (`data-*`, `aria-*`).
- Use cheap direct expressions for trivial logic in markup (for example `Type.ToHtmlValue()`).
- Assign `ElementReference` on every render path that has a JS hook.
- Keep components narrow and cohesive. Derive presentation state from parameters; avoid mutating long-lived state.
- `OnParametersSet` is cheap, deterministic and idempotent. Update incrementally and cache derived values when inputs are unchanged.
- Call `StateHasChanged` only when a rerender is required.
- Dispose deterministically: `CancellationTokenSource`, timers, subscriptions, JS references.

## Allocations

- No per-render string interpolation for attributes or classes. Map enums and booleans directly.
- Use finite normalized data-attribute values for variants and let CSS select on them.
- No per-render `new Dictionary<>` or `new List<>` in hot paths.
- Avoid lambda captures in frequently rendered markup and event wiring.

## Styling

- One `Styles/_<family>.css` per component family. Compose Tailwind utilities with `@apply` inside `@layer components`. Use `:where([data-ui="..."])` roots with scoped native nesting.
- Use native selectors for state: `:checked`, `:disabled`, `:focus-visible`, `:has`.
- Put `data-ui` on roots after attribute splats. Identify owned descendants with `data-part`. Scope part selectors to root and its directly owned parts; never leak into nested components.
- Preserve `data-slot` and JS state attributes that markup, JS or consumers depend on.
- Normalize finite enums to lowercase kebab-case data attributes and booleans to `true`/`false`. CSS owns appearance and fallbacks.
- Keep all visual roles in CSS: no style strings in `.razor` files. Use semantic role tokens (`bg-surface-hover`, `text-muted-foreground`, `border-control`, `bg-control-checked`). Bind new roles in `Styles/_theme.css`; theme values go in `_dark.css`.
- Pass `Class` and part-class parameters through unchanged. Keep selectors low specificity so consumer utilities override them without a merge service. Keep internal declarations free of conflicts.
- `Styles/graphite-ui.css` imports library CSS. Consumers import it after own `tailwindcss` import. Never scan library C#, Razor or component files from it.
- If theme asset paths change, update packing and copy rules in `GraphiteUi.csproj` and `GraphiteUi.props`. Consumers rely on `GraphiteUi.props` copying `theme/Styles/*.css` to `bin/GraphiteUi` (or `GraphiteUiThemeDir`).

## JS interop

- Put modules in `GraphiteUi/wwwroot/js`. Load with `JsRuntime.LoadModule("js/<file>.js")`.
- Interop only in `OnAfterRenderAsync(firstRender)`; never in `OnInitialized`.
- Export document-level `refresh*` and element-level `*Blazor` functions. Names are verb-first: `refresh*` (scan and setup), `setup*` (host or component setup), `destroy*` (explicit teardown). Canonical names are camelCase. Keep a compatibility alias when renaming an export.
- Setup is idempotent across rerenders and enhanced navigation: init flags, no duplicate handlers.
- Modules own listener, timer and observer lifecycle. Provide `destroy*` exports when teardown is needed; keep cleanup deterministic.
- Register boot refresh for each new interactive widget in `GraphiteUi.lib.module.js` (`beforeWebStart`, `afterWebStarted`).
- Store element state in a module `WeakMap<Element, State>`. Never attach state to custom DOM properties.
- Use `camelCase` for functions, variables and members; `UPPER_SNAKE_CASE` for module constants. Centralize event names and constants; no magic literals.
- Guard null or invalid elements early and return. Scope selectors to the current root.
- Write boolean data/aria attributes as explicit `'true'`/`'false'` strings.
- No `window.*` writes unless required and documented. No hidden cross-module mutable state. Keep module state minimal.
- Comment only non-obvious behavior. Prefer small helpers over deep nesting.
- Guard disposal and invocation of long-lived JS objects against disconnect (`JSDisconnectedException`).
- Keep public interop behavior stable. Preserve interop contracts in refactors unless callers change in same change.

## Accessibility

- Every pointer interaction has keyboard parity.
- Interactive elements keep a visible focus state.
- Keep `aria-*` accurate: `aria-disabled`, `aria-invalid`, `aria-expanded`, labels.
- Preserve disabled and read-only behavior in both semantics and visuals.
- Never remove a label association when reducing nesting.

## Services and DI

- Register services in `AddGraphiteUi` (`GraphiteUI.Extensions`) only. It registers `IDialogService` and `IToastService`.
- Register every new cross-cutting service there. Depend on abstractions and inject through DI.

## Docs

- `docs/API.md` is consumer contract. Update it in same change as any public API change.
- When a `[Parameter]` changes, update its `API.md` row by hand.
- Keep docs imports and casing aligned with library namespaces and components.
- Writing conventions for every doc file:
  - Lead each file with what reader must know first.
  - Component headings are exactly `` ### `UiName` ``; generic components keep the type parameter (`` ### `UiNumbox<TValue>` ``).
  - Tables for parameters, enums and tokens. Prose only for rules and gotchas.
  - AI-facing files (`docs/API.md`, `AGENTS.md`) use caveman compression: no articles, filler or hedging; fragments allowed; every negation kept; code, paths, commands and names exact.
  - No "see above" cross-references. Repeat a short fact; never repeat a block.
  - No history, rationale essays or change-log notes. Current behavior only.
  - Code fences are minimal and compile against the current API.

## Checklist

- [ ] `dotnet build GraphiteUi.slnx` passes.
- [ ] Structure is direct-child-first with no convenience wrappers; nesting is 4 or less (5 with PR rationale).
- [ ] No avoidable render-path allocations.
- [ ] Appearance lives in the family CSS with low-specificity root and part selectors.
- [ ] JS changed: SSR, Interactive Server and Interactive WebAssembly verified; setup idempotent with no duplicate handlers; rules in `## JS interop` met.
- [ ] SSR baseline stays usable.
- [ ] Accessibility semantics and keyboard behavior stay correct.
- [ ] `docs/API.md` updated when public API changed.

## Audit commands

```powershell
# Per-render class interpolation in Razor
rg -n 'class="@\\$\\(' GraphiteUi/Components

# Deep wrapper patterns worth review
rg -n '<span[^>]*>\\s*<span|<div[^>]*>\\s*<div' GraphiteUi/Components

# Potential repeated allocations in components
rg -n 'new Dictionary<|new List<' GraphiteUi/Components

# Manual rerender calls (verify necessity)
rg -n 'StateHasChanged\\(' GraphiteUi/Components

# Lifecycle and interop touchpoints for review
rg -n 'OnAfterRenderAsync|OnInitialized|JSDisconnectedException' GraphiteUi/Components
```
