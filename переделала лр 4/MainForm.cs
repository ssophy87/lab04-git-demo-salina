using System;
using System.Windows.Forms;

namespace NavigationDemo
{
    public partial class MainForm : Form
    {
        private const string OpenText = "Показать подробности";
        private int _openCount = 0;

        public MainForm()
        {
            InitializeComponent();
            openButton.Text = OpenText;
            openButton.Click += OpenButton_Click;
        }

        private void OpenButton_Click(object sender, EventArgs e)
        {
            _openCount++;
            MessageBox.Show("Открытий: " + _openCount.ToString());
            var details = new DetailsForm();
            details.Show();
        }
    }
}