using PruferCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PruferWinForms
{
    public partial class Form1 : Form
    {
        private readonly PruferCodec _codec;
        private readonly TreeDataParser _parser;
        private readonly TreeReportFileWriter _reportWriter;
        private LabeledTree _currentTree;

        public Form1()
        {
            InitializeComponent();
            _codec = new PruferCodec();
            _parser = new TreeDataParser();
            _reportWriter = new TreeReportFileWriter("current_operation.txt");
            LoadSample();
        }

        private void LoadSample()
        {
            numVertices.Value = 6;
            txtEdgesInput.Text = "(1, 2); (2, 3); (3, 4); (4, 5); (4, 6)";
            txtCodeInput.Text = "2, 3, 4, 4";
            btnEncode_Click(this, EventArgs.Empty);
        }

        private void btnSample_Click(object sender, EventArgs e)
        {
            LoadSample();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEdgesInput.Clear();
            txtCodeOutput.Clear();
            txtCodeInput.Clear();
            txtEdgesOutput.Clear();
            lstProtocol.Items.Clear();
            _currentTree = null;
            canvasPanel.Invalidate();
        }

        private void ShowProtocol(IEnumerable<string> protocol)
        {
            lstProtocol.Items.Clear();
            if (protocol != null)
            {
                foreach (string line in protocol)
                {
                    lstProtocol.Items.Add(line);
                }
            }

            lstProtocol.Items.Add($"Результат записан в файл: {_reportWriter.FullFilePath}");
        }

        private void btnEncode_Click(object sender, EventArgs e)
        {
            try
            {
                int n = (int)numVertices.Value;
                List<Edge> edges = _parser.ParseEdges(txtEdgesInput.Text);
                LabeledTree tree = new LabeledTree(n, edges);
                _reportWriter.WriteTreeCreation(tree);

                List<int> code = _codec.Encode(tree, out List<string> protocol);

                txtCodeOutput.Text = _parser.FormatSequence(code);
                _currentTree = tree;
                _reportWriter.WriteEncoding(tree, code, protocol);
                ShowProtocol(protocol);
                canvasPanel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDecode_Click(object sender, EventArgs e)
        {
            try
            {
                int n = (int)numVertices.Value;
                List<int> sequence = _parser.ParsePruferSequence(txtCodeInput.Text);

                LabeledTree tree = _codec.Decode(n, sequence, out List<string> protocol);

                txtEdgesOutput.Text = _parser.FormatEdges(tree.Edges);
                _currentTree = tree;
                _reportWriter.WriteDecoding(n, sequence, tree, protocol);
                ShowProtocol(protocol);
                canvasPanel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "1. Выберите количество вершин n >= 2.\n" +
                "2. Во вкладке «Кодирование» введите n - 1 ребро связного ациклического графа, например: (1, 2); (2, 3); (3, 4).\n" +
                "3. Во вкладке «Декодирование» введите последовательность Прюфера из n - 2 чисел от 1 до n.",
                "Помощь",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Курсовой проект по дисциплине «Программирование на платформе .NET Framework».\n" +
                "Тема: Кодирование и декодирование деревьев с помощью последовательностей Прюфера.\n" +
                "Выполнил: студент гр. бИЦ-251 Гусев С.А.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void canvasPanel_Resize(object sender, EventArgs e)
        {
            canvasPanel.Invalidate();
        }

        private void canvasPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_currentTree == null)
            {
                g.DrawString(
                    "Выполните кодирование или декодирование для отображения дерева",
                    this.Font,
                    Brushes.Gray,
                    new PointF(20, 20));
                return;
            }

            int n = _currentTree.VertexCount;
            float cx = canvasPanel.Width / 2f;
            float cy = canvasPanel.Height / 2f;
            float radius = Math.Min(cx, cy) - 45f;
            if (radius < 30f) radius = 30f;

            PointF[] coords = new PointF[n + 1];
            for (int i = 1; i <= n; i++)
            {
                double angle = -Math.PI / 2 + 2 * Math.PI * (i - 1) / n;
                coords[i] = new PointF(
                    cx + (float)(radius * Math.Cos(angle)),
                    cy + (float)(radius * Math.Sin(angle)));
            }

            using (Pen edgePen = new Pen(Color.SteelBlue, 2.2f))
            {
                foreach (Edge edge in _currentTree.Edges)
                {
                    g.DrawLine(edgePen, coords[edge.U], coords[edge.V]);
                }
            }

            float nodeR = 16f;
            using (SolidBrush nodeBrush = new SolidBrush(Color.FromArgb(45, 110, 185)))
            using (Pen borderPen = new Pen(Color.White, 2f))
            using (Font nodeFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                for (int i = 1; i <= n; i++)
                {
                    RectangleF rect = new RectangleF(coords[i].X - nodeR, coords[i].Y - nodeR, nodeR * 2, nodeR * 2);
                    g.FillEllipse(nodeBrush, rect);
                    g.DrawEllipse(borderPen, rect);
                    g.DrawString(i.ToString(), nodeFont, Brushes.White, rect, sf);
                }
            }
        }
    }
}