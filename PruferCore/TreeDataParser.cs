using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace PruferCore
{
    /// <summary>
    /// Вспомогательный класс для разбора строкового ввода пользователя и форматирования вывода.
    /// </summary>
    public class TreeDataParser
    {
        /// <summary>
        /// Разбирает строку вида "(1, 2); (2, 3); (3, 4)" или построчный список "1 2" в список рёбер.
        /// </summary>
        public List<Edge> ParseEdges(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new FormatException("Список рёбер не может быть пустым.");

            var edges = new List<Edge>();
            var matches = Regex.Matches(input, @"(\d+)\s*[-,;:\s]\s*(\d+)");

            if (matches.Count == 0)
                throw new FormatException("Не удалось распознать рёбра. Используйте формат: (1, 2); (2, 3)");

            foreach (Match match in matches)
            {
                int u = int.Parse(match.Groups[1].Value);
                int v = int.Parse(match.Groups[2].Value);
                var edge = new Edge(u, v);

                if (edges.Contains(edge))
                    throw new FormatException($"Обнаружено дублирующееся ребро {edge}.");

                edges.Add(edge);
            }

            return edges;
        }

        /// <summary>
        /// Разбирает строку последовательности Прюфера вида "2, 3, 4, 4" или "2 3 4 4".
        /// </summary>
        public List<int> ParsePruferSequence(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return new List<int>();

            var parts = input.Split(new[] { ' ', ',', ';', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var sequence = new List<int>(parts.Length);

            foreach (var part in parts)
            {
                if (!int.TryParse(part, out int num))
                    throw new FormatException($"Некорректный элемент последовательности: '{part}'. Ожидалось целое число.");
                sequence.Add(num);
            }

            return sequence;
        }

        public string FormatSequence(IEnumerable<int> sequence)
        {
            var list = sequence.ToList();
            return list.Count == 0 ? "Ø (пустая последовательность)" : $"({string.Join(", ", list)})";
        }

        public string FormatEdges(IEnumerable<Edge> edges)
        {
            return string.Join("; ", edges.Select(e => e.ToString()));
        }
    }
}