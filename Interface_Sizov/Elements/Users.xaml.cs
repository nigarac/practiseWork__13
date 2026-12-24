using System.Windows.Controls;
using System.Windows.Input;

namespace Interface_Sizov.Elements
{
    public partial class Users : UserControl
    {
        public Users()
        {
            InitializeComponent();
        }
        public Models.Users ThisUser;

        public Users(Models.Users User)
        {
            InitializeComponent();
            // Запоминаем пользователя
            ThisUser = User;
            // Отображаем его данные
            FIO.Text = User.FIO;
        }

        private void SelectUser(object sender, MouseButtonEventArgs e)
        {
            MainWindow.mainWindow.SelectUser(ThisUser);
        }
    }
}
