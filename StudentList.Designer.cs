namespace gapz
{
    partial class StudentList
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
            lblstudmaslist = new Label();
            textBox1 = new TextBox();
            btnsearch = new Button();
            dataGridView1 = new DataGridView();
            btnrefresh = new Button();
            btnsaverecord = new Button();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox4 = new TextBox();
            lblsection = new Label();
            lblcourse = new Label();
            lbllastname = new Label();
            lblfirstname = new Label();
            lblstudreg = new Label();
            textBox5 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblstudmaslist
            // 
            lblstudmaslist.AutoSize = true;
            lblstudmaslist.Location = new Point(57, 66);
            lblstudmaslist.Name = "lblstudmaslist";
            lblstudmaslist.Size = new Size(131, 15);
            lblstudmaslist.TabIndex = 0;
            lblstudmaslist.Text = "STUDENT MASTER LIST";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(57, 93);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(170, 23);
            textBox1.TabIndex = 1;
            // 
            // btnsearch
            // 
            btnsearch.Location = new Point(233, 93);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(98, 23);
            btnsearch.TabIndex = 2;
            btnsearch.Text = "SEARCH";
            btnsearch.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(57, 144);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(371, 258);
            dataGridView1.TabIndex = 3;
            // 
            // btnrefresh
            // 
            btnrefresh.Location = new Point(342, 66);
            btnrefresh.Name = "btnrefresh";
            btnrefresh.Size = new Size(86, 23);
            btnrefresh.TabIndex = 4;
            btnrefresh.Text = "REFRESH";
            btnrefresh.UseVisualStyleBackColor = true;
            // 
            // btnsaverecord
            // 
            btnsaverecord.BackColor = SystemColors.ControlDarkDark;
            btnsaverecord.Location = new Point(539, 351);
            btnsaverecord.Name = "btnsaverecord";
            btnsaverecord.Size = new Size(208, 44);
            btnsaverecord.TabIndex = 22;
            btnsaverecord.Text = "SAVE RECORD";
            btnsaverecord.UseVisualStyleBackColor = false;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(539, 261);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(208, 23);
            comboBox2.TabIndex = 21;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(539, 222);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(208, 23);
            comboBox1.TabIndex = 20;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(539, 301);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(208, 23);
            textBox3.TabIndex = 19;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(539, 180);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(208, 23);
            textBox2.TabIndex = 18;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(539, 144);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(208, 23);
            textBox4.TabIndex = 17;
            // 
            // lblsection
            // 
            lblsection.AutoSize = true;
            lblsection.Location = new Point(484, 269);
            lblsection.Name = "lblsection";
            lblsection.Size = new Size(49, 15);
            lblsection.TabIndex = 16;
            lblsection.Text = "Section:";
            // 
            // lblcourse
            // 
            lblcourse.AutoSize = true;
            lblcourse.Location = new Point(486, 230);
            lblcourse.Name = "lblcourse";
            lblcourse.Size = new Size(47, 15);
            lblcourse.TabIndex = 15;
            lblcourse.Text = "Course:";
            // 
            // lbllastname
            // 
            lbllastname.AutoSize = true;
            lbllastname.Location = new Point(470, 188);
            lbllastname.Name = "lbllastname";
            lbllastname.Size = new Size(66, 15);
            lbllastname.TabIndex = 14;
            lbllastname.Text = "Last Name:";
            // 
            // lblfirstname
            // 
            lblfirstname.AutoSize = true;
            lblfirstname.Location = new Point(470, 152);
            lblfirstname.Name = "lblfirstname";
            lblfirstname.Size = new Size(67, 15);
            lblfirstname.TabIndex = 13;
            lblfirstname.Text = "First Name:";
            // 
            // lblstudreg
            // 
            lblstudreg.AutoSize = true;
            lblstudreg.Location = new Point(521, 85);
            lblstudreg.Name = "lblstudreg";
            lblstudreg.Size = new Size(187, 15);
            lblstudreg.TabIndex = 12;
            lblstudreg.Text = "UPDATE STUDENT INFORMATION";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(539, 103);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(208, 23);
            textBox5.TabIndex = 24;
            textBox5.UseWaitCursor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(512, 111);
            label2.Name = "label2";
            label2.Size = new Size(21, 15);
            label2.TabIndex = 23;
            label2.Text = "ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(502, 309);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 25;
            label3.Text = "Age:";
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(textBox5);
            Controls.Add(label2);
            Controls.Add(btnsaverecord);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox4);
            Controls.Add(lblsection);
            Controls.Add(lblcourse);
            Controls.Add(lbllastname);
            Controls.Add(lblfirstname);
            Controls.Add(lblstudreg);
            Controls.Add(btnrefresh);
            Controls.Add(dataGridView1);
            Controls.Add(btnsearch);
            Controls.Add(textBox1);
            Controls.Add(lblstudmaslist);
            Name = "StudentList";
            Text = "StudentList";
            Load += StudentList_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblstudmaslist;
        private TextBox textBox1;
        private Button btnsearch;
        private DataGridView dataGridView1;
        private Button btnrefresh;
        private Button btnsaverecord;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox4;
        private Label lblsection;
        private Label lblcourse;
        private Label lbllastname;
        private Label lblfirstname;
        private Label lblstudreg;
        private TextBox textBox5;
        private Label label2;
        private Label label3;
    }
}