using Xunit;

// Tests share the static AutoWireVmDataContext.ServiceProvider, so they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
