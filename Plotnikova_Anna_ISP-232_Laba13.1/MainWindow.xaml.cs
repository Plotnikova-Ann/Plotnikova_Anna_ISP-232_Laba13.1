using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Plotnikova_Anna_ISP_232_Laba13._1
{
    public partial class MainWindow : Window
    {
        private void AddTodoButton_Click(object sender, RoutedEventArgs e)
        {
            if (TodoInput == null || TodoList == null)
            {
                MessageBox.Show("Элементы не найдены!");
                return;
            }
            string todoText = TodoInput.Text.Trim();
            if (!string.IsNullOrEmpty(todoText))
            {
                try
                {
                    TextBlock todoItem = new TextBlock()
                    {
                        Text = todoText,
                        Margin = new Thickness(10),
                        FontSize = 14
                    };

                    TodoList.Children.Add(todoItem);
                    TodoInput.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Введите текст задачи!");
            }
        }
    }
}
