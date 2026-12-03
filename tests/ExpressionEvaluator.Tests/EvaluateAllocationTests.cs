using ExpressionEvaluator.Core;
using Xunit;

namespace ExpressionEvaluator.Tests;

public class EvaluateAllocationTests
{
    // 500 terms (999 chars). Building trace text at every step costs well over 1 MB here.
    private static readonly string LongExpression = string.Join("+", Enumerable.Repeat("1", 500));

    public static IEnumerable<object[]> Evaluators =>
    [
        [new BruteForceExpressionEvaluator()],
        [new OptimizedExpressionEvaluator()],
    ];

    [Theory]
    [MemberData(nameof(Evaluators))]
    public void Evaluate_DoesNotBuildTraceText(IExpressionEvaluator evaluator)
    {
        evaluator.Evaluate(LongExpression);

        var before = GC.GetAllocatedBytesForCurrentThread();
        var result = evaluator.Evaluate(LongExpression);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.Equal(500, result);
        Assert.True(allocated < 300_000, $"Evaluate allocated {allocated:N0} bytes");
    }
}
