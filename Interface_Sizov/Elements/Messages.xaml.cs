using System.Windows.Controls;
using Interface_Sizov.Classes;

namespace Interface_Sizov.Elements
{
    /// <summary>
    /// Логика взаимодействия для Messages.xaml
    /// </summary>
    public partial class Messages : UserControl
    {
        /// <summary>
        /// Данные о сообщении с которым мы взаимодействуем
        /// </summary>
        public MessagesContext ThisMessage;
        public Messages(Classes.MessagesContext messages)
        {
            InitializeComponent();
            /// Запоминаем сообщение с которым взаимодействуем
            ThisMessage = messages;
            // Отображаем текст сообщения
            Message.Text = messages.Message;
            // Отображаем дату сообщения
            Date.Text = messages.Create.ToString("dd.MM.yyyy");
        }
        /// <summary>
        /// Метод удаления сообщения
        /// </summary>


        private void change(object sender, System.Windows.RoutedEventArgs e)
        {
            MainWindow.mainWindow.Message.Text = ThisMessage.Message;

            ThisMessage.Delete();
            MainWindow.mainWindow.parentMessage.Children.Remove(this);
        }

        private void DeleteMessage(object sender, System.Windows.RoutedEventArgs e)
        {
            // Вызываем метод удаления в реализующем классе
            ThisMessage.Delete();
            // Удаляем с UI
            MainWindow.mainWindow.parentMessage.Children.Remove(this);
        }
    }
}
