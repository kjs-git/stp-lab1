using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneBook
{
    public class AbonentList
    {
        private List<Abonent> _abonents;
        private const string FileName = "phonebook.txt";

        public AbonentList()
        {
            _abonents = new List<Abonent>();
        }

        public void AddAbonent(string name, string phone)
        {
            _abonents.Add(new Abonent(name, phone));
            SortList();
        }

        public void RemoveAbonent(Abonent abonent)
        {
            if (abonent != null)
            {
                _abonents.Remove(abonent);
            }
        }

        public void Clear()
        {
            _abonents.Clear();
        }

        public List<Abonent> FindByName(string namePart)
        {
            return _abonents
                .Where(a => a.Name.ToLower().Contains(namePart.ToLower()))
                .ToList();
        }

        public void EditAbonent(Abonent original, string newName, string newPhone)
        {
            original.Name = newName;
            original.PhoneNumber = newPhone;
            SortList();
        }

        public List<Abonent> GetAll()
        {
            return _abonents;
        }

        private void SortList()
        {
            _abonents = _abonents.OrderBy(a => a.Name).ToList();
        }

        public void SaveToFile()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FileName))
                {
                    foreach (var abonent in _abonents)
                    {
                        writer.WriteLine($"{abonent.Name}|{abonent.PhoneNumber}");
                    }
                }
                MessageBox.Show("Данные успешно сохранены!", "Сохранение");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        public void LoadFromFile()
        {
            if (!File.Exists(FileName)) return;

            _abonents.Clear();
            try
            {
                using (StreamReader reader = new StreamReader(FileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var parts = line.Split('|');
                        if (parts.Length == 2)
                        {
                            _abonents.Add(new Abonent(parts[0], parts[1]));
                        }
                    }
                }
                SortList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке: " + ex.Message);
            }
        }
    }
}
