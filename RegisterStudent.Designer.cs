namespace gapz
{
    partial class RegisterStudent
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
            lblstudreg = new Label();
            lblfirstname = new Label();
            lbllastname = new Label();
            lblcourse = new Label();
            lblsection = new Label();
            lblage = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            btnsaverecord = new Button();
            SuspendLayout();
            // 
            // lblstudreg
            // 
            lblstudreg.AutoSize = true;
            lblstudreg.Location = new Point(146, 54);
            lblstudreg.Name = "lblstudreg";
            lblstudreg.Size = new Size(194, 15);
            lblstudreg.TabIndex = 0;
            lblstudreg.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblfirstname
            // 
            lblfirstname.AutoSize = true;
            lblfirstname.Location = new Point(93, 98);
            lblfirstname.Name = "lblfirstname";
            lblfirstname.Size = new Size(67, 15);
            lblfirstname.TabIndex = 1;
            lblfirstname.Text = "First Name:";
            // 
            // lbllastname
            // 
            lbllastname.AutoSize = true;
            lbllastname.Location = new Point(93, 134);
            lbllastname.Name = "lbllastname";
            lbllastname.Size = new Size(66, 15);
            lbllastname.TabIndex = 2;
            lbllastname.Text = "Last Name:";
            // 
            // lblcourse
            // 
            lblcourse.AutoSize = true;
            lblcourse.Location = new Point(93, 176);
            lblcourse.Name = "lblcourse";
            lblcourse.Size = new Size(47, 15);
            lblcourse.TabIndex = 3;
            lblcourse.Text = "Course:";
            // 
            // lblsection
            // 
            lblsection.AutoSize = true;
            lblsection.Location = new Point(93, 215);
            lblsection.Name = "lblsection";
            lblsection.Size = new Size(49, 15);
            lblsection.TabIndex = 4;
            lblsection.Text = "Section:";
            // 
            // lblage
            // 
            lblage.AutoSize = true;
            lblage.Location = new Point(93, 255);
            lblage.Name = "lblage";
            lblage.Size = new Size(31, 15);
            lblage.TabIndex = 5;
            lblage.Text = "Age:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(162, 90);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(208, 23);
            textBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(162, 126);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(208, 23);
            textBox2.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(162, 247);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(208, 23);
            textBox3.TabIndex = 8;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(162, 168);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(208, 23);
            comboBox1.TabIndex = 9;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(162, 207);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(208, 23);
            comboBox2.TabIndex = 10;
            // 
            // btnsaverecord
            // 
            btnsaverecord.BackColor = SystemColors.ControlDarkDark;
            btnsaverecord.Location = new Point(162, 297);
            btnsaverecord.Name = "btnsaverecord";
            btnsaverecord.Size = new Size(208, 44);
            btnsaverecord.TabIndex = 11;
            btnsaverecord.Text = "SAVE RECORD";
            btnsaverecord.UseVisualStyleBackColor = false;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnsaverecord);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblage);
            Controls.Add(lblsection);
            Controls.Add(lblcourse);
            Controls.Add(lbllastname);
            Controls.Add(lblfirstname);
            Controls.Add(lblstudreg);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblstudreg;
        private Label lblfirstname;
        private Label lbllastname;
        private Label lblcourse;
        private Label lblsection;
        private Label lblage;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Button btnsaverecord;
    }
}