namespace pract14_2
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
            label1 = new Label();
            lstTasks = new ListBox();
            label2 = new Label();
            txtN = new TextBox();
            btnRun = new Button();
            btnClear = new Button();
            lstOutput = new ListBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 25);
            label1.Name = "label1";
            label1.Size = new Size(107, 15);
            label1.TabIndex = 0;
            label1.Text = "Выберите задание";
            // 
            // lstTasks
            // 
            lstTasks.FormattingEnabled = true;
            lstTasks.ItemHeight = 15;
            lstTasks.Items.AddRange(new object[] { "3. очередь 1..n", "4. Люди из файла", "5. Два файла" });
            lstTasks.Location = new Point(26, 59);
            lstTasks.Name = "lstTasks";
            lstTasks.Size = new Size(120, 64);
            lstTasks.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 157);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 7;
            label2.Text = "Введите n";
            // 
            // txtN
            // 
            txtN.Location = new Point(78, 157);
            txtN.Name = "txtN";
            txtN.Size = new Size(68, 23);
            txtN.TabIndex = 8;
            // 
            // btnRun
            // 
            btnRun.Location = new Point(12, 197);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(81, 23);
            btnRun.TabIndex = 9;
            btnRun.Text = "Выполнить";
            btnRun.UseVisualStyleBackColor = true;
            btnRun.Click += btnRun_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(112, 197);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(81, 23);
            btnClear.TabIndex = 10;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lstOutput
            // 
            lstOutput.FormattingEnabled = true;
            lstOutput.ItemHeight = 15;
            lstOutput.Location = new Point(78, 257);
            lstOutput.Name = "lstOutput";
            lstOutput.Size = new Size(152, 139);
            lstOutput.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 257);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 13;
            label3.Text = "Результат:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(291, 450);
            Controls.Add(label3);
            Controls.Add(lstOutput);
            Controls.Add(btnClear);
            Controls.Add(btnRun);
            Controls.Add(txtN);
            Controls.Add(label2);
            Controls.Add(lstTasks);
            Controls.Add(label1);
            Name = "Form1";
            Text = "задания 3-5";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lstTasks;
        private Label label2;
        private TextBox txtN;
        private Button btnRun;
        private Button btnClear;
        private ListBox lstOutput;
        private Label label3;
    }
}