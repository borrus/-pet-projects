using Xunit;

// These tests replace the process-wide Console.In and Console.Out streams.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
