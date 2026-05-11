using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using PhoneBook;
using PhoneBook.Save;
using PhoneBook.Open;
using System.Xml.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PhoneBook
{
    public partial class MainForm : Form
    {
        [XmlElement("Notes")]
        [JsonInclude]
        private List<Note> PhoneNote;
        private int current;
        private bool changesMade = false;
        ISave saveBehavior;
        IOpen openBehavior;

        public MainForm()
        {
            InitializeComponent();
            PhoneNote = new List<Note>();
            current = -1;
        }

        private void PrintElement()
        {
            if ((current >= 0) && (current < PhoneNote.Count))
            { // если есть что выводить
              // MyRecord - запись списка PhoneNote номер current
                Note MyRecord = PhoneNote[current];
                // записываем в соответствующие элементы на форме
                // поля из записи MyRecord
                LastNameTextBox.Text = MyRecord.LastName;
                NameTextBox.Text = MyRecord.Name;
                PatronymicTextBox.Text = MyRecord.Patronymic;
                PhoneMaskedTextBox.Text = MyRecord.Phone;
                StreetTextBox.Text = MyRecord.Street;
                HouseNumericUpDown.Value = MyRecord.House;
                FlatNumericUpDown.Value = MyRecord.Flat;
            }
            else // если current равно -1, т. е. список пуст
            { // очистить поля формы
                LastNameTextBox.Text = "";
                NameTextBox.Text = "";
                PatronymicTextBox.Text = "";
                PhoneMaskedTextBox.Text = "";
                StreetTextBox.Text = "";
                HouseNumericUpDown.Value = 1;
                FlatNumericUpDown.Value = 1;
            }
            // обновление строки состояния
            NumberToolStripStatusLabel.Text = (current + 1).ToString();
            QuantityToolStripStatusLabel.Text = PhoneNote.Count.ToString();
        }

        private void PreviousButton_Click(object sender, EventArgs e)
        {
            if (current > 0)
            {
                current--; // уменьшаем номер текущей записи на 1
                PrintElement(); // выводим элемент с номером current
            }
            else MessageBox.Show("Предыдущей записи не существует!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            if (current < PhoneNote.Count - 1)
            {
                current++; // уменьшаем номер текущей записи на 1
                PrintElement(); // выводим элемент с номером current
            }
            else MessageBox.Show("Следующей записи не существует!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (changesMade) // проверяем, были ли изменения
            {
                var result = MessageBox.Show("Сохранить изменения?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    сохранитьToolStripMenuItem_Click(sender, e); // сохраняем
                }
                else if (result == DialogResult.No)
                {
                    // закрываем форму без сохранения
                    e.Cancel = false;
                }
            }
            else
            {
                // если изменений не было, просто закрываем форму
                this.Close();
            }
        }

        // АБОНЕНТ

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // создаем запись - экземпляр класса Note
            Note MyRecord = new Note();
            // создаем экземпляр формы AddForm
            AddForm _AddForm = new AddForm(MyRecord, AddOrEdit.Add);
            // открываем форму для добавления записи
            _AddForm.ShowDialog();

            if (_AddForm.addNote)
            {
                // Проверка на уникальность записи
                if (!PhoneNote.Contains(MyRecord))
                {
                    changesMade = true;
                    // текущей записью становится последняя
                    current = PhoneNote.Count;
                    // добавляем к списку PhoneNote новый элемент - запись MyRecord,
                    // взятую из формы AddForm
                    PhoneNote.Add(_AddForm.MyRecord);
                    // выводим текущий элемент
                    PrintElement();
                }
                else
                {
                    MessageBox.Show("Запись с такими данными уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                // создаем запись - экземпляр класса Note
                Note MyRecord = new Note();
                // определяем поля записи
                // (берем значения из соответствующих компонентов на форме)
                MyRecord.LastName = LastNameTextBox.Text;
                MyRecord.Name = NameTextBox.Text;
                MyRecord.Patronymic = PatronymicTextBox.Text;
                MyRecord.Phone = PhoneMaskedTextBox.Text;
                MyRecord.Street = StreetTextBox.Text;
                MyRecord.House = (ushort)HouseNumericUpDown.Value;
                MyRecord.Flat = (ushort)FlatNumericUpDown.Value;
                // создаем экземпляр формы и открываем эту форму
                AddForm _AddForm = new AddForm(MyRecord, AddOrEdit.Edit);
                _AddForm.ShowDialog();
                // изменяем текущую запись
                PhoneNote[current] = _AddForm.MyRecord;
            }
            changesMade = true;
            PrintElement();
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0 && current >= 0)
            {
                // удаляем текущую запись
                PhoneNote.RemoveAt(current);

                // обновляем индекс текущей записи
                if (current >= PhoneNote.Count)
                {
                    current = PhoneNote.Count - 1;
                }

                PrintElement();

                MessageBox.Show("Запись успешно удалена.", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                changesMade = true;
            }
            else
            {
                MessageBox.Show("Нет записей для удаления.", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ФАЙЛ

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            // Если в диалоговом окне нажали ОК
            {
                // проверка на выбранный тип файла
                string extension = Path.GetExtension(saveFileDialog1.FileName).ToLower();

                try
                // обработчик исключительных ситуаций
                {
                    switch (extension)
                    {
                        case ".txt":
                            saveBehavior = new SaveTxt();
                            break;
                        case ".xml":
                            saveBehavior = new SerializeXml();
                            break;
                        case ".dat":
                            saveBehavior = new SerializeBin();
                            break;
                        case ".json":
                            saveBehavior = new SerializeJson();
                            break;
                        default:
                            MessageBox.Show("Неподдерживаемый формат файла");
                            return;
                    }

                    if (saveBehavior != null)
                    {
                        saveBehavior.Save(PhoneNote, saveFileDialog1.FileName);
                    }
                }
                catch (Exception ex) // перехватываем ошибку
                {
                    // выводим информацию об ошибке
                    MessageBox.Show("Не удалось сохранить данные! Ошибка: "
                    + ex.Message);
                }
            }
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
        
        }

        private void новыйСписокToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string extension = Path.GetExtension(openFileDialog1.FileName).ToLower();

                try
                {
                    switch (extension)
                    {
                        case ".txt":
                            openBehavior = new OpenTxt();
                            break;
                        case ".xml":
                            openBehavior = new DeserializeXml();
                            break;
                        case ".dat":
                            openBehavior = new DeserializeBin();
                            break;
                        case ".json":
                            openBehavior = new DeserializeJson();
                            break;
                        default:
                            MessageBox.Show("Неподдерживаемый формат файла");
                            return;
                    }

                    if (openBehavior != null)
                    {
                        PhoneNote = openBehavior.OpenFile(openFileDialog1.FileName);
                        current = PhoneNote.Count > 0 ? 0 : -1;
                        PrintElement();
                        changesMade = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии файла: {ex.Message}");
                }
            }
        }

        private void добавитьКТекущемуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string extension = Path.GetExtension(openFileDialog1.FileName).ToLower();

                try
                {
                    switch (extension)
                    {
                        case ".txt":
                            openBehavior = new OpenTxt();
                            break;
                        case ".xml":
                            openBehavior = new DeserializeXml();
                            break;
                        case ".dat":
                            openBehavior = new DeserializeBin();
                            break;
                        case ".json":
                            openBehavior = new DeserializeJson();
                            break;
                        default:
                            MessageBox.Show("Неподдерживаемый формат файла");
                            return;
                    }

                    if (openBehavior != null)
                    {
                        openBehavior.AddFromFile(PhoneNote, openFileDialog1.FileName);
                        current = PhoneNote.Count > 0 ? 0 : -1;
                        PrintElement();
                        changesMade = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии файла: {ex.Message}");
                }
            }
        }

        // ПОИСК

        private void поискПоФИОToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchNameForm _Search = new SearchNameForm(PhoneNote);
            _Search.ShowDialog();
        }

        private void поискПоАдресуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchAddressForm _Search = new SearchAddressForm(PhoneNote);
            _Search.ShowDialog();
        }

        private void поискПоНомеруToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchPhoneForm _Search = new SearchPhoneForm(PhoneNote);
            _Search.ShowDialog();
        }

        // СОРТИРОВКА

        private void поВозрастаниюФамилииToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                // сортировка списка по фамилии
                PhoneNote.Sort(new CompareByLastName());
                current = 0;
                // задаем номер текущего элемента
                PrintElement(); // вывод текущего элемента
            }
        }

        private void поУбываниюФамилииToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByLastName());
                PhoneNote.Reverse();
                current = 0;
                PrintElement();
            }
        }

        private void поВозрастаниюКвартирыToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByFlat());
                current = 0;
                PrintElement();
            }
        }

        private void поУбываниюКвартирыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByFlat());
                PhoneNote.Reverse();
                current = 0;
                PrintElement();
            }
        }

        private void поВозрастаниюИмениToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByName());
                current = 0;
                PrintElement();
            }
        }

        private void поУбываниюИмениToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByName());
                PhoneNote.Reverse();
                current = 0;
                PrintElement();
            }
        }

        private void поВозрастаниюОтчестваToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByPatronymic());
                current = 0;
                PrintElement();
            }
        }

        private void поУбываниюОтчестваToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByPatronymic());
                PhoneNote.Reverse();
                current = 0;
                PrintElement();
            }
        }

        private void поВозрастаниюДомаToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByHouse());
                current = 0;
                PrintElement();
            }
        }

        private void поУбываниюДомаToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByHouse());
                PhoneNote.Reverse();
                current = 0;
                PrintElement();
            }
        }

        private void поВозрастаниюНомераToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByPhone());
                current = 0;
                PrintElement();
            }
        }

        private void поУбываниюНомераToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByPhone());
                PhoneNote.Reverse();
                current = 0;
                PrintElement();
            }
        }

        private void поВозрастаниюУлицыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByStreet());
                current = 0;
                PrintElement();
            }
        }

        private void поУбываниюУлицыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByStreet());
                PhoneNote.Reverse();
                current = 0;
                PrintElement();
            }
        }
    }

    class CompareByLastName : IComparer<Note>
    {
        public int Compare(Note x, Note y)
        {
            return string.Compare(x.LastName, y.LastName);
        }
    }

    class CompareByFlat : IComparer<Note>
    {
        public int Compare(Note x, Note y)
        {
            return x.Flat.CompareTo(y.Flat);
        }
    }

    class CompareByName : IComparer<Note>
    {
        public int Compare(Note x, Note y)
        {
            return string.Compare(x.Name, y.Name);
        }
    }

    class CompareByPatronymic : IComparer<Note>
    {
        public int Compare(Note x, Note y)
        {
            return string.Compare(x.Patronymic, y.Patronymic);
        }
    }

    class CompareByHouse : IComparer<Note>
    {
        public int Compare(Note x, Note y)
        {
            return x.House.CompareTo(y.House);
        }
    }

    class CompareByPhone : IComparer<Note>
    {
        public int Compare(Note x, Note y)
        {
            return x.Phone.CompareTo(y.Phone);
        }
    }

    class CompareByStreet : IComparer<Note>
    {
        public int Compare(Note x, Note y)
        {
            return string.Compare(x.Street, y.Street);
        }
    }

    public enum AddOrEdit
    {
        Add,
        Edit
    }
}