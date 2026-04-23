using System.Collections.ObjectModel;
using MultiLanguageApp.Services;
using MultiLanguageApp.Resources.Localization;

namespace MultiLanguageApp;

public partial class MainPage : ContentPage
{
    public class LanguageItem
    {
        public string Title { get; set; }
        public string DescriptionKey { get; set; }
        public string DetailKey { get; set; }        // ← новый ключ для детального описания
        public string ImageUrl { get; set; }
        public string CommandText { get; set; }

        public string Description =>
            AppResources.ResourceManager.GetString(DescriptionKey, AppResources.Culture);

        public string Detail =>                      // ← новое свойство
            AppResources.ResourceManager.GetString(DetailKey, AppResources.Culture);
    }

    private readonly ObservableCollection<LanguageItem> items;
    private IDispatcherTimer? _timer;

    public MainPage()
    {
        InitializeComponent();

        items = new ObservableCollection<LanguageItem>
        {
            new() { Title="C#",         DescriptionKey="CSharpDesc", DetailKey="CSharpDetail", ImageUrl="https://upload.wikimedia.org/wikipedia/commons/4/4f/Csharp_Logo.png",     CommandText="🗓 Created: 2000\n👤 Author: Anders Hejlsberg\n🏢 Company: Microsoft\n🎯 Used for: Games, Web, Desktop" },
            new() { Title="Python",     DescriptionKey="PythonDesc", DetailKey="PythonDetail", ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/0/0a/Python.svg/1280px-Python.svg.png?utm_source=en.wikiversity.org&utm_campaign=index&utm_content=thumbnail",     CommandText="🗓 Created: 1991\n👤 Author: Guido van Rossum\n🏢 Company: Python Foundation\n🎯 Used for: AI, Data Science, Automation" },
            new() { Title="JavaScript", DescriptionKey="JSDesc",     DetailKey="JSDetail",     ImageUrl="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQBuM0cKT-0QOfhJd0OelvqbamCwIC6W17u2Q&s", CommandText="🗓 Created: 1995\n👤 Author: Brendan Eich\n🏢 Company: Netscape\n🎯 Used for: Web Frontend, Backend (Node.js)" },
            new() { Title="Java",       DescriptionKey="JavaDesc",   DetailKey="JavaDetail",   ImageUrl="https://lh7-rt.googleusercontent.com/docsz/AD_4nXfv0TQoNg8CWhKTSOREWQRwsOQ6I0OEqrvAVmpm0tNrvcm02fDdjKEaXAxzRTZ4BmcCYfqPBfclSaS1iciWmo-sLkfxEgpk66CJqcOnei7C415eg8vUPhhY9q1gY4vNhV_3CmNLQp2vE8EybdzR2mE?key=Sv5zjEDvrAe4vjQqF7L2-g",       CommandText="🗓 Created: 1995\n👤 Author: James Gosling\n🏢 Company: Sun Microsystems\n🎯 Used for: Android, Enterprise, Web" },
            new() { Title="C++",        DescriptionKey="CppDesc",    DetailKey="CppDetail",    ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/1/18/ISO_C%2B%2B_Logo.svg/960px-ISO_C%2B%2B_Logo.svg.png",        CommandText="🗓 Created: 1983\n👤 Author: Bjarne Stroustrup\n🏢 Company: Bell Labs\n🎯 Used for: Games, OS, Embedded Systems" }        };

        LanguageCarousel.ItemsSource = items;

        LanguageService.LanguageChanged += () =>
        {
            LanguageCarousel.ItemsSource = null;
            LanguageCarousel.ItemsSource = items;
        };

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(4);
        _timer.Tick += (_, _) =>
        {
            if (items.Count == 0) return;
            var next = (LanguageCarousel.Position + 1) % items.Count;
            LanguageCarousel.Position = next;
        };
        _timer.Start();
    }

    private async void OnCardTapped(object sender, EventArgs e)
    {
        if (LanguageCarousel.CurrentItem is LanguageItem item)
            await DisplayAlert(item.Title, item.CommandText, "OK");
    }

    private void SetEnglish(object sender, EventArgs e)
        => LanguageService.ChangeLanguage("en");

    private void SetEstonian(object sender, EventArgs e)
        => LanguageService.ChangeLanguage("et");

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer?.Stop();
    }
}