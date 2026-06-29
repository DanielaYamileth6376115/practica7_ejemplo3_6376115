namespace Ejercicio03_6376115_NavegationPage
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            Navigation.PushAsync(new SiguentePagina());
        }
    }
}
