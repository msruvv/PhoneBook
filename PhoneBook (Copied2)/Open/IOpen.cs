using PhoneBook.Open;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook.Open
{
    internal interface IOpen
    {
        List<Note> OpenFile(string fileName);
        void AddFromFile(List<Note> phoneNote, string fileName);
    }
}