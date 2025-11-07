using Syncfusion.Maui.Toolkit.TabView;

namespace MauiTabsSyncFusionPages
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void TabView_SelectionChanged(object sender, Syncfusion.Maui.Toolkit.TabView.TabSelectionChangedEventArgs e)
        {
            SfTabView tabView = sender as SfTabView;
            var loadable = tabView.Items[e.NewIndex].Content.BindingContext as ILoadable;
            await loadable?.Load();
        }
    }
}
