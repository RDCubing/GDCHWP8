using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using System.Collections.ObjectModel;
using Windows.Storage;
using System.Threading.Tasks;

// The Blank Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=391641

namespace GDCHWP8
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public ObservableCollection<Highlight> Highlights { get; set; }
            = new ObservableCollection<Highlight>();
        public ObservableCollection<string> Feeds { get; set; }
            = new ObservableCollection<string>();
        public MainPage()
        {
            this.InitializeComponent();
            this.DataContext = this;
            this.NavigationCacheMode = NavigationCacheMode.Required;
        }

        /// <summary>
        /// Invoked when this page is about to be displayed in a Frame.
        /// </summary>
        /// <param name="e">Event data that describes how this page was reached.
        /// This parameter is typically used to configure the page.</param>
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await LoadAllData();
            UpdateEmptyState();

        }

        private async Task LoadAllData()
        {
            var feed = await DataService.GetFeed();

            Highlights.Clear();
            foreach (var item in feed.Items)
                Highlights.Add(item);

            Feeds.Clear();
            foreach (var f in FeedStore.GetFeeds())
                Feeds.Add(f);

            FeedsList.ItemsSource = Feeds;
            UpdateEmptyState();
        }

        private void ItemView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var item = e.ClickedItem as Highlight;

            if (item != null)
            {
                Frame.Navigate(typeof(BasicPage1), item);
            }
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(Settings));
        }

        private void FeedItem_Click(object sender, ItemClickEventArgs e)
        {
            var feedUrl = e.ClickedItem as string;

            System.Diagnostics.Debug.WriteLine("CLICKED: " + feedUrl);

            Frame.Navigate(typeof(FeedPage), feedUrl);
        }

        private async void MainPivot_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainPivot.SelectedIndex == 1)
            {
                await Task.Delay(50); // UI settle
                RefreshFeeds();
            }
        }

        private void RefreshFeeds()
        {
            Feeds.Clear();

            var list = FeedStore.GetFeeds();

            foreach (var f in list)
                Feeds.Add(f);

            FeedsList.ItemsSource = null;
            FeedsList.ItemsSource = Feeds;
            UpdateEmptyState();
        }

        private void UpdateEmptyState()
        {
            if (Feeds == null || Feeds.Count == 0)
            {
                EmptyFeedsText.Visibility = Visibility.Visible;
                FeedsList.Visibility = Visibility.Collapsed;
            }
            else
            {
                EmptyFeedsText.Visibility = Visibility.Collapsed;
                FeedsList.Visibility = Visibility.Visible;
            }
        }
    }
}
