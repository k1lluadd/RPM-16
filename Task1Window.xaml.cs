using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace RPM_16
{
    public partial class Task1Window : Window
    {
        public ObservableCollection<TaskItem> Tasks { get; set; }

        public Task1Window()
        {
            InitializeComponent();

            Tasks = new ObservableCollection<TaskItem>
            {
                new TaskItem { TaskName = "Изучить триггеры WPF", IsCompleted = false },
                new TaskItem { TaskName = "Сделать лабораторную", IsCompleted = false },
                new TaskItem { TaskName = "Написать отчёт", IsCompleted = false }
            };
            foreach (var task in Tasks)
                task.PropertyChanged += Task_PropertyChanged;

            Tasks.CollectionChanged += Tasks_CollectionChanged;

            lstTasks.ItemsSource = Tasks;
            UpdateCounter();
            txtNewTask.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter) BtnAdd_Click(null, null);
            };
        }

        private void Tasks_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdateCounter();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string taskName = txtNewTask.Text.Trim();

            if (string.IsNullOrWhiteSpace(taskName))
            {
                MessageBox.Show("Введите название задачи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNewTask.Focus();
                return;
            }

            var newTask = new TaskItem { TaskName = taskName, IsCompleted = false };
            newTask.PropertyChanged += Task_PropertyChanged; 
            Tasks.Add(newTask);

            txtNewTask.Clear();
            txtNewTask.Focus();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lstTasks.SelectedItem == null)
            {
                MessageBox.Show("Выберите задачу для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (lstTasks.SelectedItem is TaskItem selectedTask)
            {
                selectedTask.PropertyChanged -= Task_PropertyChanged;
                Tasks.Remove(selectedTask);
            }
        }

        private void Task_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskItem.IsCompleted))
                UpdateCounter();
        }

        private void UpdateCounter()
        {
            int total = Tasks.Count;
            int completed = 0;

            foreach (var task in Tasks)
                if (task.IsCompleted) completed++;

            txtCounter.Text = $"Выполнено: {completed} из {total}";
            txtPercent.Text = total > 0 ? $"{(completed * 100) / total}% выполнено" : "0% выполнено";
        }
    }

    public class TaskItem : INotifyPropertyChanged
    {
        private string _taskName;
        public string TaskName
        {
            get => _taskName;
            set { _taskName = value; OnPropertyChanged(nameof(TaskName)); }
        }

        private bool _isCompleted;
        public bool IsCompleted
        {
            get => _isCompleted;
            set { _isCompleted = value; OnPropertyChanged(nameof(IsCompleted)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}