namespace MvcCoreCryptography.Helpers
{
    public class HelperTools
    {
        //IMPORTANTE, NUESTRO SALT DEBE SER EXACTO AL TAMAÑO DE LA BASE DE DATOS NVARCHAR(50)
        //POR LO TANTO, SI QUEREMOS UN SALT DE 50 CARACTERES, DEBEMOS GENERARLO CON 25 BYTES
        public static string GenerateSalt()
        {
            Random random = new Random();
            string salt = "";
            for (int i = 0; i < 50; i++)
            {
                int num = random.Next(1, 255);
                char letra = (char)num;
                salt += letra;
            }
            return salt;
        }

        public static bool CompareArray(byte[] a, byte[] b)
        {
            bool iguales = true;
            if (a.Length != b.Length)
            {
                iguales = false;
            }
            else
            {
                //COMPARAMOS BYTE A BYTE
                for (int i = 0; i < a.Length; i++)
                {
                    if (a[i].Equals(b[i]) == false)
                    {
                        iguales = false;
                        break;
                    }
                }
            }
            return iguales;
        }
    }
}
