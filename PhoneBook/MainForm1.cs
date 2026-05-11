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

namespace PhoneBook
{
    public partial class MainForm : Form
    {
        private List<Note> PhoneNote;
        private int current;
        private bool changesMade = false;
        private bool preventiveClose = false;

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
            // Проверка на уникальность записи
            if (_AddForm.addNote)
            {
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
                string extension = Path.GetExtension(saveFileDialog1.FileName);

                try
                // обработчик исключительных ситуаций
                {
                    if (extension.ToLower() == ".txt")
                    {
                        // используя sw (экземпляр класса StreamWriter),
                        // создаем файл с заданным в диалоговом окне именем
                        using (StreamWriter sw =
                    new StreamWriter(saveFileDialog1.FileName))
                        {
                            // проходим по всем элементам списка
                            foreach (Note MyRecord in PhoneNote)
                            {
                                // записываем каждое поле в отдельной строке
                                sw.WriteLine(MyRecord.LastName);
                                sw.WriteLine(MyRecord.Name);
                                sw.WriteLine(MyRecord.Patronymic);
                                sw.WriteLine(MyRecord.Street);
                                sw.WriteLine(MyRecord.House);
                                sw.WriteLine(MyRecord.Flat);
                                sw.WriteLine(MyRecord.Phone);
                            }
                        }
                    }
                    else if (extension.ToLower() == ".xml")
                    {
                        //создание xml документа со строкой <?xml version="1.0" encoding="utf-8"?>
                        XmlTextWriter textWritter = new XmlTextWriter("Phone.xml", Encoding.UTF8);
                        textWritter.WriteStartDocument();//запись заголовка документа
                        textWritter.WriteStartElement("Notes");//создание головы
                        textWritter.WriteEndElement();//закрываем голову
                        textWritter.Close();//закрываем документ
                        XmlDocument document = new XmlDocument();//открываем документ
                        document.Load("Phone.xml");//загружаем из xml файла
                        int i = 0;
                        foreach (Note x in PhoneNote)
                        {
                            //Создаём XML-запись
                            XmlElement element = document.CreateElement("Note");
                            document.DocumentElement.AppendChild(element); // указываем родителя
                            XmlAttribute attribute = document.CreateAttribute("id"); // создаём атрибут
                            attribute.Value = i.ToString(); // устанавливаем значение атрибута
                            element.Attributes.Append(attribute); // добавляем атрибут

                            //Добавляем в запись данные
                            XmlNode lastnameElem = document.CreateElement("Lastname"); // даём имя
                            lastnameElem.InnerText = x.LastName; // и значение
                            element.AppendChild(lastnameElem); // и указываем кому принадлежит

                            XmlNode nameElem = document.CreateElement("Name");
                            nameElem.InnerText = x.Name;
                            element.AppendChild(nameElem);

                            XmlNode patronymicElem = document.CreateElement("Patronymic");
                            patronymicElem.InnerText = x.Patronymic;
                            element.AppendChild(patronymicElem);

                            XmlNode streetElem = document.CreateElement("Street");
                            streetElem.InnerText = x.Street;
                            element.AppendChild(streetElem);

                            XmlNode houseElem = document.CreateElement("House");
                            houseElem.InnerText = x.House.ToString();
                            element.AppendChild(houseElem);

                            XmlNode flatElem = document.CreateElement("Flat");
                            flatElem.InnerText = x.Flat.ToString();
                            element.AppendChild(flatElem);

                            XmlNode phoneElem = document.CreateElement("Phone");
                            phoneElem.InnerText = x.Phone;
                            element.AppendChild(phoneElem);

                            i++;
                        }
                        document.Save(saveFileDialog1.FileName);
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
            Note MyRecord;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // проверка на выбранный тип файла
                string extension = Path.GetExtension(openFileDialog1.FileName);

                try
                {
                    if (extension.ToLower() == ".txt")
                    {
                        // считываем из указанного в диалоговом окне файла
                        using (StreamReader sr = new StreamReader(openFileDialog1.FileName))
                        {
                            // пока не дошли до конца файла
                            while (!sr.EndOfStream)
                            {
                                // выделяем место под запись
                                MyRecord = new Note();
                                // считываем значения полей записи из файла
                                MyRecord.LastName = sr.ReadLine();
                                MyRecord.Name = sr.ReadLine();
                                MyRecord.Patronymic = sr.ReadLine();
                                MyRecord.Street = sr.ReadLine();
                                MyRecord.House = ushort.Parse(sr.ReadLine());
                                MyRecord.Flat = ushort.Parse(sr.ReadLine());
                                MyRecord.Phone = sr.ReadLine();
                                // добавляем запись в список
                                PhoneNote.Add(MyRecord);
                            }
                        }

                        // если список пуст, то current устанавливаем в -1,
                        // иначе текущей является первая с начала запись (номер 0)
                        if (PhoneNote.Count == 0) current = -1;
                        else current = 0;
                        // выводим текущий элемент
                        PrintElement();
                    }
                    else if (extension.ToLower() == ".xml")
                    {
                        try
                        {
                            XmlDocument xDoc = new XmlDocument();
                            xDoc.Load(openFileDialog1.FileName);
                            XmlElement xRoot = xDoc.DocumentElement;

                            foreach (XmlElement xnode in xRoot)
                            {
                                Note node = new Note();
                                foreach (XmlNode cnode in xnode.ChildNodes)
                                {
                                    if (cnode.Name == "Lastname")
                                        node.LastName = cnode.InnerText;

                                    else if (cnode.Name == "Name")
                                        node.Name = cnode.InnerText;

                                    else if (cnode.Name == "Patronymic")
                                        node.Patronymic = cnode.InnerText;

                                    else if (cnode.Name == "Street")
                                        node.Street = cnode.InnerText;

                                    else if (cnode.Name == "House")
                                        node.House = Convert.ToUInt16(cnode.InnerText);

                                    else if (cnode.Name == "Flat")
                                        node.Flat = Convert.ToUInt16(cnode.InnerText);

                                    else if (cnode.Name == "Phone")
                                        node.Phone = cnode.InnerText;
                                }
                                PhoneNote.Add(node);
                            }

                            // если список пуст, то current устанавливаем в -1,
                            // иначе текущей является первая с начала запись (номер 0)
                            if (PhoneNote.Count == 0) current = -1;
                            else current = 0;
                            // выводим текущий элемент
                            PrintElement();
                        }
                        catch (Exception ex) // если произошла ошибка при чтении XML
                        {
                            MessageBox.Show("Ошибка при открытии XML файла: " + ex.Message);
                        }
                    }
                }
                catch (Exception ex) // если произошла ошибка при чтении TXT
                {
                    MessageBox.Show("Ошибка при открытии TXT файла: " + ex.Message);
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