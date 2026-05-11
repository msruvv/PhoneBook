using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneBook.Open
{
    internal class OpenCreater
    {
        public static IOpen Create(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLower();

            switch (extension)
            {
                case ".txt":
                    return new OpenTxt();
                case ".xml":
                    return new DeserializeXml();
                case ".dat":
                    return new DeserializeBin();
                case ".json":
                    return new DeserializeJson();
                default:
                    throw new NotSupportedException($"Формат файла {extension} не поддерживается");
            }
        }
    }
}
