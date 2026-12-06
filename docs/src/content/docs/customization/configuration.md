---
title: Configuration
description: Configure the logging and hooks of a build, and share the setup between builds.
---

To configure a build, implement `IConfigureBuild` on the build class. baun calls `Configure` at the start of a run, before it reads the arguments:

```csharp
[Entry(nameof(Test))]
partial class Build : IConfigureBuild
{
    public void Configure(BaunConfiguration config) => config
        .Logging(logging => logging
            .MinimumLevel(LogLevel.Information)
            .StepHeader(StepHeaders.Line))
        .OnStepFailed((step, exception) => Log.Warning("{Step} failed", step));

    // ...
}
```

`Logging` sets how messages ([Logging Output](../../customization/logging-output/)) and the step headings, summary and result line ([Console Output](../../customization/console-output/)) are written, and the `On...` methods add [hooks](../../guides/hooks/#hooks-in-the-configuration). If `Configure` throws, the build fails without running any step.

## Sharing a Configuration

Write setup that several builds share as an extension method of `BaunConfiguration`, such as in a package your builds reference:

```csharp
public static class AcmeBaunConfiguration
{
    public static BaunConfiguration UseAcmeDefaults(this BaunConfiguration config) => config
        .Logging(logging => logging.Serilog(serilog => serilog.WriteTo.File("build.log")))
        .OnBuildFailed(() => NotifyTeamAsync("The build failed"));
}
```

```csharp
public void Configure(BaunConfiguration config) => config.UseAcmeDefaults();
```

A [module](../../guides/modules/) can implement `IConfigureBuild` too, to ship its setup with its steps. baun configures the modules before the build class, so the build's settings win.
