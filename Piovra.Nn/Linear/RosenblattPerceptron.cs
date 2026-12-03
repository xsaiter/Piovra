using Piovra.Lia;

namespace Piovra.Nn;

public class RosenblattPerceptron {
    readonly double _eta;
    readonly double _maxEpochs;
    Vector? _weights;
    bool _isInitialized;

    public RosenblattPerceptron(double eta = 1.0, double maxEpochs = 1000) {
        _eta = eta;
        _maxEpochs = maxEpochs;
    }

    public void Fit(TrainingSet trainingSet) {
        _isInitialized = true;
        _weights = Vector.Create(trainingSet.Features.M, 0);
    }

    public double Predict(Vector x) {
        Requires.True(_isInitialized);
        Requires.NotNull(_weights);
        return _weights.DotProduct(x) > 0 ? 1.0 : -1.0;
    }

    public ConvergenceResult VerifyConvergence(Vector optimalWeights, TrainingSet trainingSet) {
        Requires.True(_isInitialized);
        Requires.NotNull(_weights);
        var result = new ConvergenceResult();
        return result;
    }
}
