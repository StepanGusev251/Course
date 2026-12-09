using System;

namespace PruferCore
{
    /// <summary>
    /// Представляет неориентированное ребро помеченного графа.
    /// </summary>
    public class Edge : IComparable<Edge>
    {
        public int U { get; }
        public int V { get; }

        public Edge(int u, int v)
        {
            if (u <= 0 || v <= 0)
                throw new ArgumentException("Номера вершин должны быть натуральными числами (начиная с 1).");
            if (u == v)
                throw new ArgumentException($"Петля ({u}, {v}) недопустима в дереве.");

            // Храним вершины в упорядоченном виде для корректного сравнения
            U = Math.Min(u, v);
            V = Math.Max(u, v);
        }

        public int CompareTo(Edge other)
        {
            if (other == null) return 1;
            int cmp = U.CompareTo(other.U);
            return cmp != 0 ? cmp : V.CompareTo(other.V);
        }

        public override bool Equals(object obj)
        {
            return obj is Edge edge && U == edge.U && V == edge.V;
        }

        public override int GetHashCode()
        {
            return U * 397 ^ V;
        }

        public override string ToString()
        {
            return $"({U}, {V})";
        }
    }
}