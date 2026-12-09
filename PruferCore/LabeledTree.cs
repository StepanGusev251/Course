using System;
using System.Collections.Generic;
using System.Linq;

namespace PruferCore
{
    /// <summary>
    /// Модель помеченного дерева T = (V, E).
    /// </summary>
    public class LabeledTree
    {
        public int VertexCount { get; }
        public IReadOnlyList<Edge> Edges { get; }

        public LabeledTree(int vertexCount, IEnumerable<Edge> edges)
        {
            if (vertexCount < 2)
                throw new ArgumentException("Количество вершин дерева должно быть не менее 2.");

            VertexCount = vertexCount;
            var edgeList = edges?.Distinct().ToList() ?? new List<Edge>();
            edgeList.Sort();
            Edges = edgeList.AsReadOnly();
        }

        /// <summary>
        /// Строит списки смежности для каждой вершины (индексация от 1 до n).
        /// </summary>
        public Dictionary<int, SortedSet<int>> BuildAdjacencyList()
        {
            var adj = new Dictionary<int, SortedSet<int>>();
            for (int i = 1; i <= VertexCount; i++)
                adj[i] = new SortedSet<int>();

            foreach (var edge in Edges)
            {
                if (edge.U > VertexCount || edge.V > VertexCount)
                    throw new ArgumentOutOfRangeException($"Ребро {edge} содержит вершину больше n = {VertexCount}.");

                adj[edge.U].Add(edge.V);
                adj[edge.V].Add(edge.U);
            }

            return adj;
        }

        /// <summary>
        /// Возвращает массив степеней вершин (индекс 1..n).
        /// </summary>
        public int[] GetDegrees()
        {
            int[] degrees = new int[VertexCount + 1];
            foreach (var edge in Edges)
            {
                degrees[edge.U]++;
                degrees[edge.V]++;
            }
            return degrees;
        }
    }
}