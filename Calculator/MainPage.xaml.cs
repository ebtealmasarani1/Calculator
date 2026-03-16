namespace Calculator
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void NumberButton(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            EntryResult.Text += button.Text;
        }

        private void OperatorButton(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            EntryCalculations.Text = button.Text;
        }

        private void EqualButton(object sender, EventArgs e)
        {
            Button button = (Button)sender;

        }

        private void ClearButton(object sender, EventArgs e)
        {
            Button button = (Button)sender;

        }
    }
}
