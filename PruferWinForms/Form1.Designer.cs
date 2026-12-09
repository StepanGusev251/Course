using System;
using System.Drawing;
using System.Windows.Forms;

namespace PruferWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel topPanel;
        private Label lblN;
        private NumericUpDown numVertices;
        private Button btnSample;
        private Button btnClear;
        private Button btnHelp;
        private Button btnAbout;

        private Panel leftPanel;
        private TabControl tabControl1;
        private TabPage tabEncode;
        private Label lblEdgesIn;
        private TextBox txtEdgesInput;
        private Button btnEncode;
        private Label lblCodeOut;
        private TextBox txtCodeOutput;

        private TabPage tabDecode;
        private Label lblCodeIn;
        private TextBox txtCodeInput;
        private Button btnDecode;
        private Label lblEdgesOut;
        private TextBox txtEdgesOutput;

        private Label lblLog;
        private ListBox lstProtocol;

        private GroupBox rightGroup;
        private Panel canvasPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.topPanel = new System.Windows.Forms.Panel();
            this.lblN = new System.Windows.Forms.Label();
            this.numVertices = new System.Windows.Forms.NumericUpDown();
            this.btnSample = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnAbout = new System.Windows.Forms.Button();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.lstProtocol = new System.Windows.Forms.ListBox();
            this.lblLog = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabEncode = new System.Windows.Forms.TabPage();
            this.lblEdgesIn = new System.Windows.Forms.Label();
            this.txtEdgesInput = new System.Windows.Forms.TextBox();
            this.btnEncode = new System.Windows.Forms.Button();
            this.lblCodeOut = new System.Windows.Forms.Label();
            this.txtCodeOutput = new System.Windows.Forms.TextBox();
            this.tabDecode = new System.Windows.Forms.TabPage();
            this.lblCodeIn = new System.Windows.Forms.Label();
            this.txtCodeInput = new System.Windows.Forms.TextBox();
            this.btnDecode = new System.Windows.Forms.Button();
            this.lblEdgesOut = new System.Windows.Forms.Label();
            this.txtEdgesOutput = new System.Windows.Forms.TextBox();
            this.rightGroup = new System.Windows.Forms.GroupBox();
            this.canvasPanel = new System.Windows.Forms.Panel();
            this.topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numVertices)).BeginInit();
            this.leftPanel.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabEncode.SuspendLayout();
            this.tabDecode.SuspendLayout();
            this.rightGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.Controls.Add(this.lblN);
            this.topPanel.Controls.Add(this.numVertices);
            this.topPanel.Controls.Add(this.btnSample);
            this.topPanel.Controls.Add(this.btnClear);
            this.topPanel.Controls.Add(this.btnHelp);
            this.topPanel.Controls.Add(this.btnAbout);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Padding = new System.Windows.Forms.Padding(10);
            this.topPanel.Size = new System.Drawing.Size(980, 50);
            this.topPanel.TabIndex = 2;
            // 
            // lblN
            // 
            this.lblN.AutoSize = true;
            this.lblN.Location = new System.Drawing.Point(12, 16);
            this.lblN.Name = "lblN";
            this.lblN.Size = new System.Drawing.Size(219, 25);
            this.lblN.TabIndex = 0;
            this.lblN.Text = "Количество вершин (n):";
            // 
            // numVertices
            // 
            this.numVertices.Location = new System.Drawing.Point(175, 13);
            this.numVertices.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numVertices.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numVertices.Name = "numVertices";
            this.numVertices.Size = new System.Drawing.Size(70, 33);
            this.numVertices.TabIndex = 1;
            this.numVertices.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // btnSample
            // 
            this.btnSample.Location = new System.Drawing.Point(265, 11);
            this.btnSample.Name = "btnSample";
            this.btnSample.Size = new System.Drawing.Size(155, 28);
            this.btnSample.TabIndex = 2;
            this.btnSample.Text = "Контрольный пример";
            this.btnSample.Click += new System.EventHandler(this.btnSample_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(430, 11);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 28);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Очистить";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnHelp
            // 
            this.btnHelp.Location = new System.Drawing.Point(745, 11);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(95, 28);
            this.btnHelp.TabIndex = 4;
            this.btnHelp.Text = "Помощь";
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.Location = new System.Drawing.Point(848, 11);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(110, 28);
            this.btnAbout.TabIndex = 5;
            this.btnAbout.Text = "О программе";
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // leftPanel
            // 
            this.leftPanel.Controls.Add(this.lstProtocol);
            this.leftPanel.Controls.Add(this.lblLog);
            this.leftPanel.Controls.Add(this.tabControl1);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Location = new System.Drawing.Point(0, 50);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Padding = new System.Windows.Forms.Padding(10);
            this.leftPanel.Size = new System.Drawing.Size(470, 590);
            this.leftPanel.TabIndex = 1;
            // 
            // lstProtocol
            // 
            this.lstProtocol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstProtocol.HorizontalScrollbar = true;
            this.lstProtocol.ItemHeight = 25;
            this.lstProtocol.Location = new System.Drawing.Point(10, 325);
            this.lstProtocol.Name = "lstProtocol";
            this.lstProtocol.Size = new System.Drawing.Size(450, 255);
            this.lstProtocol.TabIndex = 0;
            // 
            // lblLog
            // 
            this.lblLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLog.Location = new System.Drawing.Point(10, 300);
            this.lblLog.Name = "lblLog";
            this.lblLog.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblLog.Size = new System.Drawing.Size(450, 25);
            this.lblLog.TabIndex = 1;
            this.lblLog.Text = "Пошаговый протокол выполнения:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabEncode);
            this.tabControl1.Controls.Add(this.tabDecode);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl1.Location = new System.Drawing.Point(10, 10);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(450, 290);
            this.tabControl1.TabIndex = 2;
            // 
            // tabEncode
            // 
            this.tabEncode.Controls.Add(this.lblEdgesIn);
            this.tabEncode.Controls.Add(this.txtEdgesInput);
            this.tabEncode.Controls.Add(this.btnEncode);
            this.tabEncode.Controls.Add(this.lblCodeOut);
            this.tabEncode.Controls.Add(this.txtCodeOutput);
            this.tabEncode.Location = new System.Drawing.Point(4, 34);
            this.tabEncode.Name = "tabEncode";
            this.tabEncode.Size = new System.Drawing.Size(442, 252);
            this.tabEncode.TabIndex = 0;
            this.tabEncode.Text = "Кодирование";
            // 
            // lblEdgesIn
            // 
            this.lblEdgesIn.AutoSize = true;
            this.lblEdgesIn.Location = new System.Drawing.Point(10, 12);
            this.lblEdgesIn.Name = "lblEdgesIn";
            this.lblEdgesIn.Size = new System.Drawing.Size(390, 25);
            this.lblEdgesIn.TabIndex = 0;
            this.lblEdgesIn.Text = "Рёбра дерева (например: (1, 2); (2, 3); (3, 4)):";
            // 
            // txtEdgesInput
            // 
            this.txtEdgesInput.Location = new System.Drawing.Point(10, 35);
            this.txtEdgesInput.Multiline = true;
            this.txtEdgesInput.Name = "txtEdgesInput";
            this.txtEdgesInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEdgesInput.Size = new System.Drawing.Size(425, 75);
            this.txtEdgesInput.TabIndex = 1;
            // 
            // btnEncode
            // 
            this.btnEncode.Location = new System.Drawing.Point(10, 120);
            this.btnEncode.Name = "btnEncode";
            this.btnEncode.Size = new System.Drawing.Size(215, 32);
            this.btnEncode.TabIndex = 2;
            this.btnEncode.Text = "Закодировать в код Прюфера";
            this.btnEncode.Click += new System.EventHandler(this.btnEncode_Click);
            // 
            // lblCodeOut
            // 
            this.lblCodeOut.AutoSize = true;
            this.lblCodeOut.Location = new System.Drawing.Point(10, 165);
            this.lblCodeOut.Name = "lblCodeOut";
            this.lblCodeOut.Size = new System.Drawing.Size(403, 25);
            this.lblCodeOut.TabIndex = 3;
            this.lblCodeOut.Text = "Последовательность Прюфера (длины n - 2):";
            // 
            // txtCodeOutput
            // 
            this.txtCodeOutput.BackColor = System.Drawing.Color.White;
            this.txtCodeOutput.Location = new System.Drawing.Point(10, 188);
            this.txtCodeOutput.Name = "txtCodeOutput";
            this.txtCodeOutput.ReadOnly = true;
            this.txtCodeOutput.Size = new System.Drawing.Size(425, 33);
            this.txtCodeOutput.TabIndex = 4;
            // 
            // tabDecode
            // 
            this.tabDecode.Controls.Add(this.lblCodeIn);
            this.tabDecode.Controls.Add(this.txtCodeInput);
            this.tabDecode.Controls.Add(this.btnDecode);
            this.tabDecode.Controls.Add(this.lblEdgesOut);
            this.tabDecode.Controls.Add(this.txtEdgesOutput);
            this.tabDecode.Location = new System.Drawing.Point(4, 29);
            this.tabDecode.Name = "tabDecode";
            this.tabDecode.Size = new System.Drawing.Size(442, 257);
            this.tabDecode.TabIndex = 1;
            this.tabDecode.Text = "Декодирование";
            // 
            // lblCodeIn
            // 
            this.lblCodeIn.AutoSize = true;
            this.lblCodeIn.Location = new System.Drawing.Point(10, 12);
            this.lblCodeIn.Name = "lblCodeIn";
            this.lblCodeIn.Size = new System.Drawing.Size(536, 25);
            this.lblCodeIn.TabIndex = 0;
            this.lblCodeIn.Text = "Последовательность Прюфера (через запятую или пробел):";
            // 
            // txtCodeInput
            // 
            this.txtCodeInput.Location = new System.Drawing.Point(10, 35);
            this.txtCodeInput.Name = "txtCodeInput";
            this.txtCodeInput.Size = new System.Drawing.Size(425, 33);
            this.txtCodeInput.TabIndex = 1;
            // 
            // btnDecode
            // 
            this.btnDecode.Location = new System.Drawing.Point(10, 72);
            this.btnDecode.Name = "btnDecode";
            this.btnDecode.Size = new System.Drawing.Size(215, 32);
            this.btnDecode.TabIndex = 2;
            this.btnDecode.Text = "Восстановить дерево";
            this.btnDecode.Click += new System.EventHandler(this.btnDecode_Click);
            // 
            // lblEdgesOut
            // 
            this.lblEdgesOut.AutoSize = true;
            this.lblEdgesOut.Location = new System.Drawing.Point(10, 120);
            this.lblEdgesOut.Name = "lblEdgesOut";
            this.lblEdgesOut.Size = new System.Drawing.Size(295, 25);
            this.lblEdgesOut.TabIndex = 3;
            this.lblEdgesOut.Text = "Восстановленные рёбра дерева:";
            // 
            // txtEdgesOutput
            // 
            this.txtEdgesOutput.BackColor = System.Drawing.Color.White;
            this.txtEdgesOutput.Location = new System.Drawing.Point(10, 143);
            this.txtEdgesOutput.Multiline = true;
            this.txtEdgesOutput.Name = "txtEdgesOutput";
            this.txtEdgesOutput.ReadOnly = true;
            this.txtEdgesOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEdgesOutput.Size = new System.Drawing.Size(425, 85);
            this.txtEdgesOutput.TabIndex = 4;
            // 
            // rightGroup
            // 
            this.rightGroup.Controls.Add(this.canvasPanel);
            this.rightGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightGroup.Location = new System.Drawing.Point(470, 50);
            this.rightGroup.Name = "rightGroup";
            this.rightGroup.Padding = new System.Windows.Forms.Padding(10);
            this.rightGroup.Size = new System.Drawing.Size(510, 590);
            this.rightGroup.TabIndex = 0;
            this.rightGroup.TabStop = false;
            this.rightGroup.Text = "Визуализация дерева";
            // 
            // canvasPanel
            // 
            this.canvasPanel.BackColor = System.Drawing.Color.White;
            this.canvasPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.canvasPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasPanel.Location = new System.Drawing.Point(10, 36);
            this.canvasPanel.Name = "canvasPanel";
            this.canvasPanel.Size = new System.Drawing.Size(490, 544);
            this.canvasPanel.TabIndex = 0;
            this.canvasPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.canvasPanel_Paint);
            this.canvasPanel.Resize += new System.EventHandler(this.canvasPanel_Resize);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(980, 640);
            this.Controls.Add(this.rightGroup);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.topPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Кодирование и декодирование деревьев (Код Прюфера)";
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numVertices)).EndInit();
            this.leftPanel.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabEncode.ResumeLayout(false);
            this.tabEncode.PerformLayout();
            this.tabDecode.ResumeLayout(false);
            this.tabDecode.PerformLayout();
            this.rightGroup.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}