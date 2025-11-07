using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiTabsSyncFusionPages
{
    public partial class Tab1ViewModel : ObservableObject, ILoadable
    {
        [ObservableProperty]
        public ObservableCollection<Info> _items = new();

        public Tab1ViewModel()
        {
            Load().Wait();
        }

        [RelayCommand]
        private async Task Appearing()
        {
            await Load();

        }

        public async Task Load()
        {
            Items.Clear();
            for (int i = 1; i <= 20; i++)
            {
                Items.Add(new Info($"Item {i} at {DateTime.Now:HH:mm:ss}"));
            }
        }
    }
}
