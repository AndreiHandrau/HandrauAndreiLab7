using HandrauAndreiLab7;
using HandrauAndreiLab7.Models;

namespace HandrauAndreiLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)BindingContext));
    }

    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        var product = listView.SelectedItem as Product;
        var shopl = (ShopList)BindingContext;

        if (product != null)
        {
            var lp = new ListProduct
            {
                ShopListID = shopl.ID,
                ProductID = product.ID
            };

            await App.Database.DeleteListProductAsync(lp);
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
    }
}