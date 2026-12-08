---
title: Console Output
description: Customize the step headings, the summary and the result line of a run.
---

Besides the log messages, a run writes a heading for each step, a summary of the steps and a result line. Set what writes them with `Logging` in the build's [configuration](../../customization/configuration/):

```csharp
public void Configure(BaunConfiguration config) => config
    .Logging(logging => logging
        .StepHeader(StepHeaders.Underline)
        .Summary(Summaries.Table)
        .ResultLine(result => result.Out.WriteLine(result.Succeeded ? "OK" : "FAILED")));
```

Each takes a method that writes the output itself: with Spectre.Console through `Console`, or with any other library through `Out`. To leave an output out, pass a method that writes nothing:

```csharp
logging.StepHeader(_ => { }).Summary(_ => { });
```

## Step Headers

Outside CI, each step starts with a heading, a box by default. `StepHeaders` has the built-in ones: `Box`, `Underline` and `Line`. To write your own:

```csharp
logging.StepHeader(header => header.Out.WriteLine($"\n[{header.Number}/{header.Count}] {header.Title}\n"));
```

`Number` and `Count` count the steps of the run that have work. The heading of the errors and warnings before the summary uses the same method, with `Title` Errors and Warnings and no number. If the method throws, the step fails. On CI, the [log groups](../../guides/ci/#log-groups) take the place of the headings.

## Summary and Result Line

At the end of a run, `Summaries.Table` writes the steps with their status and duration, and `Summaries.ResultLine` whether the build succeeded, failed or was canceled and how long it took. Both get the result of the run: `Steps`, each with its `Name`, `Status` and `Duration`, `Succeeded`, `Canceled` and `Duration`.

```csharp
logging.Summary(summary =>
{
    foreach (StepResult step in summary.Steps.Where(step => step.Status == StepStatus.Failed))
    {
        summary.Out.WriteLine($"Failed: {step.Name}");
    }
});
```

A group is only listed when it failed, since it has no work of its own. If the method throws, the error is written and the built-in one is used instead, without changing the result of the build.
