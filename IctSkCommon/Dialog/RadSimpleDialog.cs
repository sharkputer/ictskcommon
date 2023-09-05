using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls;

namespace IctSkCommon.Dialog
{
    public static class RadSimpleDialog
    {
        public static void Alert(RadWindow OwnerWin, string header, string content, string buttoncontent, Style style = null)
        {
            Application.Current.Dispatcher.Invoke(new Action(() => RadWindow.Alert(new DialogParameters
            {
                Content = content,
                Header = header,
                DialogStartupLocation = OwnerWin == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
                Owner = OwnerWin,
                OkButtonContent = buttoncontent,
                WindowStyle = style
            })));
        }

        public static void Alert(string header, string content, string buttoncontent, Style style = null)
        {
            Application.Current.Dispatcher.Invoke(new Action(() => RadWindow.Alert(new DialogParameters
            {
                Content = content,
                Header = header,
                DialogStartupLocation = WindowStartupLocation.CenterScreen,
                Owner = null,
                OkButtonContent = buttoncontent,
                WindowStyle = style
            })));
        }

        public static bool ConfirmOKCancel(RadWindow OwnerWin, string header, string content, string okbuttoncontent, string cancelbuttoncontent, Style style = null)
        {
            bool result = false;

            Application.Current.Dispatcher.Invoke(new Action(() => RadWindow.Confirm(new DialogParameters
            {
                Content = content,
                Header = header,
                DialogStartupLocation = OwnerWin == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
                Owner = OwnerWin,
                OkButtonContent = okbuttoncontent,
                CancelButtonContent = cancelbuttoncontent,
                Closed =
                     delegate (object windowSender, WindowClosedEventArgs args)
                     {
                         result = args.DialogResult != null ? (bool)args.DialogResult : false;
                     },
                WindowStyle = style

            })));

            return result;
        }

        public static void Alert(RadWindow OwnerWin, string header, Stream imagestream, string buttoncontent, Style style = null)
        {

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.StreamSource = imagestream;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();

            System.Windows.Controls.Image image = new System.Windows.Controls.Image();
            image.Source = bitmap;

            Application.Current.Dispatcher.Invoke(new Action(() => RadWindow.Alert(new DialogParameters
            {
                Content = image,
                Header = header,
                DialogStartupLocation = OwnerWin == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
                Owner = OwnerWin,
                OkButtonContent = buttoncontent,
                WindowStyle = style
            })));
        
        }

        public static void Alert(RadRibbonWindow OwnerWin, string header, string content, string buttoncontent, Style style = null)
        {
            Application.Current.Dispatcher.Invoke(new Action(() => RadWindow.Alert(new DialogParameters
            {
                Content = content,
                Header = header,
                DialogStartupLocation = OwnerWin == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
                Owner = OwnerWin,
                OkButtonContent = buttoncontent,
                WindowStyle = style
            })));
        }

        public static bool ConfirmOKCancel(RadRibbonWindow OwnerWin, string header, string content, string okbuttoncontent, string cancelbuttoncontent, Style style = null)
        {
            bool result = false;

            Application.Current.Dispatcher.Invoke(new Action(() => RadWindow.Confirm(new DialogParameters
            {
                Content = content,
                Header = header,
                DialogStartupLocation = OwnerWin == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
                Owner = OwnerWin,
                OkButtonContent = okbuttoncontent,
                CancelButtonContent = cancelbuttoncontent,
                Closed =
                     delegate (object windowSender, WindowClosedEventArgs args)
                     {
                         result = args.DialogResult != null ? (bool)args.DialogResult : false;
                     },
                WindowStyle = style

            })));

            return result;
        }

        public static void Alert(RadRibbonWindow OwnerWin, string header, Stream imagestream, string buttoncontent, Style style = null)
        {

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.StreamSource = imagestream;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();

            System.Windows.Controls.Image image = new System.Windows.Controls.Image();
            image.Source = bitmap;
            image.Margin = new Thickness(0, 0, 10, 0);

            Application.Current.Dispatcher.Invoke(new Action(() => RadWindow.Alert(new DialogParameters
            {
                IconTemplate = new System.Windows.DataTemplate(),
                Content = image,
                Header = header,
                DialogStartupLocation = OwnerWin == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
                Owner = OwnerWin,
                OkButtonContent = buttoncontent,
                WindowStyle = style
            })));

        }
    }
}
