using System.Windows;
using CharacterEditor.ViewModels;
using CharacterEditor.Views;

namespace CharacterEditor
{
    public partial class MainWindow : Window
    {
        // экраны создаю один раз а потом просто переключаю
        private readonly CharactersListView _listView = new CharactersListView();
        private readonly CharactersShopView _shopView = new CharactersShopView();

        public MainWindow()
        {
            InitializeComponent();

            // отсюда привязки берут данные
            // и внутренние экраны тоже
            DataContext = new MainViewModel();

            ShowList();   // сначала открывается список
        }

        private void ListButton_Click(object sender, RoutedEventArgs e)
        {
            ShowList();
        }

        private void ShopButton_Click(object sender, RoutedEventArgs e)
        {
            ShowShop();
        }

        // переключаю тем что меняю содержимое
        private void ShowList()
        {
            MainContent.Content = _listView;
            ListButton.Tag = "Active";   // подсвечиваю нажатую кнопку
            ShopButton.Tag = null;
        }

        private void ShowShop()
        {
            MainContent.Content = _shopView;
            ShopButton.Tag = "Active";
            ListButton.Tag = null;
        }
    }
}
