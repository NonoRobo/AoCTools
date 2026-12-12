using System;
using System.Diagnostics;

namespace AoCTools.Frame.TwoDimensions
{
    /// <summary>
    /// Couple of values corresponding to Row and Column values in a grid.
    /// </summary>
    public class Coordinates : IEquatable<Coordinates>
    {
        /// <summary>
        /// Creates a Coordinate instance that is (0,0).
        /// </summary>
        public static Coordinates Zero => new Coordinates(0, 0);
        /// <summary>
        /// Creates a Coordinate instance that is (1,1).
        /// </summary>
        public static Coordinates One => new Coordinates(1, 1);

        /// <summary>
        /// Creates a coordinate couple of Row and Column values for a grid.
        /// </summary>
        /// <param name="row">Row value.</param>
        /// <param name="col">Column value.</param>
        public Coordinates(long row, long col)
        {
            Row = row;
            Col = col;
        }

        /// <summary>
        /// Creates a copy of a Coordinate instance.
        /// </summary>
        /// <param name="copy">Coordinate instance to copy from.</param>
        public Coordinates(Coordinates copy)
        {
            Row = copy.Row;
            Col = copy.Col;
        }

        /// <summary>
        /// Row value.
        /// </summary>
        public long Row { get; set; }
        /// <summary>
        /// Column value.
        /// </summary>
        public long Col { get; set; }

        /// <summary>
        /// Formats instance as "(R,C)", with R being Row value and C being Column value.
        /// </summary>
        public override string ToString()
        {
            return $"({Row},{Col})";
        }

        #region IEquatable

        /// <inheritsdoc/>
        public override int GetHashCode()
        {
            return Row.GetHashCode() * 17 + Col.GetHashCode();
        }

        /// <inheritsdoc/>
        public override bool Equals(object obj)
        {
            if (!(obj is Coordinates other))
                return false;

            return Equals(other);
        }

        public bool Equals(Coordinates other)
        {
            if (other == null)
                return false;

            return Row == other.Row && Col == other.Col;
        }

        #endregion

        #region Operators

        /// <summary>
        /// Creates new Coordinate instance which represents the addition of two Coordinate instances.
        /// </summary>
        public static Coordinates operator +(Coordinates a, Coordinates b)
        {
            return new Coordinates(a.Row + b.Row, a.Col + b.Col);
        }
        /// <summary>
        /// Creates new Coordinate instance which represents the substraction of two Coordinate instances.
        /// </summary>
        public static Coordinates operator -(Coordinates a, Coordinates b) => a + -1 * b;

        /// <summary>
        /// Creates new Coordinate instance which represents the multiplication of a value to a Coordinate instance.
        /// </summary>
        public static Coordinates operator *(Coordinates a, long mul)
        {
            return new Coordinates(mul * a.Row, mul * a.Col);
        }
        /// <summary>
        /// Creates new Coordinate instance which represents the multiplication of a value to a Coordinate instance.
        /// </summary>
        public static Coordinates operator *(int mul, Coordinates a) => a * (long)mul;
        /// <summary>
        /// Creates new Coordinate instance which represents the multiplication of a value to a Coordinate instance.
        /// </summary>
        public static Coordinates operator *(Coordinates a, int mul) => a * (long)mul;
        /// <summary>
        /// Creates new Coordinate instance which represents the multiplication of a value to a Coordinate instance.
        /// </summary>
        public static Coordinates operator *(long mul, Coordinates a) => a * mul;

        /// <summary>
        /// Creates new Coordinate instance which represents the division of a value to a Coordinate instance.
        /// </summary>
        public static Coordinates operator /(Coordinates a, int div) => a / (long)div;
        /// <summary>
        /// Creates new Coordinate instance which represents the division of a value to a Coordinate instance.
        /// </summary>
        public static Coordinates operator /(Coordinates a, long div)
        {
            return new Coordinates(a.Row / div, a.Col / div);
        }

        #endregion

        /// <summary>
        /// Gets all neighbors for all given <paramref name="coords"/>.
        /// </summary>
        /// <param name="coords"></param>
        /// <param name="considerDiagonals">If set to FALSE, it will only consider horizontal and vertical neighbors.</param>
        /// <returns>Array of all neighbors, no sort, no check for uniqueness.</returns>
        public static Coordinates[] GetNeighbors(Coordinates[] coords, bool considerDiagonals = true)
        {
            var neighbors = new HashSet<Coordinates>(coords);

            for (var i = 0; i < coords.Length; i++)
            {
                var coord = coords[i];

                // left
                neighbors.Add(new Coordinates(coord.Row, coord.Col - 1));

                if (considerDiagonals)
                {
                    neighbors.Add(new Coordinates(coord.Row - 1, coord.Col - 1));
                    neighbors.Add(new Coordinates(coord.Row + 1, coord.Col - 1));
                }

                // up and down
                neighbors.Add(new Coordinates(coord.Row - 1, coord.Col));
                neighbors.Add(new Coordinates(coord.Row + 1, coord.Col));

                // right
                neighbors.Add(new Coordinates(coord.Row, coord.Col + 1));

                if (considerDiagonals)
                {
                    neighbors.Add(new Coordinates(coord.Row - 1, coord.Col + 1));
                    neighbors.Add(new Coordinates(coord.Row + 1, coord.Col + 1));
                }
            }

            for (var i = 0; i < coords.Length; i++)
            {
                neighbors.Remove(coords[i]);
                Debug.WriteLine("Hellow?");
            }

            return neighbors.ToArray();
        }

        /// <summary>
        /// Computes coordinates of point between <paramref name="coordinates1"/> and <paramref name="coordinates2"/>.
        /// </summary>
        /// <param name="coordinates1"></param>
        /// <param name="coordinates2"></param>
        /// <returns></returns>
        public static Coordinates GetCenter(Coordinates coordinates1, Coordinates coordinates2)
        {
            return (coordinates1 + coordinates2) / 2L;
        }

        /// <summary>
        /// Computes coordinates of the point being the symetric of <paramref name="reference"/> by <paramref name="center"/>
        /// </summary>
        /// <param name="reference">The reference point for symetry</param>
        /// <param name="center">Center of symetry</param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static Coordinates GetSymmetric(Coordinates reference, Coordinates center)
        {
            return center + center - reference;
        }

        /// <summary>
        /// Computes euclidian distance between <paramref name="coordinates1"/> and <paramref name="coordinates2"/>
        /// </summary>
        /// <param name="coordinates1"></param>
        /// <param name="coordinates2"></param>
        /// <returns></returns>
        public static double ComputeDistance_Euclidian(Coordinates coordinates1, Coordinates coordinates2)
        {
            var maxCol = Math.Max(Math.Abs(coordinates1.Col), Math.Abs(coordinates2.Col));
            var minCol = Math.Min(Math.Abs(coordinates1.Col), Math.Abs(coordinates2.Col));
            var maxRow = Math.Max(Math.Abs(coordinates1.Row), Math.Abs(coordinates2.Row));
            var minRow = Math.Min(Math.Abs(coordinates1.Row), Math.Abs(coordinates2.Row));
            return Math.Sqrt(Math.Pow(maxCol - minCol, 2) + Math.Pow(maxRow - minRow, 2));
        }

        /// <summary>
        /// Computes manhattan distance between <paramref name="coordinates1"/> and <paramref name="coordinates2"/>
        /// </summary>
        /// <param name="coordinates1"></param>
        /// <param name="coordinates2"></param>
        /// <returns></returns>
        public static long ComputeDistance_Manhattan(Coordinates coordinates1, Coordinates coordinates2)
        {
            return Math.Abs(coordinates1.Row - coordinates2.Row) + Math.Abs(coordinates1.Col - coordinates2.Col);
        }

        /// <summary>
        /// Computes coordinates of a point from trilateration.
        /// </summary>
        /// <param name="coordinates1">Coordinates to #1.</param>
        /// <param name="distanceTo1">Distance from point to #1.</param>
        /// <param name="coordinates2">Coordinates to #2.</param>
        /// <param name="distanceTo2">Distance from point to #2.</param>
        /// <param name="coordinates3">Coordinates to #3.</param>
        /// <param name="distanceTo3">Distance from point to #3.</param>
        /// <returns></returns>
        public static Coordinates ComputeTrilateration_Euclidian(Coordinates coordinates1, double distanceTo1,
                                                                 Coordinates coordinates2, double distanceTo2,
                                                                 Coordinates coordinates3, double distanceTo3)
        { 
            double a = 2 * (coordinates2.Row - coordinates1.Row);
            double b = 2 * (coordinates2.Col - coordinates1.Col);
            double c = Math.Pow(distanceTo1, 2) - Math.Pow(distanceTo2, 2)
                     - Math.Pow(coordinates1.Row, 2) + Math.Pow(coordinates2.Row, 2)
                     - Math.Pow(coordinates1.Col, 2) + Math.Pow(coordinates2.Col, 2);
            double d = 2 * (coordinates3.Row - coordinates1.Row);
            double e = 2 * (coordinates3.Col - coordinates1.Col);
            double f = Math.Pow(distanceTo1, 2) - Math.Pow(distanceTo3, 2)
                     - Math.Pow(coordinates1.Row, 2) + Math.Pow(coordinates3.Row, 2)
                     - Math.Pow(coordinates1.Col, 2) + Math.Pow(coordinates3.Col, 2);

            double det = a * e - b * d;
            double x = (c * e - f * b) / det;
            double y = (a * f - d * c) / det;
            return new Coordinates((long)x, (long)y);
        }

        /// <summary>
        /// Computes coordinates of a point from trilateration.
        /// </summary>
        /// <param name="coordinates1">Coordinates to #1.</param>
        /// <param name="distanceTo1">Distance from point to #1.</param>
        /// <param name="coordinates2">Coordinates to #2.</param>
        /// <param name="distanceTo2">Distance from point to #2.</param>
        /// <param name="coordinates3">Coordinates to #3.</param>
        /// <param name="distanceTo3">Distance from point to #3.</param>
        /// <returns></returns>
        public static List<Coordinates> ComputeTrilateration_Manhattan(Coordinates coordinates1, long distanceTo1,
                                                                 Coordinates coordinates2, long distanceTo2,
                                                                 Coordinates coordinates3, long distanceTo3)
        {
            var diamond1 = ComputeManhattanDiamond(coordinates1, distanceTo1);
            var diamond2 = ComputeManhattanDiamond(coordinates2, distanceTo2);
            var diamond3 = ComputeManhattanDiamond(coordinates3, distanceTo3);

            var allDiamonds = new List<Coordinates>();
            allDiamonds.AddRange(diamond1);
            allDiamonds.AddRange(diamond2);
            allDiamonds.AddRange(diamond3);

            return allDiamonds
                .GroupBy(d => d)
                .Where(g => g.Count() == 3)
                .Select(g => g.First())
                .ToList();
        }

        /// <summary>
        /// Computes all points on Manhattan Diamond centered on <paramref name="center"/> with radius <paramref name="radius"/>.
        /// <paramref name="center">Center of Manhattan Diamond.</paramref>
        /// <paramref name="radius">Radius of Manhattan Diamond.</paramref>
        /// </summary>
        public static List<Coordinates> ComputeManhattanDiamond(Coordinates center, long radius)
        {
            var diamond = new List<Coordinates>();
            for (long x = 0, y=radius; x <= radius; x++,y--)
            {
                diamond.Add(new Coordinates(center.Row + x, center.Col + y));
                diamond.Add(new Coordinates(center.Row + x, center.Col - y));
                diamond.Add(new Coordinates(center.Row - x, center.Col + y));
                diamond.Add(new Coordinates(center.Row - x, center.Col - y));
            }
            return diamond.Distinct().ToList();
        }
    }
}