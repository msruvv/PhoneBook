using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook.Open
{
    internal class DeserializeBin : IOpen
    {
        public List<Note> OpenFile(string fileName)
        {
            List<Note> notes = new List<Note>();
            BinaryFormatter formatter = new BinaryFormatter();

            using (FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate))
            {
                notes = (List<Note>)formatter.Deserialize(fs);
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
