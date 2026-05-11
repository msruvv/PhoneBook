using PhoneBook.Save;
using PhoneBook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace PhoneBook.Save
{
    internal interface ISave
    {
        void Save(List<Note> notes, String fileName);
    }
}