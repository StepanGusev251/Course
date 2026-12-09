using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace PruferCore
{
    public class TreeReportFileWriter
    {
        private readonly string _filePath;

        public TreeReportFileWriter(string filePath = "last_operation.txt")
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));

            _filePath = filePath;
        }

        public string FilePath => _filePath;

        public string FullFilePath => Path.GetFullPath(_filePath);

        public void WriteTreeCreation(LabeledTree tree)
        {
            if (tree == null)
                throw new ArgumentNullException(nameof(tree));

            var sb = new StringBuilder();
            AppendHeader(sb, "Создание / загрузка дерева");
            AppendTreeDetails(sb, tree);

            File.WriteAllText(_filePath, sb.ToString(), Encoding.UTF8);
        }

        public void WriteEncoding(LabeledTree tree, IEnumerable<int> pruferCode, IEnumerable<string> protocol)
        {
            if (tree == null)
                throw new ArgumentNullException(nameof(tree));

            var codeList = pruferCode?.ToList() ?? new List<int>();
            var protocolList = protocol?.ToList() ?? new List<string>();

            var sb = new StringBuilder();
            AppendHeader(sb, "Кодирование дерева в код Прюфера");
            AppendTreeDetails(sb, tree);

            sb.AppendLine("Пошаговый протокол кодирования:");
            if (protocolList.Count == 0)
            {
                sb.AppendLine("  (протокол не сформирован)");
            }
            else
            {
                for (int i = 0; i < protocolList.Count; i++)
                    sb.AppendLine($"  {i + 1}. {protocolList[i]}");
            }

            sb.AppendLine();
            sb.AppendLine("Результат (код Прюфера):");
            sb.AppendLine("  " + (codeList.Count > 0 ? string.Join(", ", codeList) : "[]"));

            File.WriteAllText(_filePath, sb.ToString(), Encoding.UTF8);
        }

        public void WriteDecoding(int vertexCount, IEnumerable<int> pruferCode, LabeledTree decodedTree, IEnumerable<string> protocol)
        {
            if (decodedTree == null)
                throw new ArgumentNullException(nameof(decodedTree));

            var codeList = pruferCode?.ToList() ?? new List<int>();
            var protocolList = protocol?.ToList() ?? new List<string>();

            var sb = new StringBuilder();
            AppendHeader(sb, "Декодирование кода Прюфера в дерево");
            sb.AppendLine($"Входное число вершин n: {vertexCount}");
            sb.AppendLine("Входной код Прюфера: " + (codeList.Count > 0 ? string.Join(", ", codeList) : "[]"));
            sb.AppendLine();

            sb.AppendLine("Пошаговый протокол декодирования:");
            if (protocolList.Count == 0)
            {
                sb.AppendLine("  (протокол не сформирован)");
            }
            else
            {
                for (int i = 0; i < protocolList.Count; i++)
                    sb.AppendLine($"  {i + 1}. {protocolList[i]}");
            }

            sb.AppendLine();
            sb.AppendLine("Восстановленное дерево:");
            AppendTreeDetails(sb, decodedTree);

            File.WriteAllText(_filePath, sb.ToString(), Encoding.UTF8);
        }

        private void AppendHeader(StringBuilder sb, string operationTitle)
        {
            sb.AppendLine("");
            sb.AppendLine($"Операция: {operationTitle}");
            sb.AppendLine($"Время:    {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Файл:     {FullFilePath}");
            sb.AppendLine("");
            sb.AppendLine();
        }

        private static void AppendTreeDetails(StringBuilder sb, LabeledTree tree)
        {
            sb.AppendLine($"Количество вершин (n): {tree.VertexCount}");
            sb.AppendLine($"Количество рёбер (m):  {tree.Edges.Count}");

            string edgesText = tree.Edges.Count > 0
                ? string.Join("; ", tree.Edges.Select(e => e.ToString()))
                : "нет";
            sb.AppendLine($"Рёбра дерева:          {edgesText}");

            int[] degrees = tree.GetDegrees();
            var adj = tree.BuildAdjacencyList();

            sb.AppendLine("Вершины, степени и смежность:");
            for (int v = 1; v <= tree.VertexCount; v++)
            {
                int deg = (v < degrees.Length) ? degrees[v] : 0;
                string neighbors = adj.TryGetValue(v, out var list) && list.Count > 0
                    ? string.Join(", ", list)
                    : "нет";
                sb.AppendLine($"  Вершина {v}: степень = {deg}, смежные вершины = [{neighbors}]");
            }
            sb.AppendLine();
        }
    }
}