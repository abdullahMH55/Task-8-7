using System;

namespace Task_8_7
{
    internal class Point3D : IComparable<Point3D>, ICloneable
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        // Constructor chaining
        public Point3D() : this(0, 0, 0) { }

        public Point3D(int x) : this(x, 0, 0) { }

        public Point3D(int x, int y) : this(x, y, 0) { }

        public Point3D(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        // Override ToString
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        // Override Equals for proper == comparison
        public override bool Equals(object obj)
        {
            if (obj is Point3D point)
            {
                return X == point.X && Y == point.Y && Z == point.Z;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        // Operator overloading for ==
        public static bool operator ==(Point3D p1, Point3D p2)
        {
            if (ReferenceEquals(p1, p2)) return true;
            if (p1 is null || p2 is null) return false;
            return p1.Equals(p2);
        }

        public static bool operator !=(Point3D p1, Point3D p2)
        {
            return !(p1 == p2);
        }

        // IComparable implementation for sorting by X, then Y
        public int CompareTo(Point3D other)
        {
            if (other == null) return 1;

            int xComparison = X.CompareTo(other.X);
            if (xComparison != 0)
                return xComparison;

            return Y.CompareTo(other.Y);
        }

        // ICloneable implementation
        public object Clone()
        {
            return new Point3D(X, Y, Z);
        }
    }
}