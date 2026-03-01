using System.Net.Http.Json;

namespace KvizMobilnaAplikacija.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri("https://10.0.2.2:7037/");

        var response = await httpClient.PostAsJsonAsync("api/Auth/login",
            new
            {
                Email = emailEntry.Text,
                Password = passwordEntry.Text
            });

        if (!response.IsSuccessStatusCode)
        {
            await DisplayAlert("Greška", "Pogrešan email ili lozinka", "OK");
            return;
        }

        await DisplayAlert("Uspjeh", "Uspješno ste prijavljeni!", "OK");

        await Navigation.PushAsync(new DashboardPage());
    }

    private async void OnRegisterTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}