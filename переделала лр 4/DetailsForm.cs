using System;
using System.Windows.Forms;

namespace NavigationDemo
{
    public partial class DetailsForm : Form
    {
        public DetailsForm()
        {
            InitializeComponent();
            backButton.Text = "Назад";
            backButton.Click += BackButton_Click;
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}