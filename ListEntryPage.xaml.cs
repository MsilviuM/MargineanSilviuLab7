using MargineanSilviuLab7.Models;

namespace MargineanSilviuLab7;

public partial class ListEntryPage : ContentPage
{
    public ListEntryPage()
    {
        InitializeComponent();
    }

    // Aceasta metoda se apeleaza automat cand pagina devine vizibila
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Incarcam datele din baza de date in lista
        listView.ItemsSource = await App.Database.GetShopListsAsync();
    }

    // Aceasta metoda se apeleaza cand apesi pe butonul "+" (Add Shopping List)
    async void OnShopListAddedClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListPage
        {
            BindingContext = new ShopList()
        });
    }

    // Aceasta metoda se apeleaza cand apesi pe un element din lista
    async void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        {
            await Navigation.PushAsync(new ListPage
            {
                BindingContext = e.SelectedItem as ShopList
            });
        }
    }
}