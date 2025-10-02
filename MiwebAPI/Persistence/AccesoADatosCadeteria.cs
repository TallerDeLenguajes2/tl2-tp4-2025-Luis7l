using utils;
using cadeteria.models;
using System.Text.Json;

namespace persistencia
{
    public class AccesoADatosCadeteria
    {
        public Cadeteria obtener()
        {
            var datosCadeteria = ArchivosUtil.LeerArchivo("Resources/cadeteria.json").FirstOrDefault();

            if (string.IsNullOrWhiteSpace(datosCadeteria))
            {
                throw new Exception("No se leyeron bien los datos de de la cadeteria");
            }
            
            var cadeteria = JsonSerializer.Deserialize<Cadeteria>(datosCadeteria);

            if (cadeteria == null)
            {
                throw new Exception("ocurrio un error deserealizando la cadeteria de forma correcta");
            }
            
            return cadeteria;
        }
    }
}
