---
title: "BaunConfiguration"
description: "The configuration of a build, which IConfigureBuild.Configure changes."
editUrl: false
---

Namespace: `Baun`

```csharp
public sealed class BaunConfiguration
```

The configuration of a build, which [`IConfigureBuild.Configure`](../../baun/iconfigurebuild/#configure) changes.

Each hook can be added more than once, and the added hooks run in the order they were added. If the build implements the hook interface of the same name, such as [`IOnStepStarted`](../../baun/ionstepstarted/), they run after it. They fail the same way as that interface.

## Constructors

### BaunConfiguration()

```csharp
public BaunConfiguration()
```

## Methods

### Logging

```csharp
public BaunConfiguration Logging(Action<LoggingConfiguration> configure)
```

Configures how the build writes log messages and step headings.

Parameters:

- `configure`: Changes the logging configuration.

Returns: This configuration, to chain further calls.

### OnBuildCompleted(Action)

```csharp
public BaunConfiguration OnBuildCompleted(Action hook)
```

Adds code to run when a build completes, like [`IOnBuildCompleted`](../../baun/ionbuildcompleted/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildCompleted(Func\<Task>)

```csharp
public BaunConfiguration OnBuildCompleted(Func<Task> hook)
```

Adds code to run when a build completes, like [`IOnBuildCompleted`](../../baun/ionbuildcompleted/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildCreated(Action)

```csharp
public BaunConfiguration OnBuildCreated(Action hook)
```

Adds code to run when a build is created, like [`IOnBuildCreated`](../../baun/ionbuildcreated/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildCreated(Func\<Task>)

```csharp
public BaunConfiguration OnBuildCreated(Func<Task> hook)
```

Adds code to run when a build is created, like [`IOnBuildCreated`](../../baun/ionbuildcreated/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildFailed(Action)

```csharp
public BaunConfiguration OnBuildFailed(Action hook)
```

Adds code to run when a build fails, like [`IOnBuildFailed`](../../baun/ionbuildfailed/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildFailed(Func\<Task>)

```csharp
public BaunConfiguration OnBuildFailed(Func<Task> hook)
```

Adds code to run when a build fails, like [`IOnBuildFailed`](../../baun/ionbuildfailed/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildInitialized(Action)

```csharp
public BaunConfiguration OnBuildInitialized(Action hook)
```

Adds code to run when a build is initialized, like [`IOnBuildInitialized`](../../baun/ionbuildinitialized/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildInitialized(Func\<Task>)

```csharp
public BaunConfiguration OnBuildInitialized(Func<Task> hook)
```

Adds code to run when a build is initialized, like [`IOnBuildInitialized`](../../baun/ionbuildinitialized/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildSucceeded(Action)

```csharp
public BaunConfiguration OnBuildSucceeded(Action hook)
```

Adds code to run when a build succeeds, like [`IOnBuildSucceeded`](../../baun/ionbuildsucceeded/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnBuildSucceeded(Func\<Task>)

```csharp
public BaunConfiguration OnBuildSucceeded(Func<Task> hook)
```

Adds code to run when a build succeeds, like [`IOnBuildSucceeded`](../../baun/ionbuildsucceeded/).

Parameters:

- `hook`: The code to run.

Returns: This configuration, to chain further calls.

### OnStepCompleted(Action\<string>)

```csharp
public BaunConfiguration OnStepCompleted(Action<string> hook)
```

Adds code to run when a step completes, like [`IOnStepCompleted`](../../baun/ionstepcompleted/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepCompleted(Func\<string, Task>)

```csharp
public BaunConfiguration OnStepCompleted(Func<string, Task> hook)
```

Adds code to run when a step completes, like [`IOnStepCompleted`](../../baun/ionstepcompleted/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepFailed(Action\<string, Exception>)

```csharp
public BaunConfiguration OnStepFailed(Action<string, Exception> hook)
```

Adds code to run when a step fails, like [`IOnStepFailed`](../../baun/ionstepfailed/).

Parameters:

- `hook`: The code to run, with the name of the step and the exception it threw.

Returns: This configuration, to chain further calls.

### OnStepFailed(Func\<string, Exception, Task>)

```csharp
public BaunConfiguration OnStepFailed(Func<string, Exception, Task> hook)
```

Adds code to run when a step fails, like [`IOnStepFailed`](../../baun/ionstepfailed/).

Parameters:

- `hook`: The code to run, with the name of the step and the exception it threw.

Returns: This configuration, to chain further calls.

### OnStepStarted(Action\<string>)

```csharp
public BaunConfiguration OnStepStarted(Action<string> hook)
```

Adds code to run when a step starts, like [`IOnStepStarted`](../../baun/ionstepstarted/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepStarted(Func\<string, Task>)

```csharp
public BaunConfiguration OnStepStarted(Func<string, Task> hook)
```

Adds code to run when a step starts, like [`IOnStepStarted`](../../baun/ionstepstarted/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepSucceeded(Action\<string>)

```csharp
public BaunConfiguration OnStepSucceeded(Action<string> hook)
```

Adds code to run when a step succeeds, like [`IOnStepSucceeded`](../../baun/ionstepsucceeded/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.

### OnStepSucceeded(Func\<string, Task>)

```csharp
public BaunConfiguration OnStepSucceeded(Func<string, Task> hook)
```

Adds code to run when a step succeeds, like [`IOnStepSucceeded`](../../baun/ionstepsucceeded/).

Parameters:

- `hook`: The code to run, with the name of the step.

Returns: This configuration, to chain further calls.
