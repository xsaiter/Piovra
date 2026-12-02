namespace Piovra.Lia;

public class SparseMatrix<T> where T : IComparable<T> {
    readonly Dictionary<(int, int), T> _m = [];
    public SparseMatrix(int n, int m) {
        Requires.True(n > 0, "Height must be positive");
        Requires.True(m > 0, "Width must be positive");

        (N, M) = (n, m);
    }

    public int N { get; }
    public int M { get; }

    public T this[int i, int j] {
        get {
            ValidateIndices(i, j);
            var key = (i, j);
            if (_m.TryGetValue(key, out var value)) {
                return value;
            }
            throw new Exception($"No ({i} {j})");
        }
        set {
            ValidateIndices(i, j);
            var key = (i, j);
            _m[key] = value;
        }
    }

    void ValidateIndices(int i, int j) {
        Requires.True(i >= 0 && i < N, $"Index i({i}) out of range [0..{N - 1}]");
        Requires.True(j >= 0 && j < M, $"Index j({j}) out of range [0..{M - 1}]");
    }
}
