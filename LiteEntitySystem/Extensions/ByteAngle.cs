using System;

namespace LiteEntitySystem.Extensions
{
    /// <summary>
    /// One byte around the circle. 256 steps is about 1.4 degrees.
    /// </summary>
    public struct ByteAngle : IEquatable<ByteAngle>
    {
        public byte Step;

        public float Degrees => Step * (360f / 256f);

        public ByteAngle(float degrees)
        {
            degrees %= 360f;
            if (degrees < 0f)
                degrees += 360f;
            int step = (int)Math.Round(degrees * (256.0 / 360.0));
            if (step >= 256)
                step = 0;
            if (step < 0)
                step = 0;
            Step = (byte)step;
        }

        public bool Equals(ByteAngle other) => Step == other.Step;

        public override bool Equals(object obj) => obj is ByteAngle other && Equals(other);

        public override int GetHashCode() => Step;

        public static implicit operator ByteAngle(float degrees) => new ByteAngle(degrees);

        public static implicit operator float(ByteAngle value) => value.Degrees;

        public static ByteAngle Lerp(ByteAngle a, ByteAngle b, float t)
        {
            float delta = b.Degrees - a.Degrees;
            if (delta > 180f)
                delta -= 360f;
            if (delta < -180f)
                delta += 360f;
            return new ByteAngle(a.Degrees + delta * t);
        }
    }
}
