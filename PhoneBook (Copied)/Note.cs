using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PhoneBook
{
    [Serializable]
    public class Note : IEquatable<Note>
    {
        [JsonInclude]
        public string LastName;
        [JsonInclude]
        public string Name;
        [JsonInclude]
        public string Patronymic;
        [JsonInclude]
        public string Street;
        [JsonInclude]
        public ushort House;
        [JsonInclude]
        public ushort Flat;
        [JsonInclude]
        public string Phone;


        public override bool Equals(object obj)
        {
            return Equals(obj as Note);
        }

        public bool Equals(Note other)
        {
            return !(other is null) &&
                   LastName == other.LastName &&
                   Name == other.Name &&
                   Patronymic == other.Patronymic &&
                   Street == other.Street &&
                   House == other.House &&
                   Flat == other.Flat &&
                   Phone == other.Phone;
        }

        public override int GetHashCode()
        {
            int hashCode = -1239075987;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LastName);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Patronymic);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Street);
            hashCode = hashCode * -1521134295 + House.GetHashCode();
            hashCode = hashCode * -1521134295 + Flat.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Phone);
            return hashCode;
        }
    }
}
