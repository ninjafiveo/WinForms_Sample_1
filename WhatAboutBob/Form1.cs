namespace WhatAboutBob
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void addName_Click(object sender, EventArgs e)
        {
            //Add Name to Box
            if (!string.IsNullOrWhiteSpace(textBox1.Text) && !lastNames.Items.Contains(textBox1.Text)) lastNames.Items.Add(textBox1.Text);
        }

        private void everythingButton_Click(object sender, EventArgs e)
        {
            lastNames.Items.Add(textBox1.Text);
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            lastNames.Items.Clear();
        }

        //private void addName_Click(object sender, EventArgs e)
        //{

        //}
    }
}
