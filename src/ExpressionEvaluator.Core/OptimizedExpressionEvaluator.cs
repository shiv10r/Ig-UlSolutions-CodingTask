using System.Globalization;

namespace ExpressionEvaluator.Core;

/// <summary>
/// Single-pass O(n) time / O(n) space implementation (the classic "Basic Calculator II"
/// approach): walks the tokens once, keeping a stack of signed terms. "*" and "/" are
/// resolved immediately against the previous term; "+" and "-" just push the signed value.
/// The final result is the sum of the stack, so no backtracking or re-scanning is needed.
/// </summary>
public class OptimizedExpressionEvaluator : IExpressionEvaluator
{
    public double Evaluate(string expression) => Run(expression, steps: null);

    public EvaluationTrace EvaluateWithTrace(string expression)
    {
        var steps = new List<EvaluationStep>();
        var result = Run(expression, steps);
        return new EvaluationTrace { Result = result, Steps = steps };
    }

    // Trace text is only built when "steps" is supplied: building it costs O(n) per
    // token, which would turn plain evaluation into O(n^2).
    private static double Run(string expression, List<EvaluationStep>? steps)
    {
        var tokens = Tokenizer.Tokenize(expression);

        var terms = new List<double>();
        var pendingOp = '+';

        for (var i = 0; i < tokens.Count; i++)
        {
            var token = tokens[i];
            if (token.Type != TokenType.Number) continue;

            var value = token.Number;
            var before = terms.Count > 0 ? terms[^1] : 0;

            switch (pendingOp)
            {
                case '+':
                    terms.Add(value);
                    break;
                case '-':
                    terms.Add(-value);
                    break;
                case '*':
                    terms[^1] *= value;
                    break;
                case '/':
                    if (value == 0) throw new ExpressionException("Division by zero.");
                    terms[^1] /= value;
                    break;
                default:
                    throw new ExpressionException($"Unsupported operator '{pendingOp}'.");
            }

            steps?.Add(new EvaluationStep(steps.Count + 1, Describe(pendingOp, before, value, terms[^1]), BuildState(terms)));

            var nextOpIndex = i + 1;
            if (nextOpIndex < tokens.Count)
                pendingOp = tokens[nextOpIndex].Operator;
        }

        var result = terms.Sum();
        steps?.Add(new EvaluationStep(steps.Count + 1, $"Sum all terms = {Fmt(result)}", Fmt(result)));

        return result;
    }

    private static string Describe(char op, double before, double value, double after) => op is '+' or '-'
        ? $"Read {Fmt(value)}, pending op '{op}': push {op}{Fmt(value)} as a new term"
        : $"Read {Fmt(value)}, pending op '{op}': {Fmt(before)} {op} {Fmt(value)} = {Fmt(after)} (resolved immediately, no backtracking)";

    private static string BuildState(List<double> terms) => "[" + string.Join(", ", terms.Select(Fmt)) + "]";

    private static string Fmt(double value) => value % 1 == 0
        ? ((long)value).ToString(CultureInfo.InvariantCulture)
        : value.ToString(CultureInfo.InvariantCulture);
}
