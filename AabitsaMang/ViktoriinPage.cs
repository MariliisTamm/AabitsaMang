namespace AabitsaMang;

public class ViktoriinPage : ContentPage
{
    // Küsimuste nimekiri: (Vihje sõnaga, Õige täht)
    List<(string Kysimus, string OigeTaht)> kysimused = new List<(string, string)>
    {
        ("Mis täht on puudu sõnast:  _ U T O  (sõiduvahend)?", "A"),
        ("Mis täht on puudu sõnast:  _ U N  (puuvili)?", "Õ"),
        ("Mis täht on puudu sõnast:  _ Ö K U L L  (öölinnu nimi)?", "Ö"),
        ("Mis täht on puudu sõnast:  _ M B L I K  (kaheksa jalaga loom)?", "Ä"),
        ("Mis täht on puudu sõnast:  _ A R A  (linn)?", "K"),
        ("Mis täht on puudu sõnast:  _ I L D  (värv)?", "V"),
        ("Mis täht on puudu sõnast:  _ E E L  (loom)?", "J"),
        ("Mis täht on puudu sõnast:  _ I R A N D  (veekogu)?", "J"),
        ("Mis täht on puudu sõnast:  _ A R A M  (sõna, mis tähendab 'kõrge')?", "K"),
        ("Mis täht on puudu sõnast:  _ K S S A R V I K  (muinasjutuline hobune)?", "Ü")
    };

    int praeguneIndex = 0;
    int punktid = 0;

    Label progressLabel;
    Label kysimusLabel;
    Label skoorLabel;

    public ViktoriinPage()
    {
        Title = "Tähestiku viktoriin";

        // Rakendame valitud värviteema
        string teema = Preferences.Default.Get("Teema", "Hele");
        bool onTume = (teema == "Tume");
        BackgroundColor = onTume ? Color.FromArgb("#1E1E1E") : Colors.White;
        Color tekstiVarv = onTume ? Colors.White : Colors.Black;

        progressLabel = new Label
        {
            FontSize = 18,
            HorizontalOptions = LayoutOptions.Center,
            TextColor = tekstiVarv
        };

        kysimusLabel = new Label
        {
            FontSize = 24,
            FontAttributes = FontAttributes.Bold,
            HorizontalTextAlignment = TextAlignment.Center,
            TextColor = tekstiVarv,
            Margin = new Thickness(0, 20)
        };

        skoorLabel = new Label
        {
            FontSize = 18,
            HorizontalOptions = LayoutOptions.Center,
            TextColor = Colors.CornflowerBlue
        };

        Button vastaNupp = new Button
        {
            Text = "Sisesta vastus",
            FontSize = 20,
            BackgroundColor = Colors.SeaGreen,
            TextColor = Colors.White,
            CornerRadius = 10,
            HeightRequest = 55
        };
        vastaNupp.Clicked += VastaNupp_Clicked;

        Content = new VerticalStackLayout
        {
            Padding = 25,
            Spacing = 15,
            VerticalOptions = LayoutOptions.Center,
            Children = { progressLabel, kysimusLabel, skoorLabel, vastaNupp }
        };

        UuendaEkraani();
    }

    private void UuendaEkraani()
    {
        progressLabel.Text = $"Küsimus {praeguneIndex + 1} / {kysimused.Count}";
        kysimusLabel.Text = kysimused[praeguneIndex].Kysimus;
        skoorLabel.Text = $"Punktid: {punktid}";
    }

    private async void VastaNupp_Clicked(object? sender, EventArgs e)
    {
        // 1. Küsime vastust (maxLength: 1 lubab sisestada täpselt ühe tähe)
        string vastus = await DisplayPromptAsync(
            "Sinu vastus",
            kysimused[praeguneIndex].Kysimus,
            placeholder: "Sisesta 1 täht",
            maxLength: 1);

        // KONTROLL 1: Kui kasutaja vajutas Cancel või akna kõrvale (null), katkestame
        if (vastus == null)
            return;

        // KONTROLL 2: Kui väli jäeti tühjaks või pandi ainult tühik
        if (string.IsNullOrWhiteSpace(vastus))
        {
            await DisplayAlertAsync("Tähelepanu!", "Kirjuta vastus!", "OK");
            return;
        }

        // KONTROLL 3: Tühikute eemaldamine ja suurtäheks teisendamine (ei sõltu suurusest)
        string puhasVastus = vastus.Trim().ToUpper();
        string oigeVastus = kysimused[praeguneIndex].OigeTaht;

        if (puhasVastus == oigeVastus)
        {
            punktid++;
            await DisplayAlertAsync("Tubli!", "Õige vastus! ✅", "Järgmine");
        }
        else
        {
            await DisplayAlertAsync("Väär!", $"Vale, õige täht on {oigeVastus}. ❌", "Järgmine");
        }

        // Liigume järgmise küsimuse juurde või lõpetame mängu
        praeguneIndex++;

        if (praeguneIndex < kysimused.Count)
        {
            UuendaEkraani();
        }
        else
        {
            await LopetaMang();
        }
    }

    private async Task LopetaMang()
    {
        // Salvestame rekordi, kui uus tulemus on parem
        int vanaRekord = Preferences.Default.Get("Rekord", 0);
        if (punktid > vanaRekord)
        {
            Preferences.Default.Set("Rekord", punktid);
        }

        // Hinnang vastavalt punktidele
        string hinnang = punktid >= 4 ? "Super töö! 🏆" : (punktid >= 2 ? "Päris hea! 👍" : "Harjuta veel! 📚");

        // Kohustuslik Jah/Ei PopUp mängu lõpus
        bool uuesti = await DisplayAlertAsync(
            "Mäng läbi!",
            $"Said {punktid}/{kysimused.Count} punkti – {hinnang}\n\nKas alustad uuesti?",
            "Jah",
            "Ei");

        if (uuesti)
        {
            praeguneIndex = 0;
            punktid = 0;
            UuendaEkraani();
        }
        else
        {
            // Liigume tagasi avalehele (kus OnAppearing uuendab kohe rekordi!)
            await Navigation.PopAsync();
        }
    }
}
