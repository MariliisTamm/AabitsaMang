namespace AabitsaMang;

public class OppePage : ContentPage
{
    // Sõnastik: Täht -> Näidissõna
    Dictionary<string, string> tahed = new Dictionary<string, string>
    {
        { "A", "A nagu Auto" },
        { "B", "B nagu Banaan" },
        { "C", "C nagu Caesar" },
        { "D", "D nagu Delfiin" },
        { "E", "E nagu Elevant" },
        { "F", "F nagu Foor" },
        { "G", "G nagu Geniaalne" },
        { "H", "H nagu Hunt" },
        { "I", "I nagu Ilves" },
        { "J", "J nagu Jänes" },
        { "K", "K nagu Kass" },
        { "L", "L nagu Lõvi" },
        { "M", "M nagu Mõmmi" },
        { "N", "N nagu Ninasarvik" },
        { "O", "O nagu Orav" },
        { "P", "P nagu Päike" },
        { "R", "R nagu Rebane" },
        { "S", "S nagu Siil" },
        { "Š", "Š nagu Šokolaad" },
        { "Z", "Z nagu Zorro" },
        { "Ž", "Ž nagu Žiraff" },
        { "T", "T nagu Tiiger" },
        { "U", "U nagu Uss" },
        { "V", "V nagu Vihmavari" },
        { "Õ", "Õ nagu Õun" },
        { "Ä", "Ä nagu Ämblik" },
        { "Ö", "Ö nagu Öökull" },
        { "Ü", "Ü nagu Ükssarvik" }
    };

    public OppePage()
    {
        Title = "Õpi tähestikku";

        // Rakendame valitud värviteema
        string teema = Preferences.Default.Get("Teema", "Hele");
        BackgroundColor = (teema == "Tume") ? Color.FromArgb("#1E1E1E") : Colors.White;

        Label juhendLabel = new Label
        {
            Text = "Vajuta tähele, et kuulda ja näha näidissõna!",
            FontSize = 18,
            HorizontalOptions = LayoutOptions.Center,
            TextColor = (teema == "Tume") ? Colors.White : Colors.Black,
            Margin = new Thickness(0, 10, 0, 15)
        };

        // FlexLayout paigutab tähenupud ilusti ridadesse ja murrab automaatselt uuele reale
        FlexLayout flex = new FlexLayout
        {
            Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap,
            JustifyContent = Microsoft.Maui.Layouts.FlexJustify.Center
        };

        // Loome tsükliga iga tähe jaoks nupu
        foreach (var paar in tahed)
        {
            string taht = paar.Key;
            string naidis = paar.Value;

            Button nupp = new Button
            {
                Text = taht,
                FontSize = 24,
                FontAttributes = FontAttributes.Bold,
                WidthRequest = 65,
                HeightRequest = 65,
                Margin = new Thickness(5),
                CornerRadius = 12,
                BackgroundColor = Colors.CornflowerBlue,
                TextColor = Colors.White
            };

            nupp.Clicked += async (sender, e) =>
            {
                // 1. Lisavõimalus: loeme tähe ja sõna häälega ette (try-catch igaks juhuks, kui seadmel pole häälemootorit)
                try
                {
                    await TextToSpeech.Default.SpeakAsync(naidis);
                }
                catch { }

                // 2. Kohustuslik PopUp (1 nupuga teade)
                await DisplayAlertAsync($"Täht {taht}", naidis, "Selge!");
            };

            flex.Children.Add(nupp);
        }

        VerticalStackLayout vsl = new VerticalStackLayout
        {
            Padding = 15,
            Children = { juhendLabel, flex }
        };

        Content = new ScrollView { Content = vsl };
    }
}