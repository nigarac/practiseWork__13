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
using Interface_Sizov.Classes;

namespace Interface_Sizov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public UsersContext usersContext = new Classes.UsersContext();
        /// <summary> Сообщения которые существуют в системе
        public MessagesContext messagesContext = new Classes.MessagesContext();
        /// <summary> Код выбранного пользователя
        public int IdSelectUser = -1;
        /// <summary> Ссылка на главное окно
        public static MainWindow mainWindow;
        public void LoadUser()
        {
            // Перебираем пользователей
            foreach (Models.Users User in usersContext.AllUsers)
                // Добавляем в интерфейс
                ParentUser.Children.Add(new Elements.Users(User));
        }
        public void SelectUser(Models.Users User)
        {
            // Если пользователь не равен пустоте
            if (User != null)
                // Ищем индекс пользователя
                IdSelectUser = usersContext.AllUsers.FindIndex(x => x == User);
            // Очищаем интерфейс
            parentMessage.Children.Clear();
            // Перебираем сообщения от пользователя
            foreach (MessagesContext Messages in MessagesContext.AllMessages.FindAll(x => x.IdUser == IdSelectUser))
                // Выводим сообщения в интерфейс
                parentMessage.Children.Add(new Elements.Messages(Messages));
            // Включаем блок отправки сообщений
            BlockMessage.IsEnabled = true;
        }
        private void SendMessages(object sender, System.Windows.Input.KeyEventArgs e)
        {
            // Если нажат Enter
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                // Если пользователь не выбран, останавливаем выполнение
                if (IdSelectUser == -1) return;
                // Создаём сообщение
                MessagesContext newMessages = new MessagesContext(Message.Text, DateTime.Now, IdSelectUser);
                // Сохраняем сообщение
                newMessages.Save();
                // Чистим ввод
                Message.Text = "";
                // Пересоздаём сообщения
                SelectUser(null);
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            mainWindow = this;
            LoadUser();
        }
    }
}
