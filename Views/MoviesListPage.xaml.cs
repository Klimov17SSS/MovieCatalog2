using MovieCatalog.ViewModels;

namespace MovieCatalog.Views;

public partial class MoviesListPage : ContentPage
{
    public MoviesListPage()
    {
        InitializeComponent();
    }

    private async void CollectionView_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is MovieViewModel movie)
        {
            await Navigation.PushAsync(
                new MovieDetailPage
                {
                    BindingContext = movie
                });

            ((CollectionView)sender).SelectedItem = null;
        }
    }

}