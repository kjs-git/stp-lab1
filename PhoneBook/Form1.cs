using System.Text.RegularExpressions;

namespace PhoneBook

{
    public partial class Form1 : Form
    {
        // Ссылка на класс логики
        private AbonentList _manager;

        public Form1()
        {
            InitializeComponent();
            _manager = new AbonentList();

            // Загружаем данные при старте (опционально, но удобно)
            _manager.LoadFromFile();
            RefreshList();
        }

        // Метод для обновления ListBox
        private void RefreshList(List<Abonent> customList = null)
        {
            listBoxAbonents.Items.Clear();

            // Если передан конкретный список (например, результаты поиска), показываем его
            // Иначе показываем всех
            var listToShow = customList ?? _manager.GetAll();

            foreach (var abonent in listToShow)
            {
                listBoxAbonents.Items.Add(abonent); // Использует наш метод ToString()
            }
        }
        // Метод проверяет: строка начинается с +7 и содержит ровно 10 цифр после
        private bool IsPhoneNumberValid(string phone)
        {
            // ^ - начало строки
            // \+7 - буквально символы +7
            // \d{10} - ровно 10 любых цифр
            // $ - конец строки
            return Regex.IsMatch(phone, @"^\+7\d{10}$");
        }
        // 1. Кнопка "Добавить"
        // Реализация сценария "Добавить" [cite: 32]
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string phone = txtPhone.Text;

            // 1. Проверка на пустоту (она у вас уже была)
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Пожалуйста, заполните имя и номер.");
                return;
            }

            // 2. НОВАЯ ПРОВЕРКА: Формат телефона
            if (!IsPhoneNumberValid(phone))
            {
                MessageBox.Show("Неверный формат номера!\nНомер должен начинаться с +7 и содержать 10 цифр.\nПример: +79001234567", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Прерываем выполнение, ничего не добавляем
            }

            // Если всё хорошо — добавляем
            _manager.AddAbonent(name, phone);
            RefreshList();

            // Очистка полей
            txtName.Clear();
            txtPhone.Text = "+7"; // Удобная фишка: сразу возвращаем +7 для следующего ввода
        }

        // 2. Кнопка "Удалить" 
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Проверяем, выбран ли элемент
            if (listBoxAbonents.SelectedItem is Abonent selectedAbonent)
            {
                _manager.RemoveAbonent(selectedAbonent);
                RefreshList();
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления.");
            }
        }

        // 3. Кнопка "Сохранить" 
        private void btnSave_Click(object sender, EventArgs e)
        {
            _manager.SaveToFile();
        }

        // 4. Кнопка "Очистить" (удалить всё из списка) 
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены?", "Очистка", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _manager.Clear();
                RefreshList();
            }
        }

        // 5. Кнопка "Найти" 
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchName = txtName.Text;
            if (string.IsNullOrWhiteSpace(searchName))
            {
                // Если поле пустое, сбрасываем фильтр (показываем всех)
                RefreshList();
            }
            else
            {
                var results = _manager.FindByName(searchName);
                if (results.Count == 0)
                {
                    MessageBox.Show("Абоненты не найдены.");
                }
                RefreshList(results);
            }
        }

        // 6. Кнопка "Изменить" 
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listBoxAbonents.SelectedItem is Abonent selectedAbonent)
            {
                string newName = txtName.Text;
                string newPhone = txtPhone.Text;

                // Проверка пустоты
                if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newPhone))
                {
                    MessageBox.Show("Заполните поля.");
                    return;
                }

                // НОВАЯ ПРОВЕРКА
                if (!IsPhoneNumberValid(newPhone))
                {
                    MessageBox.Show("Неверный формат номера!\nПример: +79991112233");
                    return;
                }

                _manager.EditAbonent(selectedAbonent, newName, newPhone);
                RefreshList();
            }
        }

        // Дополнительно: При клике на строке списка заполняем поля ввода (для удобства редактирования)
        private void listBoxAbonents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxAbonents.SelectedItem is Abonent selectedAbonent)
            {
                txtName.Text = selectedAbonent.Name;
                txtPhone.Text = selectedAbonent.PhoneNumber;
            }
        }
    }
}
