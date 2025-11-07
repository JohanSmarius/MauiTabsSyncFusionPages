using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiTabsSyncFusionPages
{
    public partial class Tab2ViewModel : ObservableObject, ILoadable
    {
        [ObservableProperty]
        private string _name;



        [RelayCommand]
        public async Task Appearing()
        {
            await Load();

        }

        public async Task Load()
        {
            if (string.IsNullOrEmpty(Name))
            {
                Name = "Tab 2 View Model";
            }
        }

        [RelayCommand]
        public async Task UpdateText()
        { 
            Name = $"Updated at {DateTime.Now:HH:mm:ss}";
        }
    }
}
