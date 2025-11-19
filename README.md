# Feature Flags Demo - WPC 2025

Progetto demo per la sessione su Feature Flags al WPC 2025.

## Descrizione

Questa applicazione ASP.NET Core MVC dimostra l'utilizzo delle Feature Flags con `Microsoft.FeatureManagement.AspNetCore`, mostrando diversi scenari di utilizzo dell'attributo `[FeatureGate]` e dei feature filter built-in.

## Funzionalità Dimostrate

### 1. Feature Flags Semplici (On/Off)

Il progetto include due feature flags semplici che possono essere abilitate o disabilitate tramite configurazione:

- **AlfaFeature**: Feature flag booleana semplice (true/false)
- **BetaFeature**: Feature flag booleana semplice (true/false)

Entrambe sono configurate direttamente in `appsettings.json`:

```json
"FeatureManagement": {
  "AlfaFeature": true,
  "BetaFeature": false
}
```

### 2. Feature Flags con PercentageFilter

Il progetto dimostra anche l'uso di feature filter built-in:

- **GammaFeature**: Utilizza il `PercentageFilter` per abilitare la feature al 50% degli utenti in modo casuale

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

## Come Funziona FeatureGate

### Attributo [FeatureGate]

L'attributo `[FeatureGate]` viene applicato alle action dei controller per controllare l'accesso in base allo stato delle feature flags:

```csharp
[FeatureGate("AlfaFeature")]
public IActionResult AlfaFeature()
{
    return View();
}
```

**Comportamento:**
- Se la feature è **abilitata**: l'utente accede normalmente alla pagina
- Se la feature è **disabilitata**: viene restituito automaticamente un 404 (Not Found)

### Tag Helper <feature>

Nelle view è possibile utilizzare il tag helper `<feature>` per mostrare o nascondere contenuto in base allo stato delle feature flags:

```html
<feature name="AlfaFeature">
    <li class="nav-item">
        <a class="nav-link" asp-action="AlfaFeature">Alfa</a>
    </li>
</feature>
```

Il contenuto viene renderizzato solo se la feature è abilitata.

### IFeatureManager

Nelle view Razor è possibile iniettare `IFeatureManager` per verificare dinamicamente lo stato delle feature:

```csharp
@inject Microsoft.FeatureManagement.IFeatureManager FeatureManager

@{
    var isAlfaFeatureEnabled = await FeatureManager.IsEnabledAsync("AlfaFeature");
}

@if (isAlfaFeatureEnabled)
{
    <span class="badge bg-success">Abilitata</span>
}
```

## Configurazione

### 1. Registrazione dei Servizi

In `Program.cs`:

```csharp
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.FeatureFilters;

builder.Services.AddFeatureManagement()
    .AddFeatureFilter<PercentageFilter>();
```

### 2. Registrazione Tag Helpers

In `Views/_ViewImports.cshtml`:

```csharp
@addTagHelper *, Microsoft.FeatureManagement.AspNetCore
```

## Feature Filter Built-in

Il progetto dimostra l'uso del `PercentageFilter`, ma Microsoft.FeatureManagement include altri filter:

- **PercentageFilter**: Abilita la feature per una percentuale casuale di utenti
- **TimeWindowFilter**: Abilita la feature solo in specifiche finestre temporali
- **TargetingFilter**: Abilita la feature per specifici utenti o gruppi
- **ContextualTargetingFilter**: Targeting avanzato con contesto personalizzato

## Comportamento del PercentageFilter

Il `PercentageFilter` valuta la feature **ad ogni richiesta** in modo indipendente. Questo può portare a comportamenti "inconsistenti" visibili nella demo:

- Il link "Gamma" può apparire nel menu ma dare 404 quando cliccato
- Il link può non apparire nel menu ma funzionare dalla pagina Features
- Ogni valutazione di `IsEnabledAsync()` è indipendente

Questo comportamento è intenzionale nella demo per mostrare come funziona il filter e l'importanza di capire quando usarlo.

## Esecuzione del Progetto

```bash
cd FeatureFlagsMvc
dotnet run
```

Naviga su:
- `/` - Home page
- `/Features` - Pagina principale della demo con spiegazioni
- `/Features/AlfaFeature` - Feature con flag booleana (abilitata)
- `/Features/BetaFeature` - Feature con flag booleana (disabilitata, restituisce 404)
- `/Features/GammaFeature` - Feature con PercentageFilter al 50% (comportamento casuale)

## Riferimenti

- [Microsoft.FeatureManagement Documentation](https://learn.microsoft.com/en-us/azure/azure-app-configuration/use-feature-flags-dotnet-core)
- [Feature Management GitHub Repository](https://github.com/microsoft/FeatureManagement-Dotnet)

## Autore
[Nicola Iarocci](https://nicolaiarocci.com)
