namespace Wordle_Game
{
    partial class Wordle_Game
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dataGridViewGame = new DataGridView();
            Col1 = new DataGridViewTextBoxColumn();
            Col2 = new DataGridViewTextBoxColumn();
            Col3 = new DataGridViewTextBoxColumn();
            Col4 = new DataGridViewTextBoxColumn();
            Col5 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGame).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewGame
            // 
            dataGridViewGame.AllowUserToAddRows = false;
            dataGridViewGame.AllowUserToDeleteRows = false;
            dataGridViewGame.AllowUserToResizeColumns = false;
            dataGridViewGame.AllowUserToResizeRows = false;
            dataGridViewGame.BackgroundColor = SystemColors.Window;
            dataGridViewGame.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGame.ColumnHeadersVisible = false;
            dataGridViewGame.Columns.AddRange(new DataGridViewColumn[] { Col1, Col2, Col3, Col4, Col5 });
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridViewGame.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewGame.Location = new Point(63, 45);
            dataGridViewGame.MultiSelect = false;
            dataGridViewGame.Name = "dataGridViewGame";
            dataGridViewGame.ReadOnly = true;
            dataGridViewGame.RowHeadersVisible = false;
            dataGridViewGame.ScrollBars = ScrollBars.None;
            dataGridViewGame.Size = new Size(399, 422);
            dataGridViewGame.TabIndex = 0;
            dataGridViewGame.TabStop = false;
            // 
            // Col1
            // 
            Col1.HeaderText = "";
            Col1.Name = "Col1";
            Col1.ReadOnly = true;
            Col1.Resizable = DataGridViewTriState.False;
            Col1.SortMode = DataGridViewColumnSortMode.NotSortable;
            Col1.Width = 56;
            // 
            // Col2
            // 
            Col2.HeaderText = "";
            Col2.Name = "Col2";
            Col2.ReadOnly = true;
            Col2.Resizable = DataGridViewTriState.False;
            Col2.SortMode = DataGridViewColumnSortMode.NotSortable;
            Col2.Width = 56;
            // 
            // Col3
            // 
            Col3.HeaderText = "";
            Col3.Name = "Col3";
            Col3.ReadOnly = true;
            Col3.Resizable = DataGridViewTriState.False;
            Col3.SortMode = DataGridViewColumnSortMode.NotSortable;
            Col3.Width = 56;
            // 
            // Col4
            // 
            Col4.HeaderText = "";
            Col4.Name = "Col4";
            Col4.ReadOnly = true;
            Col4.Resizable = DataGridViewTriState.False;
            Col4.SortMode = DataGridViewColumnSortMode.NotSortable;
            Col4.Width = 56;
            // 
            // Col5
            // 
            Col5.HeaderText = "";
            Col5.Name = "Col5";
            Col5.ReadOnly = true;
            Col5.Resizable = DataGridViewTriState.False;
            Col5.SortMode = DataGridViewColumnSortMode.NotSortable;
            Col5.Width = 56;
            // 
            // Wordle_Game
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(559, 621);
            Controls.Add(dataGridViewGame);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Wordle_Game";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Wordle_Game";
            Load += Form1_Load;
            KeyPress += Wordle_Game_KeyPress;
            ((System.ComponentModel.ISupportInitialize)dataGridViewGame).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewGame;
        private DataGridViewTextBoxColumn Col1;
        private DataGridViewTextBoxColumn Col2;
        private DataGridViewTextBoxColumn Col3;
        private DataGridViewTextBoxColumn Col4;
        private DataGridViewTextBoxColumn Col5;
    }
}
