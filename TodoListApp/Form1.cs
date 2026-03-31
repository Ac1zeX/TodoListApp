using System;
using System.Data;
using System.Drawing; // добавлено для Color
using System.IO;
using System.Windows.Forms;

namespace TodoListApp
{
    public partial class Form1 : Form
    {
        private DataTable tasksTable;
        private string dataFilePath = "tasks.xml";
        private int currentEditRowIndex = -1;

        public Form1()
        {
            InitializeComponent();
            InitializeDataTable();
            SetupComboBox();
            SetupTextBoxPlaceholder(); // для подсказки в поле ввода
            LoadTasksFromFile();
        }

        // Инициализация DataTable и привязка к DataGridView
        private void InitializeDataTable()
        {
            tasksTable = new DataTable("Tasks");
            tasksTable.Columns.Add("Название", typeof(string));
            tasksTable.Columns.Add("Категория", typeof(string));
            tasksTable.Columns.Add("Приоритет", typeof(string));
            tasksTable.Columns.Add("Статус", typeof(string));

            dgvTasks.DataSource = tasksTable;

            // Настройка внешнего вида таблицы
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.MultiSelect = false;
            dgvTasks.ReadOnly = true;
        }

        // Настройка подсказки для TextBox (вместо PlaceholderText)
        private void SetupTextBoxPlaceholder()
        {
            txtTitle.Text = "Введите название";
            txtTitle.ForeColor = Color.Gray;

            txtTitle.Enter += (sender, e) =>
            {
                if (txtTitle.Text == "Введите название")
                {
                    txtTitle.Text = "";
                    txtTitle.ForeColor = Color.Black;
                }
            };

            txtTitle.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    txtTitle.Text = "Введите название";
                    txtTitle.ForeColor = Color.Gray;
                }
            };
        }

        // Заполнение ComboBox категориями
        private void SetupComboBox()
        {
            cmbCategory.Items.AddRange(new string[] { "Работа", "Учёба", "Дом", "Личное" });
            cmbCategory.SelectedIndex = 0;
        }

        // Получить выбранный приоритет в виде строки
        private string GetSelectedPriority()
        {
            if (rbHigh.Checked) return "Высокий";
            if (rbMedium.Checked) return "Средний";
            return "Низкий";
        }

        // Получить выбранный статус
        private string GetSelectedStatus()
        {
            return rbCompleted.Checked ? "Выполнена" : "Не выполнена";
        }

        // Загрузить данные выбранной строки в поля ввода
        private void LoadTaskToFields(DataGridViewRow row)
        {
            if (row == null) return;

            txtTitle.Text = row.Cells["Название"].Value?.ToString() ?? "";
            txtTitle.ForeColor = Color.Black; // убираем серый цвет при загрузке

            string category = row.Cells["Категория"].Value?.ToString();
            if (!string.IsNullOrEmpty(category))
                cmbCategory.SelectedItem = category;

            // Установить приоритет
            string priority = row.Cells["Приоритет"].Value?.ToString();
            rbHigh.Checked = (priority == "Высокий");
            rbMedium.Checked = (priority == "Средний");
            rbLow.Checked = (priority == "Низкий");

            // Установить статус
            string status = row.Cells["Статус"].Value?.ToString();
            rbCompleted.Checked = (status == "Выполнена");
            rbNotCompleted.Checked = (status == "Не выполнена");
        }

        // Очистить все поля ввода
        private void ClearInputFields()
        {
            txtTitle.Text = "Введите название";
            txtTitle.ForeColor = Color.Gray;
            cmbCategory.SelectedIndex = 0;
            rbMedium.Checked = true;
            rbNotCompleted.Checked = true;
            currentEditRowIndex = -1;
            dgvTasks.ClearSelection();
        }

        // Проверить, что обязательные поля заполнены
        private bool IsInputValid()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || txtTitle.Text == "Введите название")
            {
                MessageBox.Show("Введите название задачи!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // Сохранение данных в XML файл (для .NET Framework)
        private void SaveTasksToFile()
        {
            try
            {
                tasksTable.WriteXml(dataFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка данных из XML файла (для .NET Framework)
        private void LoadTasksFromFile()
        {
            if (File.Exists(dataFilePath))
            {
                try
                {
                    tasksTable.ReadXml(dataFilePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Добавление задачи
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsInputValid()) return;

            DataRow newRow = tasksTable.NewRow();
            newRow["Название"] = txtTitle.Text.Trim();
            newRow["Категория"] = cmbCategory.SelectedItem.ToString();
            newRow["Приоритет"] = GetSelectedPriority();
            newRow["Статус"] = GetSelectedStatus();

            tasksTable.Rows.Add(newRow);
            ClearInputFields();
        }

        // Редактирование задачи (загрузка в поля)
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null)
            {
                MessageBox.Show("Выберите задачу для редактирования.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            currentEditRowIndex = dgvTasks.CurrentRow.Index;
            LoadTaskToFields(dgvTasks.CurrentRow);
        }

        // Сохранение изменений после редактирования
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (currentEditRowIndex == -1)
            {
                MessageBox.Show("Сначала нажмите «Редактировать» для выбора задачи.",
                    "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!IsInputValid()) return;

            if (currentEditRowIndex >= 0 && currentEditRowIndex < tasksTable.Rows.Count)
            {
                DataRow row = tasksTable.Rows[currentEditRowIndex];
                row["Название"] = txtTitle.Text.Trim();
                row["Категория"] = cmbCategory.SelectedItem.ToString();
                row["Приоритет"] = GetSelectedPriority();
                row["Статус"] = GetSelectedStatus();

                ClearInputFields();
                MessageBox.Show("Задача обновлена.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Не удалось найти строку для обновления.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Удаление задачи
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null)
            {
                MessageBox.Show("Выберите задачу для удаления.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить эту задачу?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                tasksTable.Rows[dgvTasks.CurrentRow.Index].Delete();
                ClearInputFields();
            }
        }

        // Очистка полей
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        // При загрузке формы
        private void Form1_Load(object sender, EventArgs e)
        {
            // Данные уже загружены в конструкторе
        }

        // При закрытии формы сохраняем данные
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveTasksToFile();
        }
    }
}