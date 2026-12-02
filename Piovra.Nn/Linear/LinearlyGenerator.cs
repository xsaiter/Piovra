using Piovra.Lia;

namespace Piovra.Nn;

class LinearlyGenerator : ITrainingSetGenerator {
    public TrainingSet Generate(int n, int m, Vector optimalWeights, Range<double> range, double minMargin) {
        var ma = new Matrix(n, m);
        var rnd = new Random(42);
        for (int i = 0; i < n; ++i) {
            ma[i, 0] = 1.0;
            var v = Vector.Create(m, 0);
            v[0] = 1.0;
            for (int j = 1; j < m; ++j) {
                var x = rnd.NextDouble() * 10 - 5;
                v[j] = x;
            }
            var margin = v.DotProduct(optimalWeights);
            if (Math.Abs(margin) > minMargin) {
                for (int j = 0; j < m; ++j) {
                    ma[i, j] = v[j];
                }
            }
        }
        return new TrainingSet(ma, optimalWeights);
    }
}
