---
title: "BuildConfiguration"
description: "The configuration of a build, which IConfigureBuild.Configure changes."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class BuildConfiguration
```

The configuration of a build, which [`IConfigureBuild.Configure`](../../baun/iconfigurebuild/#configure) changes.

Each hook can be added more than once. Hooks run in the order they are added, after the hook interface of the same name when the build implements it, and fail the same way (see [`IOnStepStarted`](../../baun/ionstepstarted/) and the other hook interfaces).

## Constructors

### BuildConfiguration()

```csharp
public BuildConfiguration()
```

## Methods

### Logging

```csharp
public BuildConfiguration Logging(Action<LoggingConfiguration> configure)
```

Configures how the build writes log messages and step headings.

Parameters:

- `configure`: Changes the logging configuration.

Returns: This configuration, to chain further calls.

### OnBuildCompleted(Action)

```csharp
public BuildConfiguration OnBuildCompleted(Action hook)
```

Adds code to run when a build completes, like [`IOnBuildCompleted`](../../baun/ionbuildcompleted/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildCompleted(Func\<Task>)

```csharp
public BuildConfiguration OnBuildCompleted(Func<Task> hook)
```

Adds code to run when a build completes, like [`IOnBuildCompleted`](../../baun/ionbuildcompleted/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildCreated(Action)

```csharp
public BuildConfiguration OnBuildCreated(Action hook)
```

Adds code to run when a build is created, like [`IOnBuildCreated`](../../baun/ionbuildcreated/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildCreated(Func\<Task>)

```csharp
public BuildConfiguration OnBuildCreated(Func<Task> hook)
```

Adds code to run when a build is created, like [`IOnBuildCreated`](../../baun/ionbuildcreated/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildFailed(Action)

```csharp
public BuildConfiguration OnBuildFailed(Action hook)
```

Adds code to run when a build fails, like [`IOnBuildFailed`](../../baun/ionbuildfailed/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildFailed(Func\<Task>)

```csharp
public BuildConfiguration OnBuildFailed(Func<Task> hook)
```

Adds code to run when a build fails, like [`IOnBuildFailed`](../../baun/ionbuildfailed/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildInitialized(Action)

```csharp
public BuildConfiguration OnBuildInitialized(Action hook)
```

Adds code to run when a build is initialized, like [`IOnBuildInitialized`](../../baun/ionbuildinitialized/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildInitialized(Func\<Task>)

```csharp
public BuildConfiguration OnBuildInitialized(Func<Task> hook)
```

Adds code to run when a build is initialized, like [`IOnBuildInitialized`](../../baun/ionbuildinitialized/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildSucceeded(Action)

```csharp
public BuildConfiguration OnBuildSucceeded(Action hook)
```

Adds code to run when a build succeeds, like [`IOnBuildSucceeded`](../../baun/ionbuildsucceeded/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildSucceeded(Func\<Task>)

```csharp
public BuildConfiguration OnBuildSucceeded(Func<Task> hook)
```

Adds code to run when a build succeeds, like [`IOnBuildSucceeded`](../../baun/ionbuildsucceeded/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnStepCompleted(Action\<string>)

```csharp
public BuildConfiguration OnStepCompleted(Action<string> hook)
```

Adds code to run when a step completes, like [`IOnStepCompleted`](../../baun/ionstepcompleted/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepCompleted(Func\<string, Task>)

```csharp
public BuildConfiguration OnStepCompleted(Func<string, Task> hook)
```

Adds code to run when a step completes, like [`IOnStepCompleted`](../../baun/ionstepcompleted/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepFailed(Action\<string, Exception>)

```csharp
public BuildConfiguration OnStepFailed(Action<string, Exception> hook)
```

Adds code to run when a step fails, like [`IOnStepFailed`](../../baun/ionstepfailed/).

Parameters:

- `hook`: The code to run, with the name of the step and the exception it threw.

Returns: This configuration, to chain further calls.

### OnStepFailed(Func\<string, Exception, Task>)

```csharp
public BuildConfiguration OnStepFailed(Func<string, Exception, Task> hook)
```

Adds code to run when a step fails, like [`IOnStepFailed`](../../baun/ionstepfailed/).

Parameters:

- `hook`: The code to run, with the name of the step and the exception it threw.

Returns: This configuration, to chain further calls.

### OnStepStarted(Action\<string>)

```csharp
public BuildConfiguration OnStepStarted(Action<string> hook)
```

Adds code to run when a step starts, like [`IOnStepStarted`](../../baun/ionstepstarted/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepStarted(Func\<string, Task>)

```csharp
public BuildConfiguration OnStepStarted(Func<string, Task> hook)
```

Adds code to run when a step starts, like [`IOnStepStarted`](../../baun/ionstepstarted/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepSucceeded(Action\<string>)

```csharp
public BuildConfiguration OnStepSucceeded(Action<string> hook)
```

Adds code to run when a step succeeds, like [`IOnStepSucceeded`](../../baun/ionstepsucceeded/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepSucceeded(Func\<string, Task>)

```csharp
public BuildConfiguration OnStepSucceeded(Func<string, Task> hook)
```

Adds code to run when a step succeeds, like [`IOnStepSucceeded`](../../baun/ionstepsucceeded/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.
