namespace Piovra.Lia;

public class Vector {
    readonly double[] _a;

    public Vector(double[] a) {
        Requires.NotNull(a);
        _a = a;
    }

    public Vector(int length) : this(new double[length]) { }

    public static Vector Create(int length, double initialValue) {
        var v = new Vector(length);
        v.SetForAll(initialValue);
        return v;
    }

    public int N => _a.Length;

    public double this[int i] {
        get => _a[i];
        set => _a[i] = value;
    }

    public void SetForAll(double value) {
        for (var i = 0; i < N; ++i) {
            _a[i] = value;
        }
    }

    public Vector Transform(Func<double, double> transform) => Transform(transform, _ => true);

    public Vector Transform(Func<double, double> transform, Func<double, bool> canTransform) {
        for (var i = 0; i < N; ++i) {
            if (canTransform(_a[i])) {
                _a[i] = transform(_a[i]);
            }
        }
        return this;
    }

    public static Vector operator +(Vector a, double v) => a.Copy().Transform(x => x + v);
    public static Vector operator -(Vector a, double v) => a.Copy().Transform(x => x - v);
    public static Vector operator *(Vector a, double v) => a.Copy().Transform(x => x * v);
    public static Vector operator /(Vector a, double v) => a.Copy().Transform(x => x / v);

    public static Vector operator *(double v, Vector a) => a * v;

    public static Vector operator +(Vector a, Vector b) {
        a.EnsureSameLengths(b);
        var result = new Vector(a.N);
        for (int i = 0; i < a.N; ++i)
            result[i] = a[i] + b[i];
        return result;
    }

    public static Vector operator -(Vector a, Vector b) {
        a.EnsureSameLengths(b);
        var result = new Vector(a.N);
        for (int i = 0; i < a.N; ++i)
            result[i] = a[i] - b[i];
        return result;
    }


    public void EnsureSameLengths(Vector other) {
        Requires.NotNull(other);
        Requires.True(N == other.N, $"Vector lengths must be equal ({N} != {other.N}).");
    }

    public Vector Copy() => new(CopyArray());

    double[] CopyArray() {
        var result = _a.Clone() as double[];
        Requires.NotNull(result);
        return result;
    }

    public double NormL2Squared() => DotProduct(this);
    public double NormL2() => Math.Sqrt(NormL2Squared());

    public double DotProduct(Vector b) {
        Requires.True(N == b.N);
        var result = 0.0;
        for (int i = 0; i < N; ++i) {
            result += this[i] * b[i];
        }
        return result;
    }

    public Vector HadamardProduct(Vector b) {
        EnsureSameLengths(b);
        var result = new Vector(N);
        for (int i = 0; i < N; ++i) {
            result[i] = this[i] * b[i];
        }
        return result;
    }
}
