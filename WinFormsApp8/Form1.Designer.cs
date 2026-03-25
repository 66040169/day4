namespace WinFormsApp8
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
            getstring = new TextBox();
            getlines = new TextBox();
            showres = new TextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // getstring
            // 
            getstring.Location = new Point(0, 74);
            getstring.Multiline = true;
            getstring.Name = "getstring";
            getstring.Size = new Size(125, 65);
            getstring.TabIndex = 0;
            // 
            // getlines
            // 
            getlines.Location = new Point(0, 2);
            getlines.Multiline = true;
            getlines.Name = "getlines";
            getlines.Size = new Size(125, 66);
            getlines.TabIndex = 1;
            // 
            // showres
            // 
            showres.Location = new Point(0, 200);
            showres.Multiline = true;
            showres.Name = "showres";
            showres.Size = new Size(677, 173);
            showres.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(374, 134);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 3;
            button1.Text = "Show";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(164, 30);
            label1.Name = "label1";
            label1.Size = new Size(68, 15);
            label1.TabIndex = 4;
            label1.Text = "จำนวนบรรทัด";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(164, 105);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 5;
            label2.Text = "รูปแบบ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(showres);
            Controls.Add(getlines);
            Controls.Add(getstring);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox getstring;
        private TextBox getlines;
        private TextBox showres;
        private Button button1;
        private Label label1;
        private Label label2;
    }
}
