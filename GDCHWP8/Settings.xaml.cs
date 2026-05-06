using GDCHWP8.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Graphics.Display;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using Windows.Storage;
using System.Collections.ObjectModel;

// The Basic Page item template is documented at http://go.microsoft.com/fwlink/?LinkID=390556

namespace GDCHWP8
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Settings : Page
    {
        private NavigationHelper navigationHelper;
        private ObservableDictionary defaultViewModel = new ObservableDictionary();
        ApplicationDataContainer localSettings =
            ApplicationData.Current.LocalSettings;

        public ObservableCollection<string> Feeds =
            new ObservableCollection<string>();

        public Settings()
        {
            this.InitializeComponent();
            FeedsList.ItemsSource = Feeds;
            LoadFeeds();

            this.navigationHelper = new NavigationHelper(this);
            this.navigationHelper.LoadState += this.NavigationHelper_LoadState;
            this.navigationHelper.SaveState += this.NavigationHelper_SaveState;
        }

        /// <summary>
        /// Gets the <see cref="NavigationHelper"/> associated with this <see cref="Page"/>.
        /// </summary>
        public NavigationHelper NavigationHelper
        {
            get { return this.navigationHelper; }
        }

        /// <summary>
        /// Gets the view model for this <see cref="Page"/>.
        /// This can be changed to a strongly typed view model.
        /// </summary>
        public ObservableDictionary DefaultViewModel
        {
            get { return this.defaultViewModel; }
        }

        /// <summary>
        /// Populates the page with content passed during navigation.  Any saved state is also
        /// provided when recreating a page from a prior session.
        /// </summary>
        /// <param name="sender">
        /// The source of the event; typically <see cref="NavigationHelper"/>
        /// </param>
        /// <param name="e">Event data that provides both the navigation parameter passed to
        /// <see cref="Frame.Navigate(Type, Object)"/> when this page was initially requested and
        /// a dictionary of state preserved by this page during an earlier
        /// session.  The state will be null the first time a page is visited.</param>
        private void NavigationHelper_LoadState(object sender, LoadStateEventArgs e)
        {
        }

        /// <summary>
        /// Preserves state associated with this page in case the application is suspended or the
        /// page is discarded from the navigation cache.  Values must conform to the serialization
        /// requirements of <see cref="SuspensionManager.SessionState"/>.
        /// </summary>
        /// <param name="sender">The source of the event; typically <see cref="NavigationHelper"/></param>
        /// <param name="e">Event data that provides an empty dictionary to be populated with
        /// serializable state.</param>
        private void NavigationHelper_SaveState(object sender, SaveStateEventArgs e)
        {
        }

        private void LoadFeeds()
        {
            Feeds.Clear();

            var list = FeedStore.GetFeeds();

            foreach (var f in list)
                Feeds.Add(f);
        }

        private void AddFeed_Click(object sender, RoutedEventArgs e)
        {
            var url = FeedInputBox.Text;

            if (string.IsNullOrWhiteSpace(url))
                return;

            url = url.Trim();

            // prevent duplicates
            if (!Feeds.Contains(url))
            {
                Feeds.Add(url);
                SaveFeeds();
            }

            FeedInputBox.Text = "";

            // FORCE UI refresh (WP8.1 requirement)
            FeedsList.ItemsSource = null;
            FeedsList.ItemsSource = Feeds;
        }

        #region NavigationHelper registration

        /// <summary>
        /// The methods provided in this section are simply used to allow
        /// NavigationHelper to respond to the page's navigation methods.
        /// <para>
        /// Page specific logic should be placed in event handlers for the  
        /// <see cref="NavigationHelper.LoadState"/>
        /// and <see cref="NavigationHelper.SaveState"/>.
        /// The navigation parameter is available in the LoadState method 
        /// in addition to page state preserved during an earlier session.
        /// </para>
        /// </summary>
        /// <param name="e">Provides data for navigation methods and event
        /// handlers that cannot cancel the navigation request.</param>
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            this.navigationHelper.OnNavigatedTo(e);
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            this.navigationHelper.OnNavigatedFrom(e);
        }

        #endregion
        private void SaveFeeds()
        {
            FeedStore.SaveFeeds(Feeds.ToList());
        }

        private async void FeedsList_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selected = e.ClickedItem as string;

            if (string.IsNullOrWhiteSpace(selected))
                return;

            var dialog = new Windows.UI.Popups.MessageDialog(
                "Are you sure you want to delete this feed?\n\n" + selected,
                "Confirm Delete");

            dialog.Commands.Add(new Windows.UI.Popups.UICommand("Delete"));
            dialog.Commands.Add(new Windows.UI.Popups.UICommand("Cancel"));

            dialog.DefaultCommandIndex = 1; // Cancel
            dialog.CancelCommandIndex = 1;

            var result = await dialog.ShowAsync();

            if (result.Label == "Delete")
            {
                Feeds.Remove(selected);
                SaveFeeds();

                FeedsList.ItemsSource = null;
                FeedsList.ItemsSource = Feeds;

                var doneDialog = new Windows.UI.Popups.MessageDialog(
                    "Feed has been deleted.",
                    "Done");

                await doneDialog.ShowAsync();

                System.Diagnostics.Debug.WriteLine("Deleted feed: " + selected);
            }
        }
    }
}
