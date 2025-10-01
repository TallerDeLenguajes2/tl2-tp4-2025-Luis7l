using System;
using System.Collections.Generic;


using Microsoft.VisualBasic;
using System.Text.Json.Serialization;
namespace cadeteria.models;

    public class Cadete
    {
        private const float pagoPorPedidoEntregado = 500f;
        private int Id;
        private string Nombre;
        private string Telefono;
        public Cadete()
        {
            Id = -1;
            Nombre = "No especificado";
            Telefono = "No especificado";
        }
        public Cadete(int id, string nombre, string telefono)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Telefono = telefono;
        }
        [JsonPropertyName("Id")]
        public int id { get => Id; set => Id = value; }
        [JsonPropertyName("Nombre")]
        public string nombre { get => Nombre; set => Nombre = value; }
        [JsonPropertyName("Telefono")]
        public string telefono { get => Telefono; set => Telefono = value; }
    /*
      public List<Pedidos> ListadoPedidos { get; set; } = new List<Pedidos>();
      public Cliente cliente;



      public float JornalACobrar(int idCadete)
      {
          float precioPorPedido = 500f;
          return precioPorPedido * (ListadoPedidos?.Count(p => this.Id == idCadete) ?? 0);
      }

   */
    public override string ToString()
    {
        return $"CADETE: {id} - {Nombre} - {Telefono} ";
    }

    }
