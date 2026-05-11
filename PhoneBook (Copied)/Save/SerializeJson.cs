using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace PhoneBook.Save
{
    internal class SerializeJson : ISave
    {
        public void Save(List<Note> notes, string fileName)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            string json = JsonSerializer.Serialize(notes, options);
            File.WriteAllText(fileName, json);
        }
    }
}
