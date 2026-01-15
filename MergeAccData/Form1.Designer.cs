namespace MergeAccData
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtInput = new System.Windows.Forms.RichTextBox();
            this.btnMergeSave = new System.Windows.Forms.Button();
            this.txtInputTwo = new System.Windows.Forms.RichTextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtInput
            // 
            this.txtInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInput.Location = new System.Drawing.Point(3, 42);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(514, 603);
            this.txtInput.TabIndex = 0;
            this.txtInput.Text = "";
            // 
            // btnMergeSave
            // 
            this.btnMergeSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMergeSave.Location = new System.Drawing.Point(3, 651);
            this.btnMergeSave.Name = "btnMergeSave";
            this.btnMergeSave.Size = new System.Drawing.Size(514, 37);
            this.btnMergeSave.TabIndex = 1;
            this.btnMergeSave.Text = "MERGE AND SAVE";
            this.btnMergeSave.UseVisualStyleBackColor = true;
            this.btnMergeSave.Click += new System.EventHandler(this.btnMergeAndSave_Click);
            // 
            // txtInputTwo
            // 
            this.txtInputTwo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInputTwo.Location = new System.Drawing.Point(523, 42);
            this.txtInputTwo.Name = "txtInputTwo";
            this.txtInputTwo.Size = new System.Drawing.Size(515, 603);
            this.txtInputTwo.TabIndex = 2;
            this.txtInputTwo.Text = "";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnMergeSave, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtInput, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtInputTwo, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.066155F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 93.93385F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1041, 691);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(514, 39);
            this.label1.TabIndex = 3;
            this.label1.Text = "Copy the list of delivered accounts from your order page, from the first to the l" + "ast line, and paste it into this field. (Click  \"View Delivery Account Informati" + "on\" Button in Order Page)";
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(523, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(515, 39);
            this.label2.TabIndex = 4;
            this.label2.Text = "Open the file containing your cookie and token information (which we provided as " + "a separate text file) with Notepad, copy all its contents completely, and paste " + "it here.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1041, 691);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form1";
            this.Text = "MERGE ACC DATA";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

        private System.Windows.Forms.RichTextBox txtInputTwo;

        private System.Windows.Forms.RichTextBox txtInput;
        private System.Windows.Forms.Button btnMergeSave;

        #endregion
    }
}