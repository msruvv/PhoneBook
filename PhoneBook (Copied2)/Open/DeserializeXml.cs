using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PhoneBook.Open
{
    internal class DeserializeXml : IOpen
    {
        public List<Note> OpenFile(string fileName)
        {
            List<Note> notes = new List<Note>();

            XmlSerializer reader = new XmlSerializer(typeof(List<Note>));
            StreamReader file = new StreamReader(fileName);
            notes = (List<Note>)reader.Deserialize(file);
            file.Close();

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
