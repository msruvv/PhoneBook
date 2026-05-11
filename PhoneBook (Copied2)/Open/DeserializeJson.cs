using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PhoneBook.Open
{
    internal class DeserializeJson : IOpen
    {
        public List<Note> OpenFile(string fileName)
        {
            List<Note> notes = new List<Note>();

            string s = File.ReadAllText(fileName);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            notes = JsonSerializer.Deserialize<List<Note>>(s, options);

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
