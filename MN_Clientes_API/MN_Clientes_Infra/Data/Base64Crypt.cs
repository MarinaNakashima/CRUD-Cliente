using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Infra.Data
{
    public class Base64Crypt
    {
        public Encoding Encode
        {
            get;
            private set;
        }

        public Base64Crypt() : this(Encoding.Default) { }
        public Base64Crypt(Encoding encode)
        {
            Encode = encode;
        }
            
        public string Encrypt(string txt)
        {
            byte[] bytes = Encode.GetBytes(txt);
            return Convert.ToBase64String(bytes);
        }

        public string Decrypt (string txt)
        {
            byte[] bytes = Convert.FromBase64String(txt);
            return Encode.GetString(bytes);
        }
    }
}
