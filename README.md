# Feature Flags in ASP.NET Core (MVC version)

Demo project for my December 3rd session at WPC 2025 on Feature Flags management in ASP.NET Core (MVC version).

A [Minimal APIs version](https://github.com/nicolaiarocci/FeatureFlags) is also available.

## Description

This ASP.NET Core MVC application demonstrates the use of Feature Flags with `Microsoft.FeatureManagement.AspNetCore`, showing different scenarios using the `[FeatureGate]` attribute and built-in feature filters.

## Demonstrated Features

### 1. Simple Feature Flags (On/Off)

The project includes two simple feature flags that can be enabled or disabled via configuration:

- **AlfaFeature**: Simple boolean feature flag (true/false)
- **BetaFeature**: Simple boolean feature flag (true/false)

Both are configured directly in `appsettings.json`:

```json
"FeatureManagement": {
  "AlfaFeature": true,
  "BetaFeature": false
}
```

### 2. Feature Flags with PercentageFilter

The project also demonstrates the use of built-in feature filters:

- **GammaFeature**: Uses the `PercentageFilter` to enable the feature for 50% of users randomly

```json
"GammaFeature": {
  "EnabledFor": [
    {
      "Name": "Percentage",
      "Parameters": {
        "Value": 50
      }
    }
  ]
}
```

## How FeatureGate Works

### [FeatureGate] Attribute

The `[FeatureGate]` attribute is applied to controller actions to control access based on feature flag state:

```csharp
[FeatureGate("AlfaFeature")]
public IActionResult AlfaFeature()
{
    return View();
}
```

**Behavior:**
- If the feature is **enabled**: the user accesses the page normally
- If the feature is **disabled**: a 404 (Not Found) is automatically returned

### <feature> Tag Helper

In views you can use the `<feature>` tag helper to show or hide content based on feature flag state:

```html
<feature name="AlfaFeature">
    <li class="nav-item">
        <a class="nav-link" asp-action="AlfaFeature">Alfa</a>
    </li>
</feature>
```

The content is rendered only if the feature is enabled.

### IFeatureManager

In Razor views you can inject `IFeatureManager` to dynamically check feature status:

```csharp
@inject Microsoft.FeatureManagement.IFeatureManager FeatureManager

@{
    var isAlfaFeatureEnabled = await FeatureManager.IsEnabledAsync("AlfaFeature");
}

@if (isAlfaFeatureEnabled)
{
    <span class="badge bg-success">Enabled</span>
}
```

## Configuration

### 1. Service Registration

In `Program.cs`:

```csharp
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.FeatureFilters;

builder.Services.AddFeatureManagement()
    .AddFeatureFilter<PercentageFilter>();
```

### 2. Tag Helper Registration

In `Views/_ViewImports.cshtml`:

```csharp
@addTagHelper *, Microsoft.FeatureManagement.AspNetCore
```

## Built-in Feature Filters

The project demonstrates the use of `PercentageFilter`, but Microsoft.FeatureManagement includes other filters:

- **PercentageFilter**: Enables the feature for a random percentage of users
- **TimeWindowFilter**: Enables the feature only in specific time windows
- **TargetingFilter**: Enables the feature for specific users or groups
- **ContextualTargetingFilter**: Advanced targeting with custom context

## PercentageFilter Behavior

The `PercentageFilter` evaluates the feature **on every request** independently. This can lead to "inconsistent" behaviors visible in the demo:

- The "Gamma" link may appear in the menu but return 404 when clicked
- The link may not appear in the menu but work from the Features page
- Each `IsEnabledAsync()` evaluation is independent

This behavior is intentional in the demo to show how the filter works and the importance of understanding when to use it.

## Running the Project

### Using .NET CLI

```bash
cd FeatureFlagsMvc
dotnet run
```

### Using Docker

Build the Docker image:

```bash
docker build -t featureflagsmvc .
```

Run the container:

```bash
docker run -p 8080:8080 -p 8081:8081 featureflagsmvc
```

Run with custom environment:

```bash
docker run -p 8080:8080 -p 8081:8081 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  featureflagsmvc
```

The application will be available at `http://localhost:8080`

### Navigation

Navigate to:
- `/` - Home page
- `/Features` - Main demo page with explanations
- `/Features/AlfaFeature` - Feature with boolean flag (enabled)
- `/Features/BetaFeature` - Feature with boolean flag (disabled, returns 404)
- `/Features/GammaFeature` - Feature with PercentageFilter at 50% (random behavior)

## References

- [Microsoft.FeatureManagement Documentation](https://learn.microsoft.com/en-us/azure/azure-app-configuration/use-feature-flags-dotnet-core)
- [Feature Management GitHub Repository](https://github.com/microsoft/FeatureManagement-Dotnet)

## Author
[Nicola Iarocci](https://nicolaiarocci.com)
