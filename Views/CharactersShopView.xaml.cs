using System.Windows;
using System.Windows.Controls;
using CharacterEditor.Models;

namespace CharacterEditor.Views
{
    public partial class CharactersShopView : UserControl
    {
        public CharactersShopView()
        {
            InitializeComponent();
        }

        // пока просто сообщение без настоящей покупки
        private void BuyButton_Click(object sender, RoutedEventArgs e)
        {
            // узнаю на чьей карточке нажали кнопку
            Button button = (Button)sender;
            Character character = (Character)button.DataContext;

            MessageBox.Show($"Вы купили персонажа {character.Name} за {character.Price} монет.", "Покупка");
        }
    }
}
