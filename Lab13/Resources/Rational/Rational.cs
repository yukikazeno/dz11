namespace Tumakov
{
    [DeveloperInfo("Testik Testov", DevelopmentTime = "2027-02-10")]
    public class Rational
    {
        private int _numerator;
        private int _denominator;

        public int Numerator => _numerator;
        public int Denominator => _denominator;

        public Rational(int numerator, int denominator = 1)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменатель не может быть равен нулю.");

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            int gcd = GetGCD(Math.Abs(numerator), denominator);
            _numerator = numerator / gcd;
            _denominator = denominator / gcd;
        }

        private static int GetGCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a == 0 ? 1 : a;
        }

        public static bool operator ==(Rational a, Rational b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a._numerator == b._numerator && a._denominator == b._denominator;
        }

        public static bool operator !=(Rational a, Rational b) => !(a == b);

        public static bool operator <(Rational a, Rational b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            return (long)a._numerator * b._denominator < (long)b._numerator * a._denominator;
        }

        public static bool operator >(Rational a, Rational b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            return (long)a._numerator * b._denominator > (long)b._numerator * a._denominator;
        }

        public static bool operator <=(Rational a, Rational b) => !(a > b);
        public static bool operator >=(Rational a, Rational b) => !(a < b);

        public override bool Equals(object obj) => obj is Rational other && this == other;
        public override int GetHashCode() => HashCode.Combine(_numerator, _denominator);


        public static Rational operator +(Rational a, Rational b) =>
            new Rational(a._numerator * b._denominator + b._numerator * a._denominator, a._denominator * b._denominator);

        public static Rational operator -(Rational a, Rational b) =>
            new Rational(a._numerator * b._denominator - b._numerator * a._denominator, a._denominator * b._denominator);

        public static Rational operator *(Rational a, Rational b) =>
            new Rational(a._numerator * b._numerator, a._denominator * b._denominator);

        public static Rational operator /(Rational a, Rational b)
        {
            if (b._numerator == 0)
                throw new DivideByZeroException("Деление на ноль.");
            return new Rational(a._numerator * b._denominator, a._denominator * b._numerator);
        }

        public static Rational operator %(Rational a, Rational b)
        {
            if (b._numerator == 0)
                throw new DivideByZeroException("Деление на ноль.");
            int quotient = (a._numerator * b._denominator) / (a._denominator * b._numerator);
            return a - b * new Rational(quotient, 1);
        }

        public static Rational operator ++(Rational a) => a + new Rational(1, 1);
        public static Rational operator --(Rational a) => a - new Rational(1, 1);

        
        public static implicit operator Rational(int value) => new Rational(value, 1);

        public static explicit operator int(Rational r) => r._numerator / r._denominator;

        public static explicit operator float(Rational r) => (float)r._numerator / r._denominator;

        public static explicit operator Rational(float value)
        {
            const int precision = 10000;
            return new Rational((int)Math.Round(value * precision), precision);
        }

       public override string ToString()
        {
            return _denominator == 1 ? $"{_numerator}" : $"{_numerator}/{_denominator}";
        }
    }
}
