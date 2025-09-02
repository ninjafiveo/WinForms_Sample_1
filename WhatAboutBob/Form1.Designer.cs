namespace WhatAboutBob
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
            addName = new Button();
            label1 = new Label();
            lastNames = new ListBox();
            textBox1 = new TextBox();
            everythingButton = new Button();
            clearButton = new Button();
            SuspendLayout();
            // 
            // addName
            // 
            addName.BackColor = Color.PaleTurquoise;
            addName.Location = new Point(446, 233);
            addName.Name = "addName";
            addName.Size = new Size(184, 55);
            addName.TabIndex = 0;
            addName.Text = "Add Name";
            addName.UseVisualStyleBackColor = false;
            addName.Click += addName_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(87, 118);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 1;
            label1.Text = "Names";
            label1.Click += label1_Click;
            // 
            // lastNames
            // 
            lastNames.BackColor = SystemColors.Info;
            lastNames.FormattingEnabled = true;
            lastNames.Location = new Point(87, 149);
            lastNames.Name = "lastNames";
            lastNames.Size = new Size(271, 139);
            lastNames.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Info;
            textBox1.Location = new Point(446, 149);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(215, 23);
            textBox1.TabIndex = 3;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // everythingButton
            // 
            everythingButton.BackColor = Color.IndianRed;
            everythingButton.Location = new Point(446, 294);
            everythingButton.Name = "everythingButton";
            everythingButton.Size = new Size(184, 62);
            everythingButton.TabIndex = 4;
            everythingButton.Text = "Add Everything";
            everythingButton.UseVisualStyleBackColor = false;
            everythingButton.Click += everythingButton_Click;
            // 
            // clearButton
            // 
            clearButton.BackColor = Color.Pink;
            clearButton.Location = new Point(446, 362);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(184, 53);
            clearButton.TabIndex = 5;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = false;
            clearButton.Click += clearButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(clearButton);
            Controls.Add(everythingButton);
            Controls.Add(textBox1);
            Controls.Add(lastNames);
            Controls.Add(label1);
            Controls.Add(addName);
            Cursor = Cursors.Hand;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button addName;
        private Label label1;
        private ListBox lastNames;
        private TextBox textBox1;
        private Button everythingButton;
        private Button clearButton;
    }
}
