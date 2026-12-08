---
title: Diagnostics
description: The errors and warnings baun's source generator reports when a build compiles.
---

baun's source generator checks the build class when it compiles and reports mistakes as compiler errors and warnings, so they show up in your IDE before the build runs. Each one has an ID that starts with `BAUN`.

| ID | Severity | Title |
| --- | --- | --- |
| [`BAUN001`](#baun001) | <span class="baun-severity-error">Error</span> | Build class must be partial |
| [`BAUN002`](#baun002) | <span class="baun-severity-error">Error</span> | Build class is not supported |
| [`BAUN004`](#baun004) | <span class="baun-severity-error">Error</span> | Entry is not a step |
| [`BAUN005`](#baun005) | <span class="baun-severity-error">Error</span> | More than one build class without an entry point |
| [`BAUN006`](#baun006) | <span class="baun-severity-error">Error</span> | Step names differ only in case |
| [`BAUN007`](#baun007) | <span class="baun-severity-warning">Warning</span> | Step name is a baun tool command |
| [`BAUN008`](#baun008) | <span class="baun-severity-error">Error</span> | Parameter must be writable |
| [`BAUN009`](#baun009) | <span class="baun-severity-error">Error</span> | Parameter type is not supported |
| [`BAUN010`](#baun010) | <span class="baun-severity-warning">Warning</span> | Parameter is not in a build class |
| [`BAUN011`](#baun011) | <span class="baun-severity-error">Error</span> | Parameter name conflicts |
| [`BAUN012`](#baun012) | <span class="baun-severity-warning">Warning</span> | Parameter hides a built-in option |
| [`BAUN013`](#baun013) | <span class="baun-severity-error">Error</span> | Step must be a property |
| [`BAUN014`](#baun014) | <span class="baun-severity-error">Error</span> | Step must not be static |
| [`BAUN015`](#baun015) | <span class="baun-severity-error">Error</span> | Module class is not supported |
| [`BAUN016`](#baun016) | <span class="baun-severity-error">Error</span> | Used type is not a module |
| [`BAUN017`](#baun017) | <span class="baun-severity-error">Error</span> | Modules have the same prefix |
| [`BAUN018`](#baun018) | <span class="baun-severity-error">Error</span> | Link target not found |
| [`BAUN019`](#baun019) | <span class="baun-severity-error">Error</span> | Entry on a module is not allowed |
| [`BAUN020`](#baun020) | <span class="baun-severity-error">Error</span> | Prefix is not valid |
| [`BAUN021`](#baun021) | <span class="baun-severity-warning">Warning</span> | Modules give a module different prefixes |
| [`BAUN022`](#baun022) | <span class="baun-severity-error">Error</span> | Module property name conflicts |
| [`BAUN023`](#baun023) | <span class="baun-severity-warning">Warning</span> | Parameter is never used |

To turn off a warning you accept on purpose, add its ID to `<NoWarn>` in the project file of the build:

```xml
<PropertyGroup>
  <NoWarn>$(NoWarn);BAUN012</NoWarn>
</PropertyGroup>
```

## BAUN001

The build class isn't `partial`. The source generator adds code to the build class, so it must be declared `partial class Build`.

## BAUN002

The build class is generic or nested in another type. Declare it as a non-generic class at the top level of a file.

## BAUN004

The entry attribute names something that isn't a step of the build class or of a module it uses. Use nameof with the step property, such as `[Entry(nameof(Test))]` or `[Entry(nameof(DotNetSteps.Test))]`, so the compiler checks the name.

## BAUN005

The build has more than one class with steps and no entry point of its own, so baun can't choose which one to run. Write the entry point yourself and run one of them with `await BaunBuild.RunAsync<Build>();` (see [Custom Entry Point](../../guides/concept/#custom-entry-point)).

## BAUN006

Two steps have names that differ only in case, such as Test and test. Step names are case-insensitive on the command line, so rename one of them.

## BAUN007

A step has the same name as a command of the baun CLI, such as Init, so `baun Init` runs the command instead of the step. Run the step with `baun --step Init` (see [Steps Named Like Commands](../../reference/cli/#steps-named-like-commands)), or rename it.

## BAUN008

A parameter can't be set: it's a const or static field, a static property, or a property with no setter or only an init accessor. Make it an instance field, which may be readonly, or an instance property with a setter.

## BAUN009

A parameter has a type that baun can't set. See [Types](../../guides/parameters/#types) for the supported ones.

## BAUN010

A parameter is in a class that is neither a build class nor a [module](../../guides/modules/), so baun never sets it. Move it to the build class or a module.

## BAUN011

A parameter's name conflicts with another name. Names match case-insensitively and ignore dashes and underscores, so NuGetApiKey and NUGET_API_KEY are the same name. The parameter conflicts with:

- another parameter of the same name,
- the built-in option `--help`, `--version`, `-h` or `-v`,
- the prefix `--baun-` of the built-in options, because its name starts with Baun,
- the `.` that separates the prefix of a module parameter, because its name contains one, or
- a parameter of a [module](../../guides/modules/) the build uses, whose name matches once its `.` is ignored, such as `DotNetConfiguration` and `DotNet.Configuration`. A module parameter is also checked against the built-in options this way.

Rename it, or set another name with `[Parameter(Name = "...")]`.

## BAUN012

A parameter has the same name as the built-in option `--plan`, `--step` or `--verbosity`, so it takes over that option. The built-in option stays available with the prefix `--baun-`, such as `--baun-plan` (see [Built-in Options](../../guides/parameters/#built-in-options)). Set another name with `[Parameter(Name = "...")]` to keep the short option, or add BAUN012 to `<NoWarn>` if the parameter takes over the option on purpose.

## BAUN013

A method of the build class returns a `Step`. Steps are properties, so declare it as `Step Compile => _ => _`. A step can't take arguments; read [parameters](../../guides/parameters/) in its lambda instead.

## BAUN014

A step is a static property. baun runs steps on an instance of the build class, so remove `static`.

## BAUN015

A class marked with `[Module]` is nested, generic or not `partial`. Declare it as a top-level, non-generic `partial` class.

## BAUN016

`[Uses<T>]` names a class that isn't marked with `[Module]`. Mark it with `[Module]`, or use another class.

## BAUN017

Two modules the build uses have the same prefix, so their steps and parameters would have the same names. Give one of them another prefix with `[Uses<T>(Prefix = "...")]` on the build class (see [Names](../../guides/modules/#names)).

## BAUN018

A `[Link]` names something baun can't pass the parameter's value to: a module or prefix the class doesn't use, a member that isn't a parameter of a module, or a module parameter of another type. It's also reported for a `[Link]` on a member that isn't a parameter (see [Linking Parameters](../../guides/modules/#linking-parameters)).

## BAUN019

A module has an `[Entry]` attribute. Only the build class names the entry step, which can be a step of a module (see [Entry Step](../../guides/modules/#entry-step)). Remove the attribute from the module.

## BAUN020

A prefix of `[Module]` or `[Uses<T>]` is empty or contains characters other than letters and digits.

## BAUN021

Modules give a module different prefixes with `[Uses<T>(Prefix = "...")]`. A module has one prefix for the whole run, so baun uses the one it finds first. Set the prefix with `[Uses<T>(Prefix = "...")]` on the build class to choose it.

## BAUN022

`[Uses<T>]` can't add the property that returns the module, because the class already has a member of that name, another module's property has it (two module classes with the same name), it's the name of the class or it isn't a valid name. Name the property with `[Uses<T>(Property = "...")]` (see [Using a Module](../../guides/modules/#using-a-module)).

## BAUN023

A private parameter isn't used anywhere in its class. baun sets the parameter, so the IDE doesn't report it as unused. Use it in a step or remove it. A parameter with a `[Link]` counts as used, because baun passes its value to the modules.
