using Coordinates2d = AoCTools.Frame.TwoDimensions.Coordinates;

namespace AoCTools.Frame.ThreeDimensions
{
    public class Coordinates : Coordinates2d, IEquatable<Coordinates>
    {
        public Coordinates(long row, long col, long height) : base(row, col)
        {
            Height = height;
        }

        public long Height { get; }

        public override string ToString()
        {
            return $"({Row},{Col},{Height})";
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

            return Row == other.Row && Col == other.Col && Height == other.Height;
        }

        #endregion
    }
}