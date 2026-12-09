using System;
using System.Collections.Generic;
using System.Linq;

namespace PruferCore
{
    /// <summary>
    /// Реализует алгоритмы кодирования дерева в код Прюфера и декодирования обратно.
    /// </summary>
    public class PruferCodec
    {
        private readonly TreeValidator _validator;

        public PruferCodec()
        {
            _validator = new TreeValidator();
        }

        /// <summary>
        /// Прямое преобразование: строит последовательность Прюфера по заданному дереву.
        /// </summary>
        public List<int> Encode(LabeledTree tree, out List<string> protocol)
        {
            _validator.ValidateTree(tree);
            protocol = new List<string>();

            int n = tree.VertexCount;
            var code = new List<int>(Math.Max(0, n - 2));
            if (n == 2)
            {
                protocol.Add("Для n = 2 последовательность Прюфера пуста.");
                return code;
            }

            var adj = tree.BuildAdjacencyList();
            int[] degree = tree.GetDegrees();

            // Очередь с приоритетом (SortedSet) для быстрого выбора наименьшего листа
            var leaves = new SortedSet<int>();
            for (int v = 1; v <= n; v++)
            {
                if (degree[v] == 1)
                    leaves.Add(v);
            }

            for (int step = 1; step <= n - 2; step++)
            {
                int minLeaf = leaves.Min;
                leaves.Remove(minLeaf);

                int neighbor = adj[minLeaf].First();
                code.Add(neighbor);

                protocol.Add($"Шаг {step}: удалён лист {minLeaf}, сосед {neighbor} записан в код.");

                adj[neighbor].Remove(minLeaf);
                adj[minLeaf].Clear();
                degree[minLeaf] = 0;
                degree[neighbor]--;

                if (degree[neighbor] == 1)
                    leaves.Add(neighbor);
            }

            return code;
        }

        /// <summary>
        /// Обратное преобразование: восстанавливает дерево по последовательности Прюфера.
        /// </summary>
        public LabeledTree Decode(int vertexCount, IReadOnlyList<int> pruferCode, out List<string> protocol)
        {
            _validator.ValidatePruferCode(vertexCount, pruferCode);
            protocol = new List<string>();

            int n = vertexCount;
            int[] degree = new int[n + 1];
            for (int v = 1; v <= n; v++)
                degree[v] = 1;

            foreach (int v in pruferCode)
                degree[v]++;

            var leaves = new SortedSet<int>();
            for (int v = 1; v <= n; v++)
            {
                if (degree[v] == 1)
                    leaves.Add(v);
            }

            var edges = new List<Edge>(n - 1);

            for (int i = 0; i < pruferCode.Count; i++)
            {
                int minLeaf = leaves.Min;
                leaves.Remove(minLeaf);

                int target = pruferCode[i];
                var edge = new Edge(minLeaf, target);
                edges.Add(edge);

                protocol.Add($"Шаг {i + 1}: лист {minLeaf} соединён с вершиной {target} -> ребро {edge}.");

                degree[minLeaf]--;
                degree[target]--;

                if (degree[target] == 1)
                    leaves.Add(target);
            }

            // Соединяем две последние оставшиеся вершины со степенью 1
            int uLast = leaves.Min;
            leaves.Remove(uLast);
            int vLast = leaves.Min;

            var lastEdge = new Edge(uLast, vLast);
            edges.Add(lastEdge);
            protocol.Add($"Финал: оставшиеся вершины {uLast} и {vLast} соединены ребром {lastEdge}.");

            return new LabeledTree(n, edges);
        }
    }
}