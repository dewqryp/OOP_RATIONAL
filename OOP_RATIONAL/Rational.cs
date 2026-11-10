namespace OOP_RATIONAL;

public class Rational
{
    private int numerator;
    private int denominator;

    public int Numerator
    {
        get => numerator;
        set
        {
            numerator = value;
            Simplify();
        }
    }

    public int Denominator
    {
        get => denominator;
        set
        {
            if (value == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");
            }

            denominator = value;
            Simplify();
        }
    }

    

    public Rational(int numerator)
        : this(numerator, 1)
    {
    }

    public Rational(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Denominator cannot be zero.");
        }

        this.numerator = numerator;
        this.denominator = denominator;
        Simplify();
    }

    public override string ToString() => $"Rational: {Numerator} / {Denominator}";

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    private void Simplify()
    {
        if (denominator < 0)
        {
            numerator *= -1;
            denominator *= -1;
        }

        int gcd = Gcd(Math.Abs(numerator), Math.Abs(denominator));
        numerator /= gcd;
        denominator /= gcd;
    }

    public static Rational operator +(Rational left, Rational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        int numerator = checked(left.numerator * right.denominator
                               + right.numerator * left.denominator);
        int denominator = checked(left.denominator * right.denominator);
        return new Rational(numerator, denominator);
    }

    public static Rational operator -(Rational left, Rational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        int numerator = checked(left.numerator * right.denominator
                               - right.numerator * left.denominator);
        int denominator = checked(left.denominator * right.denominator);
        return new Rational(numerator, denominator);
    }

    public static Rational operator *(Rational left, Rational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return new Rational(
            checked(left.numerator * right.numerator),
            checked(left.denominator * right.denominator));
    }

    public static Rational operator /(Rational left, Rational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (right.numerator == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }

        return new Rational(
            checked(left.numerator * right.denominator),
            checked(left.denominator * right.numerator));
    }

    public static bool operator ==(Rational left, Rational right) =>
        left.numerator == right.numerator
        && left.denominator == right.denominator;

    public static bool operator !=(Rational left, Rational right) => !(left == right);

    public static bool operator <(Rational left, Rational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return left.numerator * right.denominator
            < right.numerator * left.denominator;
    }

    public static bool operator >(Rational left, Rational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return left.numerator * right.denominator
            > right.numerator * left.denominator;
    }

    public static bool operator <=(Rational left, Rational right) =>
        left < right || left == right;

    public static bool operator >=(Rational left, Rational right) =>
        left > right || left == right;
}
