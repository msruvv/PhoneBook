using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook.Save
{
    internal class SaveCreater
    {
        public static ISave Create(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLower();

            switch (extension)
            {
                case ".txt":
                    return new SaveTxt();
                case ".xml":
                    return new SerializeXml();
                case ".dat":
                    return new SerializeBin();
                case ".json":
                    return new SerializeJson();
                default:
                    throw new NotSupportedException($"Формат файла {extension} не поддерживается");
            }
        }
    }
}
