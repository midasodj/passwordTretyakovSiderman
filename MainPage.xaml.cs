namespace lab20;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }
    
    private void OnTogglePasswordClicked(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
        (sender as Button).Text = PasswordEntry.IsPassword ? "Показать" : "Скрыть";
    }
}