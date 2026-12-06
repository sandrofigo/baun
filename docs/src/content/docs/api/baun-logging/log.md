---
title: "Log"
description: "Writes log messages, each on a line that starts with the time and the level, such as 14:03:52 INF Restoring."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public static class Log
```

Writes log messages, each on a line that starts with the time and the level, such as `14:03:52 INF Restoring`.

Messages are message templates: name the values in braces and pass them in the same order, such as `Log.Information("Built {Project} in {Configuration}", project.Name, Configuration)`. The values are highlighted in the output. Use `{{` and `}}` for literal braces.

Builds write messages of [`LogLevel.Debug`](../../baun-logging/loglevel/) and above. Pass `--verbosity <level>` or set `BAUN_VERBOSITY` to change that, such as `--verbosity information` to hide the output of tools.

## Methods

### Debug(Exception?, string, object?\[\])

```csharp
public static void Debug(Exception? exception, string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Debug`](../../baun-logging/loglevel/) followed by an exception.

Parameters:

- `exception`: The exception to write after the message.
- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Debug(string, object?\[\])

```csharp
public static void Debug(string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Debug`](../../baun-logging/loglevel/).

Parameters:

- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Error(Exception?, string, object?\[\])

```csharp
public static void Error(Exception? exception, string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Error`](../../baun-logging/loglevel/) followed by an exception.

Parameters:

- `exception`: The exception to write after the message.
- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Error(string, object?\[\])

```csharp
public static void Error(string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Error`](../../baun-logging/loglevel/).

Parameters:

- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Fatal(Exception?, string, object?\[\])

```csharp
public static void Fatal(Exception? exception, string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Fatal`](../../baun-logging/loglevel/) followed by an exception.

Parameters:

- `exception`: The exception to write after the message.
- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Fatal(string, object?\[\])

```csharp
public static void Fatal(string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Fatal`](../../baun-logging/loglevel/).

Parameters:

- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Information(Exception?, string, object?\[\])

```csharp
public static void Information(Exception? exception, string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Information`](../../baun-logging/loglevel/) followed by an exception.

Parameters:

- `exception`: The exception to write after the message.
- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Information(string, object?\[\])

```csharp
public static void Information(string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Information`](../../baun-logging/loglevel/).

Parameters:

- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### IsEnabled

```csharp
public static bool IsEnabled(LogLevel level)
```

Returns whether messages of `level` are written.

### Verbose(Exception?, string, object?\[\])

```csharp
public static void Verbose(Exception? exception, string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Verbose`](../../baun-logging/loglevel/) followed by an exception.

Parameters:

- `exception`: The exception to write after the message.
- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Verbose(string, object?\[\])

```csharp
public static void Verbose(string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Verbose`](../../baun-logging/loglevel/).

Parameters:

- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Warning(Exception?, string, object?\[\])

```csharp
public static void Warning(Exception? exception, string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Warning`](../../baun-logging/loglevel/) followed by an exception.

Parameters:

- `exception`: The exception to write after the message.
- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.

### Warning(string, object?\[\])

```csharp
public static void Warning(string messageTemplate, params object?[] propertyValues)
```

Writes a message of [`LogLevel.Warning`](../../baun-logging/loglevel/).

Parameters:

- `messageTemplate`: The message, with the names of its values in braces.
- `propertyValues`: The values of the names in the message, in order.
