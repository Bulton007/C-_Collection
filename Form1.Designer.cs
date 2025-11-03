
namespace Array_Linklisted_Stack_Queue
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_array_view = new System.Windows.Forms.Button();
            this.tresult_array = new System.Windows.Forms.TextBox();
            this.tcolumns = new System.Windows.Forms.TextBox();
            this.trow = new System.Windows.Forms.TextBox();
            this.cboarray = new System.Windows.Forms.ComboBox();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btn_process_stack = new System.Windows.Forms.Button();
            this.tresult_stack = new System.Windows.Forms.TextBox();
            this.t_input_stack = new System.Windows.Forms.TextBox();
            this.cbo_stack = new System.Windows.Forms.ComboBox();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btn_add = new System.Windows.Forms.Button();
            this.tresult_queue = new System.Windows.Forms.TextBox();
            this.t_items_queue = new System.Windows.Forms.TextBox();
            this.cbo_queue = new System.Windows.Forms.ComboBox();
            this.btn_process = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(932, 523);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.btn_array_view);
            this.tabPage1.Controls.Add(this.tresult_array);
            this.tabPage1.Controls.Add(this.tcolumns);
            this.tabPage1.Controls.Add(this.trow);
            this.tabPage1.Controls.Add(this.cboarray);
            this.tabPage1.Controls.Add(this.tabControl2);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(924, 490);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Array";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(68, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Columns : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(68, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Row : ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(66, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Array : ";
            // 
            // btn_array_view
            // 
            this.btn_array_view.Location = new System.Drawing.Point(72, 286);
            this.btn_array_view.Name = "btn_array_view";
            this.btn_array_view.Size = new System.Drawing.Size(262, 108);
            this.btn_array_view.TabIndex = 5;
            this.btn_array_view.Text = "View";
            this.btn_array_view.UseVisualStyleBackColor = true;
            this.btn_array_view.Click += new System.EventHandler(this.btn_array_view_Click);
            // 
            // tresult_array
            // 
            this.tresult_array.Location = new System.Drawing.Point(380, 73);
            this.tresult_array.Multiline = true;
            this.tresult_array.Name = "tresult_array";
            this.tresult_array.Size = new System.Drawing.Size(521, 319);
            this.tresult_array.TabIndex = 4;
            // 
            // tcolumns
            // 
            this.tcolumns.Location = new System.Drawing.Point(156, 191);
            this.tcolumns.Name = "tcolumns";
            this.tcolumns.Size = new System.Drawing.Size(192, 26);
            this.tcolumns.TabIndex = 3;
            // 
            // trow
            // 
            this.trow.Location = new System.Drawing.Point(156, 126);
            this.trow.Name = "trow";
            this.trow.Size = new System.Drawing.Size(192, 26);
            this.trow.TabIndex = 2;
            // 
            // cboarray
            // 
            this.cboarray.FormattingEnabled = true;
            this.cboarray.Location = new System.Drawing.Point(156, 74);
            this.cboarray.Name = "cboarray";
            this.cboarray.Size = new System.Drawing.Size(193, 28);
            this.cboarray.TabIndex = 1;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage3);
            this.tabControl2.Controls.Add(this.tabPage4);
            this.tabControl2.Location = new System.Drawing.Point(107, 0);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(8, 8);
            this.tabControl2.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(0, 0);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "tabPage3";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.Location = new System.Drawing.Point(4, 29);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(0, 0);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "tabPage4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.textBox1);
            this.tabPage2.Controls.Add(this.textBox2);
            this.tabPage2.Controls.Add(this.textBox3);
            this.tabPage2.Controls.Add(this.comboBox1);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(924, 490);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Linklisted";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(47, 209);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 20);
            this.label4.TabIndex = 16;
            this.label4.Text = "Columns : ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(47, 141);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 20);
            this.label5.TabIndex = 15;
            this.label5.Text = "Row : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(45, 88);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "Array : ";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(51, 298);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(262, 108);
            this.button1.TabIndex = 13;
            this.button1.Text = "View";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(359, 85);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(521, 319);
            this.textBox1.TabIndex = 12;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(135, 203);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(192, 26);
            this.textBox2.TabIndex = 11;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(135, 138);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(192, 26);
            this.textBox3.TabIndex = 10;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(135, 86);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(193, 28);
            this.comboBox1.TabIndex = 9;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.label7);
            this.tabPage5.Controls.Add(this.label10);
            this.tabPage5.Controls.Add(this.btn_process_stack);
            this.tabPage5.Controls.Add(this.tresult_stack);
            this.tabPage5.Controls.Add(this.t_input_stack);
            this.tabPage5.Controls.Add(this.cbo_stack);
            this.tabPage5.Location = new System.Drawing.Point(4, 29);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(924, 490);
            this.tabPage5.TabIndex = 2;
            this.tabPage5.Text = "Stack";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 142);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(92, 20);
            this.label7.TabIndex = 21;
            this.label7.Text = "Input Task :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(45, 89);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(62, 20);
            this.label10.TabIndex = 20;
            this.label10.Text = "Stack : ";
            // 
            // btn_process_stack
            // 
            this.btn_process_stack.Location = new System.Drawing.Point(49, 223);
            this.btn_process_stack.Name = "btn_process_stack";
            this.btn_process_stack.Size = new System.Drawing.Size(279, 182);
            this.btn_process_stack.TabIndex = 19;
            this.btn_process_stack.Text = "Process";
            this.btn_process_stack.UseVisualStyleBackColor = true;
            this.btn_process_stack.Click += new System.EventHandler(this.btn_process_stack_Click);
            // 
            // tresult_stack
            // 
            this.tresult_stack.Location = new System.Drawing.Point(359, 86);
            this.tresult_stack.Multiline = true;
            this.tresult_stack.Name = "tresult_stack";
            this.tresult_stack.Size = new System.Drawing.Size(521, 319);
            this.tresult_stack.TabIndex = 18;
            // 
            // t_input_stack
            // 
            this.t_input_stack.Location = new System.Drawing.Point(135, 139);
            this.t_input_stack.Name = "t_input_stack";
            this.t_input_stack.Size = new System.Drawing.Size(192, 26);
            this.t_input_stack.TabIndex = 17;
            // 
            // cbo_stack
            // 
            this.cbo_stack.FormattingEnabled = true;
            this.cbo_stack.Location = new System.Drawing.Point(135, 87);
            this.cbo_stack.Name = "cbo_stack";
            this.cbo_stack.Size = new System.Drawing.Size(193, 28);
            this.cbo_stack.TabIndex = 16;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.btn_process);
            this.tabPage6.Controls.Add(this.label8);
            this.tabPage6.Controls.Add(this.label9);
            this.tabPage6.Controls.Add(this.btn_add);
            this.tabPage6.Controls.Add(this.tresult_queue);
            this.tabPage6.Controls.Add(this.t_items_queue);
            this.tabPage6.Controls.Add(this.cbo_queue);
            this.tabPage6.Location = new System.Drawing.Point(4, 29);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(924, 490);
            this.tabPage6.TabIndex = 3;
            this.tabPage6.Text = "Queue";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(47, 141);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 20);
            this.label8.TabIndex = 15;
            this.label8.Text = "Input : ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(45, 88);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(69, 20);
            this.label9.TabIndex = 14;
            this.label9.Text = "Queue : ";
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(49, 222);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(279, 72);
            this.btn_add.TabIndex = 13;
            this.btn_add.Text = "Add";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_queue_view_Click);
            // 
            // tresult_queue
            // 
            this.tresult_queue.Location = new System.Drawing.Point(359, 85);
            this.tresult_queue.Multiline = true;
            this.tresult_queue.Name = "tresult_queue";
            this.tresult_queue.Size = new System.Drawing.Size(521, 319);
            this.tresult_queue.TabIndex = 12;
            // 
            // t_items_queue
            // 
            this.t_items_queue.Location = new System.Drawing.Point(135, 138);
            this.t_items_queue.Name = "t_items_queue";
            this.t_items_queue.Size = new System.Drawing.Size(192, 26);
            this.t_items_queue.TabIndex = 10;
            // 
            // cbo_queue
            // 
            this.cbo_queue.FormattingEnabled = true;
            this.cbo_queue.Location = new System.Drawing.Point(135, 86);
            this.cbo_queue.Name = "cbo_queue";
            this.cbo_queue.Size = new System.Drawing.Size(193, 28);
            this.cbo_queue.TabIndex = 9;
            // 
            // btn_process
            // 
            this.btn_process.Location = new System.Drawing.Point(51, 332);
            this.btn_process.Name = "btn_process";
            this.btn_process.Size = new System.Drawing.Size(279, 72);
            this.btn_process.TabIndex = 16;
            this.btn_process.Text = "Process";
            this.btn_process.UseVisualStyleBackColor = true;
            this.btn_process.Click += new System.EventHandler(this.btn_process_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(956, 547);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabControl2.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btn_array_view;
        private System.Windows.Forms.TextBox tresult_array;
        private System.Windows.Forms.TextBox tcolumns;
        private System.Windows.Forms.TextBox trow;
        private System.Windows.Forms.ComboBox cboarray;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.TextBox tresult_queue;
        private System.Windows.Forms.TextBox t_items_queue;
        private System.Windows.Forms.ComboBox cbo_queue;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btn_process_stack;
        private System.Windows.Forms.TextBox tresult_stack;
        private System.Windows.Forms.TextBox t_input_stack;
        private System.Windows.Forms.ComboBox cbo_stack;
        private System.Windows.Forms.Button btn_process;
    }
}

