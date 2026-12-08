---
title: "StepBuilder"
description: "Configures a Step."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class StepBuilder
```

Configures a [`Step`](../../baun/step/).

## Methods

### After

```csharp
public StepBuilder After(params Step[] steps)
```

Declares steps that, if they run, run before this step. This step doesn't depend on them.

Unlike [`DependsOn`](#dependson), the steps only run when they're named on the command line or another step needs them. For example, `Restore` with `After(Clean)` runs after `Clean` in `baun Clean Restore`, but `baun Restore` doesn't run `Clean`.

Parameters:

- `steps`: The steps that run first, if they run.

Returns: This builder, to chain further calls.

### AlwaysRuns

```csharp
public StepBuilder AlwaysRuns()
```

Runs this step even when an earlier step failed, for example to clean up.

The step still runs in its place in the order. Dependencies that were skipped because of the failure aren't run for it. A condition from [`OnlyWhen`](#onlywhen) still applies.

Returns: This builder, to chain further calls.

### Before

```csharp
public StepBuilder Before(params Step[] steps)
```

Declares steps that, if they run, run after this step. They don't depend on this step.

This is the reverse of [`After`](#after): `Clean` with `Before(Restore)` orders the steps the same way as `Restore` with `After(Clean)`.

Parameters:

- `steps`: The steps that run later, if they run.

Returns: This builder, to chain further calls.

### DependsOn

```csharp
public StepBuilder DependsOn(params Step[] steps)
```

Declares steps that must run before this step.

A step without [`Executes`](#executesaction) is a group that only runs its dependencies, for example to run the whole pipeline with one name. A group doesn't print a header or add a row to the summary:

```csharp
Step Ci => _ => _
    .DependsOn(Compile, Test, Pack);
```

Parameters:

- `steps`: The steps this step depends on, for example `DependsOn(Clean, Restore)`.

Returns: This builder, to chain further calls.

### Executes(Action)

```csharp
public StepBuilder Executes(Action action)
```

Sets the work this step does.

Parameters:

- `action`: The work to do.

Returns: This builder, to chain further calls.

### Executes(Action\<CancellationToken>)

```csharp
public StepBuilder Executes(Action<CancellationToken> action)
```

Sets the work this step does, with a token that is canceled when the build is canceled, such as with Ctrl+C.

Parameters:

- `action`: The work to do.

Returns: This builder, to chain further calls.

### Executes(Func\<CancellationToken, Task>)

```csharp
public StepBuilder Executes(Func<CancellationToken, Task> action)
```

Sets the asynchronous work this step does, with a token that is canceled when the build is canceled, such as with Ctrl+C.

Parameters:

- `action`: The work to do.

Returns: This builder, to chain further calls.

### Executes(Func\<Task>)

```csharp
public StepBuilder Executes(Func<Task> action)
```

Sets the asynchronous work this step does.

Parameters:

- `action`: The work to do.

Returns: This builder, to chain further calls.

### OnlyWhen

```csharp
public StepBuilder OnlyWhen(Func<bool> condition, string expression = "")
```

Runs this step only when a condition is true.

baun checks the condition right before the step starts, after its dependencies ran, so it can use values that earlier steps computed. When it's `false`, the step is skipped, and the steps that depend on it still run.

```csharp
Step Publish => _ => _
    .DependsOn(Pack)
    .OnlyWhen(() => GitHubActions.IsRunning)
    .Executes(() => ...);
```

Chain the call to add several conditions, which must all be true. If a condition throws, the step fails. The requirements of a step with conditions are checked right before it starts, and only if its conditions are true.

Parameters:

- `condition`: Returns whether the step runs, for example `() => GitHubActions.IsRunning`.
- `expression`: The expression of `condition`, filled in by the compiler.

Returns: This builder, to chain further calls.

### ProceedAfterFailure

```csharp
public StepBuilder ProceedAfterFailure()
```

Lets the build go on when this step fails.

The steps that depend on this step, directly or through other steps, don't run, but the other steps do. The build still fails at the end.

Returns: This builder, to chain further calls.

### Requires

```csharp
public StepBuilder Requires(Func<object?> value, string expression = "")
```

Declares a value this step needs, usually a parameter that only some steps use, such as an API key.

baun checks the requirements of every step it is going to run, including dependencies, after it sets the parameters and before the first step starts. If a value is `null`, `false`, an empty string or an empty array, the build fails without running any step, so it never stops halfway. This also means an earlier step of the same run can't meet a requirement. Check values that a step computes in the step that uses them instead.

```csharp
Step Publish => _ => _
    .DependsOn(Pack)
    .Requires(() => NuGetApiKey)
    .Executes(() => ...);
```

Chain the call to require several values. For a parameter that every run needs, make it non-nullable without an initial value instead.

Parameters:

- `value`: Returns the value, for example `() => NuGetApiKey`.
- `expression`: The expression of `value`, filled in by the compiler.

Returns: This builder, to chain further calls.

### TriggeredBy

```csharp
public StepBuilder TriggeredBy(params Step[] steps)
```

Declares steps that trigger this step: whenever one of them runs, this step runs after it.

This is the reverse of [`Triggers`](#triggers): `Notify` with `TriggeredBy(Publish)` is the same as `Publish` with `Triggers(Notify)`.

Parameters:

- `steps`: The steps that trigger this step.

Returns: This builder, to chain further calls.

### Triggers

```csharp
public StepBuilder Triggers(params Step[] steps)
```

Declares steps that run after this step whenever this step runs.

The steps and their dependencies are added to the run after this step, for example a step that sends a notification after `Publish`. They don't run when this step isn't part of the run.

Parameters:

- `steps`: The steps this step triggers.

Returns: This builder, to chain further calls.
