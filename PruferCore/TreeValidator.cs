using System;
using System.Collections.Generic;

namespace PruferCore
{
    /// <summary>
    /// Выполняет проверку корректности дерева и последовательности Прюфера.
    /// </summary>
    public class TreeValidator
    {
        /// <summary>
        /// Проверяет, является ли граф связным ациклическим деревом (m = n - 1 и связность через BFS).
        /// </summary>
        public void ValidateTree(LabeledTree tree)
        {
            if (tree == null)
                throw new ArgumentNullException(nameof(tree));

            int n = tree.VertexCount;
            if (tree.Edges.Count != n - 1)
                throw new InvalidOperationException(
                    $"Граф не является деревом: для {n} вершин должно быть {n - 1} рёбер, задано {tree.Edges.Count}.");

            var adj = tree.BuildAdjacencyList();
            bool[] visited = new bool[n + 1];
            Queue<int> queue = new Queue<int>();

            visited[1] = true;
            queue.Enqueue(1);
            int visitedCount = 0;

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                visitedCount++;

                foreach (int neighbor in adj[current])
                {
                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        queue.Enqueue(neighbor);
                    }
                }
            }

            if (visitedCount != n)
                throw new InvalidOperationException("Заданный граф несвязен (или содержит циклы) и не является деревом.");
        }

        /// <summary>
        /// Проверяет корректность последовательности Прюфера для заданного числа вершин n.
        /// </summary>
        public void ValidatePruferCode(int vertexCount, IReadOnlyList<int> pruferCode)
        {
            if (vertexCount < 2)
                throw new ArgumentException("Количество вершин должно быть не менее 2.");

            if (pruferCode == null)
                throw new ArgumentNullException(nameof(pruferCode));

            if (pruferCode.Count != vertexCount - 2)
                throw new InvalidOperationException(
                    $"Длина кода Прюфера для n = {vertexCount} должна быть равна {vertexCount - 2}, получено {pruferCode.Count}.");

            for (int i = 0; i < pruferCode.Count; i++)
            {
                if (pruferCode[i] < 1 || pruferCode[i] > vertexCount)
                    throw new ArgumentOutOfRangeException(
                        $"Элемент последовательности [{i + 1}] = {pruferCode[i]} выходит за пределы [1..{vertexCount}].");
            }
        }
    }
}