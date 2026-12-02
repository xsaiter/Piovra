using Piovra.Lia;

namespace Piovra.Nn;

public interface ITrainingSetGenerator {
    TrainingSet Generate(int n, int m, Vector optimalWeights, Range<double> range, double minMargin);
}
