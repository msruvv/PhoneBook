using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook.Open
{
    internal class OpenTxt : IOpen
    {
        public List<Note> OpenFile(string fileName)
        {
            List<Note> notes = new List<Note>();

            using (StreamReader sr = new StreamReader(fileName))
            {
                while (!sr.EndOfStream)
                {
                    Note record = new Note
                    {
                        LastName = sr.ReadLine(),
                        Name = sr.ReadLine(),
                        Patronymic = sr.ReadLine(),
                        Street = sr.ReadLine(),
                        House = ushort.Parse(sr.ReadLine()),
                        Flat = ushort.Parse(sr.ReadLine()),
                        Phone = sr.ReadLine()
                    };
                    notes.Add(record);
                }
            }

            return notes;
        }

        public void AddFromFile(List<Note> phoneNote, string fileName)
        {
            var newNotes = OpenFile(fileName);

            foreach (var note in newNotes)
            {
                if (!phoneNote.Contains(note))
                {
                    phoneNote.Add(note);
                }
            }
        }
    }
}
