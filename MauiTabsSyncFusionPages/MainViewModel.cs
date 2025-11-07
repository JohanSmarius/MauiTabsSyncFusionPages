using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Syncfusion.Maui.Toolkit.TabView;

namespace MauiTabsSyncFusionPages
{
    public partial class MainViewModel : ObservableObject
    {
        //public ObservableCollection<CustomTabItem> Items { get; } = new()
        //{
        //    new CustomTabItem
        //    {
        //        Page = new Tab1ContentPage() { Title = "Tab 1"},
        //    },
        //};

        [RelayCommand]
        public async Task TabChanged(TabSelectionChangedEventArgs e)
        {
            
        }
    }
}
