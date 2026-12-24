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
        private void DeleteMessage(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Вызываем метод удаления в реализующем классе
            ThisMessage.Delete();
            // Удаляем с UI
            MainWindow.mainWindow.parentMessage.Children.Remove(this);
        }
    }
}
