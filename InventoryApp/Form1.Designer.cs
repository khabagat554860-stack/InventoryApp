namespace InventoryApp
{
    partial class Form1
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
            dataGridView1 = new DataGridView();
            ProductId = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            textBox1 = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            buttonCreate = new Button();
            textBoxQty = new TextBox();
            label5 = new Label();
            textBoxPrice = new TextBox();
            label4 = new Label();
            textBoxName = new TextBox();
            label3 = new Label();
            textBoxId = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ProductId, Column2, Column3, Column4 });
            dataGridView1.Location = new Point(474, 108);
            dataGridView1.Margin = new Padding(4, 5, 4, 5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(844, 571);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // ProductId
            // 
            ProductId.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            ProductId.DataPropertyName = "ProductId";
            ProductId.HeaderText = "Id";
            ProductId.MinimumWidth = 8;
            ProductId.Name = "ProductId";
            ProductId.Width = 64;
            // 
            // Column2
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.DataPropertyName = "ProductName";
            Column2.HeaderText = "Name";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            Column3.DataPropertyName = "Price";
            Column3.HeaderText = "Price";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            Column3.Width = 85;
            // 
            // Column4
            // 
            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            Column4.DataPropertyName = "StockQuantity";
            Column4.HeaderText = "Qty";
            Column4.MinimumWidth = 8;
            Column4.Name = "Column4";
            Column4.Width = 77;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(957, 51);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(361, 31);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(819, 54);
            label1.Name = "label1";
            label1.Size = new Size(118, 25);
            label1.TabIndex = 2;
            label1.Text = "Search (Read)";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonDelete);
            groupBox1.Controls.Add(buttonUpdate);
            groupBox1.Controls.Add(buttonCreate);
            groupBox1.Controls.Add(textBoxQty);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBoxPrice);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBoxName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBoxId);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(25, 108);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(424, 560);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Product Information";
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(19, 503);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(383, 34);
            buttonDelete.TabIndex = 10;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(19, 457);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(383, 34);
            buttonUpdate.TabIndex = 9;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(19, 411);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(383, 34);
            buttonCreate.TabIndex = 8;
            buttonCreate.Text = "Create";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // textBoxQty
            // 
            textBoxQty.Location = new Point(19, 361);
            textBoxQty.Name = "textBoxQty";
            textBoxQty.Size = new Size(383, 31);
            textBoxQty.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 323);
            label5.Name = "label5";
            label5.Size = new Size(41, 25);
            label5.TabIndex = 6;
            label5.Text = "Qty";
            // 
            // textBoxPrice
            // 
            textBoxPrice.Location = new Point(19, 266);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(383, 31);
            textBoxPrice.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 228);
            label4.Name = "label4";
            label4.Size = new Size(49, 25);
            label4.TabIndex = 4;
            label4.Text = "Price";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(19, 174);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(383, 31);
            textBoxName.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 136);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 2;
            label3.Text = "Name";
            // 
            // textBoxId
            // 
            textBoxId.Location = new Point(19, 82);
            textBoxId.Name = "textBoxId";
            textBoxId.ReadOnly = true;
            textBoxId.Size = new Size(383, 31);
            textBoxId.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 44);
            label2.Name = "label2";
            label2.Size = new Size(28, 25);
            label2.TabIndex = 0;
            label2.Text = "Id";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1344, 712);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(dataGridView1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Product Management System";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox textBox1;
        private Label label1;
        private GroupBox groupBox1;
        private Button buttonDelete;
        private Button buttonUpdate;
        private Button buttonCreate;
        private TextBox textBoxQty;
        private Label label5;
        private TextBox textBoxPrice;
        private Label label4;
        private TextBox textBoxName;
        private Label label3;
        private TextBox textBoxId;
        private Label label2;
        private DataGridViewTextBoxColumn ProductId;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
    }
}
