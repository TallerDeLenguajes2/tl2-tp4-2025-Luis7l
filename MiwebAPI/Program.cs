using cadeteria.models;
using persistencia;

internal class Program
{
    public static Cadeteria? cadeteria;


    private static void Main(string[] args)
    {
        /*
                // Cargo los datos de la cadeteria
                try
                {
                    AccesoDatos accesoDatos = new AccesoJson();
                    cadeteria = accesoDatos.CrearCadeteria();
                    cadeteria.listadoCadetes = accesoDatos.CrearCadetes();
                }
                catch (Exception e)
                {
                    System.Console.WriteLine($"ERROR CARGANDO LOS DATOS DE LA CADETERIA: {e.Message}");
                    Environment.Exit(-1);
                }

                // Inserto pedidos de prueba para testear el endpoint GetPedidos
                var pedidoA = new Pedidos("Test observacion 1", new Cliente("luchito tontin",
                                                                           "no voy a poner mi direc loco",
                                                                           "3213123",
                                                                           "no sé loco "));
                cadeteria.TomarPedido(pedidoA);

                var pedidoB = new Pedidos("Test observacion 2", new Cliente("luchito giminez",
                                                                           "no voy a poner mi direc loco",
                                                                           "2131331",
                                                                           "no sé loco "));
                pedidoB.Estado = Estado.COMPLETADO;
                cadeteria.TomarPedido(pedidoB);
                cadeteria.AsignarCadete(cadeteria.listadoCadetes[1], pedidoB);

        */

        try
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
        catch (Exception Ex)
        {
            Console.WriteLine($"Error log:{Ex.Message}");
        }
    }
}
