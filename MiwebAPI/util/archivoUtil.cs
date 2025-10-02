
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace utils
{
    public class ArchivosUtil
    {
        public static List<string> LeerArchivo(string nombreArchivo)
        {
            if (!File.Exists(nombreArchivo))
                throw new Exception($"El archivo {nombreArchivo} no existe");

            return new List<string>() { File.ReadAllText(nombreArchivo) };
        }

        public static void EscribirArchivo(string ruta, string datos)
        {
            if (!File.Exists(ruta))
                throw new Exception($"El archivo {ruta} no existe");

            File.WriteAllText(ruta, datos);
            /*
            using (FileStream archivo = new FileStream(ruta, FileMode.OpenOrCreate))
            {
                using (StreamWriter writer = new StreamWriter(archivo))
                {
                    writer.WriteLine(datos);
                }
            }
            */
        }
    }
}