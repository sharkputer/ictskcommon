using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EncryptionTest
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnEnc_Click(object sender, RoutedEventArgs e)
        {
            String strText = txtText.Text;

            AESEncrypt aes = new AESEncrypt();
            txtEncResult.Text = aes.Enc(strText);
        }

        private void BtnDec_Click(object sender, RoutedEventArgs e)
        {
            string strText = txtEncResult.Text;
            AESEncrypt aes = new AESEncrypt();
            txtDecResult.Text = aes.Dec(strText);
        }
    }
}
