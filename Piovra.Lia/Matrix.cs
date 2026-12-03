namespace Piovra.Lia;

public class Matrix {
    readonly double[,] _a;

    public Matrix(double[,] a) {
        Requires.NotNull(a);
        _a = a;
    }

    public Matrix(int n, int m) : this(new double[n, m]) { }

    public static Matrix Square(int n) => new(n, n);

    public bool IsSquare => N == M;

    public int N => _a.Rows();
    public int M => _a.Cols();

    public double this[int i, int j] {
        get => _a[i, j];
        set => _a[i, j] = value;
    }

    public static Matrix operator *(Matrix a, Matrix b) {
        Requires.NotNull(a);
        Requires.NotNull(b);
        Requires.True(a.M == b.N);

        var c = new Matrix(a.N, b.M);
        for (var i = 0; i < a.N; ++i) {
            for (var j = 0; j < b.M; ++j) {
                for (var k = 0; k < a.M; ++k) {
                    c[i, j] += a[i, k] * b[k, j];
                }
            }
        }
        return c;
    }

    public Matrix Transform(Func<double, double> transform) => Transform(transform, _ => true);

    public Matrix Transform(Func<double, double> transform, Func<double, bool> canTransform) {
        for (var i = 0; i < N; ++i) {
            for (var j = 0; j < M; ++j) {
                if (canTransform(_a[i, j])) {
                    _a[i, j] = transform(_a[i, j]);
                }
            }
        }
        return this;
    }

    public static Matrix operator +(Matrix a, double v) => a.Copy().Transform(x => x + v);
    public static Matrix operator -(Matrix a, double v) => a.Copy().Transform(x => x - v);
    public static Matrix operator *(Matrix a, double v) => a.Copy().Transform(x => x * v);
    public static Matrix operator /(Matrix a, double v) => a.Copy().Transform(x => x / v);

    public static Matrix operator +(Matrix a, Matrix b) {
        Requires.True(a.N == b.N && a.M == b.M);
        var c = new Matrix(a.N, a.M);
        for (var i = 0; i < a.N; ++i) {
            for (var j = 0; j < a.M; ++j) {
                c[i, j] = a[i, j] + b[i, j];
            }
        }
        return c;
    }

    public static Matrix operator -(Matrix a, Matrix b) {
        Requires.True(a.N == b.N && a.M == b.M);
        var c = new Matrix(a.N, a.M);
        for (var i = 0; i < a.N; ++i) {
            for (var j = 0; j < a.M; ++j) {
                c[i, j] = a[i, j] - b[i, j];
            }
        }
        return c;
    }

    public static bool Eq(double[,] a, double[,] b) {
        var na = a.Rows(); int ma = a.Cols();
        var nb = b.Rows(); var mb = b.Cols();
        if (na != nb || ma != mb) {
            return false;
        }
        for (var i = 0; i < na; ++i) {
            for (var j = 0; j < ma; ++j) {
                if (!a[i, j].Eq(b[i, j])) {
                    return false;
                }
            }
        }
        return true;
    }

    public Matrix Copy() => new(CopyArray());

    double[,] CopyArray() {
        var clone = _a.Clone() as double[,];
        Requires.NotNull(clone);
        return clone;
    }
}
