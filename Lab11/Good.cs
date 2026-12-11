using System;

namespace Lab11.Library
{
    public class Goods : IComparable, IComparable<Goods>, IEquatable<Goods>
    {
        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            Goods other = obj as Goods;
            if (other == null)
                throw new ArgumentException("Объект не является Goods");
            return CompareTo(other);
        }

        public int CompareTo(Goods other)
        {
            if (other == null) return 1;
            return Price.CompareTo(other.Price);
        }
        public string Name { get; set; }
        public double Price { get; set; }

        public Goods() : this("Без имени", 0) { }

        public Goods(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public override string ToString()
        {
            return string.Format("{0} ({1:F2})", Name, Price);
        }

        

        public bool Equals(Goods other)
        {
            if (other == null) return false;
            return Name == other.Name && Math.Abs(Price - other.Price) < 0.0001;
        }

        public override bool Equals(object obj) { return Equals(obj as Goods); }
        public override int GetHashCode() { return (Name ?? "").GetHashCode() ^ Price.GetHashCode(); }
    }
}