namespace AabitsaMang;

public class StartPage : ContentPage
{
    Label tervitusLabel;
    Label rekordLabel;
    VerticalStackLayout vsl;

    public StartPage()
    {
        Title = "Aabitsa Mäng";

        tervitusLabel = new Label
        {
            Text = "Tere tulemast!",
            FontSize = 26,
            FontAttributes = FontAttributes.Bold,
            HorizontalOptions = LayoutOptions.Center
        };

        rekordLabel = new Label
        {
            Text = "Parim tulemus: 0 punkti",
            FontSize = 18,
            HorizontalOptions = LayoutOptions.Center
        };

        vsl = new VerticalStackLayout
        {
            Padding = 20,
            Spacing = 15,
            Children = { tervitusLabel, rekordLabel }
        };

        // 1. Nupp: Menüü ja teema valik (DisplayActionSheetAsync)
        Button valikNupp = new Button
        {
            Text = "Vali tegevus või teema",
            FontSize = 20,
            BackgroundColor = Colors.CornflowerBlue,
            TextColor = Colors.White,
            CornerRadius = 10,
            HeightRequest = 55
        };
        valikNupp.Clicked += ValikNupp_Clicked;

        // 2. Nupp: Nulli seaded (DisplayAlertAsync Jah/Ei kinnitusega)
        Button nulliNupp = new Button
        {
            Text = "Nulli seaded",
            FontSize = 18,
            BackgroundColor = Colors.IndianRed,
            TextColor = Colors.White,
            CornerRadius = 10,
            HeightRequest = 50,
            Margin = new Thickness(0, 30, 0, 0)
        };
        nulliNupp.Clicked += NulliNupp_Clicked;

        // Lisame uued nupud paigutusse
        vsl.Add(valikNupp);
        vsl.Add(nulliNupp);

        Content = new ScrollView { Content = vsl };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Rakendame salvestatud värviteema kohe lehe avamisel
        RakendaTeema();

        // Uuendame alati ekraanil parimat rekordit
        int rekord = Preferences.Default.Get("Rekord", 0);
        rekordLabel.Text = $"Parim tulemus: {rekord} punkti";

        // Kontrollime, kas kasutaja nimi on juba salvestatud
        string salvestatudNimi = Preferences.Default.Get("KasutajaNimi", "");

        if (string.IsNullOrEmpty(salvestatudNimi))
        {
            // Esimene käivitamine: küsime nime
            string nimi = await DisplayPromptAsync(
                "Tere tulemast!",
                "Mis on sinu nimi?",
                placeholder: "Kirjuta oma nimi");

            // Kontrollime, et ei vajutatud Cancel (null) ega jäetud tühjaks
            if (!string.IsNullOrWhiteSpace(nimi))
            {
                salvestatudNimi = nimi.Trim();
                Preferences.Default.Set("KasutajaNimi", salvestatudNimi);
            }
            else
            {
                salvestatudNimi = "Sõber"; // Kui jättis tühjaks, paneme vaikimisi nime
            }

            tervitusLabel.Text = $"Tere, {salvestatudNimi}!";
        }
        else
        {
            // Järgmised käivitamised
            tervitusLabel.Text = $"Tere tulemast tagasi, {salvestatudNimi}!";
        }
    }
    // ActionSheet (Valikute menüü)
    private async void ValikNupp_Clicked(object? sender, EventArgs e)
    {
        string valik = await DisplayActionSheetAsync(
            "Mida soovid teha?",
            "Loobu",
            null,
            "Õpi tähestikku",
            "Mängi viktoriini",
            "Hele teema",
            "Tume teema");

        if (valik == null || valik == "Loobu")
            return;

        switch (valik)
        {
            case "Õpi tähestikku":
                await Navigation.PushAsync(new OppePage());
                break;

            case "Mängi viktoriini":
                await Navigation.PushAsync(new ViktoriinPage());
                break;

            case "Hele teema":
                Preferences.Default.Set("Teema", "Hele");
                RakendaTeema();
                break;

            case "Tume teema":
                Preferences.Default.Set("Teema", "Tume");
                RakendaTeema();
                break;
        }
    }

    // Jah/Ei kinnitus andmete nullimisel
    private async void NulliNupp_Clicked(object? sender, EventArgs e)
    {
        bool kindel = await DisplayAlertAsync(
            "Kinnitus",
            "Kas oled kindel, et soovid nime, rekordi ja seaded kustutada?",
            "Jah, kustuta",
            "Ei");

        if (kindel)
        {
            Preferences.Default.Clear();
            RakendaTeema();
            await DisplayAlertAsync("Nullitud", "Kõik andmed on kustutatud!", "OK");
            OnAppearing();
        }
    }

    // Abimeetod tausta ja tekstivärvide muutmiseks
    private void RakendaTeema()
    {
        string teema = Preferences.Default.Get("Teema", "Hele");
        if (teema == "Tume")
        {
            BackgroundColor = Color.FromArgb("#1E1E1E");
            tervitusLabel.TextColor = Colors.White;
            rekordLabel.TextColor = Colors.LightGray;
        }
        else
        {
            BackgroundColor = Colors.White;
            tervitusLabel.TextColor = Colors.Black;
            rekordLabel.TextColor = Colors.DarkSlateGray;
        }
    }
}