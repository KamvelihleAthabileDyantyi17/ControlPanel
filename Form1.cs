using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;



namespace ControlPanel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Save button clicked");
        }

        private void buttonDisplay_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Display button clicked");
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Update button clicked");
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Search button clicked");
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Delete button clicked");
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Clear button clicked");
        }
    }
}
