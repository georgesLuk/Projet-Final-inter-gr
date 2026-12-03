using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Projet_Final.Activités;
using Projet_Final.Seance;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Projet_Final
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            mainFrame.Navigate(typeof(ActivitesPage));
        }
        private void mainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            NavView.IsBackEnabled = mainFrame.CanGoBack;
        }
        private void NavView_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
        {
            if (mainFrame.CanGoBack)
            {
                mainFrame.GoBack();
            }
        }

        private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.InvokedItemContainer is NavigationViewItem item)
            {
                switch (item.Tag)
                {
                    case "Activites":
                        if (mainFrame.CurrentSourcePageType != typeof(ActivitesPage))
                        {
                            mainFrame.Navigate(typeof(ActivitesPage));
                        }
                        break;
                    case "ListeActivites":
                        if (mainFrame.CurrentSourcePageType != typeof(ActivitesPage))
                        {
                            mainFrame.Navigate(typeof(ActivitesPage));
                        }
                        break;
                    case "AjouterActivite":
                        if (mainFrame.CurrentSourcePageType != typeof(AjouterActivitePage))
                        {
                            mainFrame.Navigate(typeof(AjouterActivitePage));
                        }
                        break;
                    case "ModifierActivite":
                        if (mainFrame.CurrentSourcePageType != typeof(ModifierActivitePage))
                        {
                            mainFrame.Navigate(typeof(ModifierActivitePage));
                        }
                        break;
                    case "DetailsActivite":
                        if (mainFrame.CurrentSourcePageType != typeof(DetailsActivitePage))
                        {
                            mainFrame.Navigate(typeof(DetailsActivitePage));
                        }
                        break;


                    case "Seances":
                        if (mainFrame.CurrentSourcePageType != typeof(SeancesPage))
                        {
                            mainFrame.Navigate(typeof(SeancesPage));
                        }
                        break;
                    case "ListeSeances":
                        if (mainFrame.CurrentSourcePageType != typeof(SeancesPage))
                        {
                            mainFrame.Navigate(typeof(SeancesPage));
                        }
                        break;
                    case "AjouterSeance":
                        if (mainFrame.CurrentSourcePageType != typeof(AjouterSeancePage))
                        {
                            mainFrame.Navigate(typeof(AjouterSeancePage));
                        }
                        break;
                    case "ModifierSeance":
                        if (mainFrame.CurrentSourcePageType != typeof(ModifierSeancePage))
                        {
                            mainFrame.Navigate(typeof(ModifierSeancePage));
                        }
                        break;
                    case "DetailsSeance":
                        if (mainFrame.CurrentSourcePageType != typeof(DetailsSeancePage))
                        {
                            mainFrame.Navigate(typeof(DetailsSeancePage));
                        }
                        break;

                }
            }
        }

    }
}
