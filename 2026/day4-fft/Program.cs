using System.Diagnostics;
using System.Numerics;

// Day 4 via FFT: O(n log n) per barcode instead of O(n^2).
//
// Idea: length k fails  <=>  some pair of known positions with DIFFERENT colors
// sits at a distance that is a multiple of k.
//   1. For every distance d, count conflicting pairs:
//        conflicts(d) = known(d) - sum_c same_c(d)
//      Each term is an autocorrelation of a 0/1 indicator array -> FFT computes all d at once.
//   2. k is good iff bad[k], bad[2k], ... are all false. Checking all k is a harmonic sum: O(n log n).
//
// Usage: dotnet run [path-to-input]   (defaults to ../day4/input.txt)

var path = args.Length > 0 ? args[0] : "../day4/input.txt";
var input = File.ReadAllLines(path).Where(l => l.Length > 0).ToArray();

(string Line, int Expected)[] examples =
[
    ("rgbrgbrgbr", 3),
    ("?rv", 2),
    ("o??v???y", 5),
    ("??bg?v??", 4),
    ("??b?????", 1),
    ("???", 1),
];
foreach (var (line, expected) in examples)
{
    var actual = MinInstructionsFft(line);
    if (actual != expected)
        throw new Exception($"{line}: expected {expected}, got {actual}");
}

// Cross-check against brute force on random barcodes.
var rng = new Random(42);
for (int t = 0; t < 2000; t++)
{
    var len = rng.Next(1, 60);
    var colors = "roygbv"[..rng.Next(1, 7)];
    var s = new string(
        Enumerable
            .Range(0, len)
            .Select(_ => rng.NextDouble() < 0.4 ? '?' : colors[rng.Next(colors.Length)])
            .ToArray()
    );
    if (MinInstructionsFft(s) != MinInstructionsBrute(s))
        throw new Exception(
            $"mismatch on {s}: fft {MinInstructionsFft(s)}, brute {MinInstructionsBrute(s)}"
        );
}

var sw = Stopwatch.StartNew();
var part1 = input.Sum(MinInstructionsFft);
var part2 = MinInstructionsFft(string.Concat(input));
Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}  ({sw.ElapsedMilliseconds} ms total)");

// Adversarial case: answer is the full length, so brute force must try every k.
// Mostly '?' with a few far-apart colors means wrong k values survive deep into the scan.
var adv = Adversarial(30_000);
sw.Restart();
var fftAns = MinInstructionsFft(adv);
var fftMs = sw.ElapsedMilliseconds;
sw.Restart();
var bruteAns = MinInstructionsBrute(adv);
var bruteMs = sw.ElapsedMilliseconds;
Console.WriteLine(
    $"Adversarial n={adv.Length}: fft {fftAns} in {fftMs} ms, brute {bruteAns} in {bruteMs} ms"
);

static int MinInstructionsFft(string line)
{
    int n = line.Length;
    if (n == 0)
        return 0;

    // Zero-pad to >= 2n so the circular correlation doesn't wrap around.
    int size = 1;
    while (size < 2 * n)
        size <<= 1;

    // conflicts(d) = known(d) - sum_c same_c(d). For a real array a, autocorrelation is
    // IFFT(|FFT(a)|^2), so combine everything in the frequency domain and do one inverse FFT.
    var power = new double[size];

    AddPower(power, line, c => c != '?', +1);
    foreach (var color in line.Where(c => c != '?').Distinct())
        AddPower(power, line, c => c == color, -1);

    var spectrum = power.Select(p => new Complex(p, 0)).ToArray();
    Fft(spectrum, invert: true);

    // bad[d]: some conflicting pair at distance d.
    var bad = new bool[n];
    for (int d = 1; d < n; d++)
        bad[d] = Math.Round(spectrum[d].Real) > 0;

    // Smallest k with no bad multiple. k = n always works (no distances >= n).
    for (int k = 1; k < n; k++)
    {
        bool ok = true;
        for (int m = k; m < n; m += k)
            if (bad[m])
            {
                ok = false;
                break;
            }
        if (ok)
            return k;
    }
    return n;

    void AddPower(double[] acc, string s, Func<char, bool> indicator, int sign)
    {
        var a = new Complex[size];
        for (int i = 0; i < s.Length; i++)
            if (indicator(s[i]))
                a[i] = 1;
        Fft(a, invert: false);
        for (int i = 0; i < size; i++)
        {
            var mag = a[i].Magnitude;
            acc[i] += sign * mag * mag;
        }
    }
}

// Iterative radix-2 Cooley-Tukey. a.Length must be a power of two.
static void Fft(Complex[] a, bool invert)
{
    int n = a.Length;

    for (int i = 1, j = 0; i < n; i++)
    {
        int bit = n >> 1;
        for (; (j & bit) != 0; bit >>= 1)
            j ^= bit;
        j ^= bit;
        if (i < j)
            (a[i], a[j]) = (a[j], a[i]);
    }

    for (int len = 2; len <= n; len <<= 1)
    {
        double angle = 2 * Math.PI / len * (invert ? -1 : 1);
        var wLen = new Complex(Math.Cos(angle), Math.Sin(angle));
        for (int i = 0; i < n; i += len)
        {
            var w = Complex.One;
            for (int j = 0; j < len / 2; j++)
            {
                var u = a[i + j];
                var v = a[i + j + len / 2] * w;
                a[i + j] = u + v;
                a[i + j + len / 2] = u - v;
                w *= wLen;
            }
        }
    }

    if (invert)
        for (int i = 0; i < n; i++)
            a[i] /= n;
}

// Reference: the original loop, used to verify the FFT version.
static int MinInstructionsBrute(string line)
{
    for (int k = 1; k <= line.Length; k++)
        if (FitsLength(line, k))
            return k;
    return line.Length;
}

static bool FitsLength(string line, int k)
{
    var key = new char[k];
    Array.Fill(key, '?');
    for (int i = 0; i < line.Length; i++)
    {
        if (line[i] == '?')
            continue;
        ref var slot = ref key[i % k];
        if (slot == '?')
            slot = line[i];
        else if (slot != line[i])
            return false;
    }
    return true;
}

// First half 'r', a single 'g' at the very end, '?' elsewhere.
// Conflict distances are n/2 .. n-1, and every k < n has a multiple in that range, so the answer is n.
// Brute force only hits the conflict at the last character, so it scans the full string for every k.
static string Adversarial(int n)
{
    var c = new char[n];
    Array.Fill(c, '?');
    for (int i = 0; i < n / 2; i++)
        c[i] = 'r';
    c[n - 1] = 'g';
    return new string(c);
}
