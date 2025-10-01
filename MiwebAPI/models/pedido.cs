using System;
using System.Reflection.Metadata;
using System.Security.AccessControl;

namespace cadeteria.models;
    public class Pedidos
    {
        private static int contadorPedidos = 2000; // 🔹 empieza en 2000 y se incrementa solo

        private int Nro;
        private string Obs;
        private Cliente cliente;
        private Cadete CadeteAsignado;
        private Estado estado;


        

        public Pedidos(string obs, Cliente cliente)
        {
            Nro = ++contadorPedidos;
            estado = Estado.PENDIENTE;
            CadeteAsignado = new Cadete();
            this.Obs = obs;
            this.cliente = cliente;

        }
        public int Numero { get => Nro; set => Nro = value; }
        public Estado Estado { get => estado; set => estado = value; }
        public Cadete Cadete { get => CadeteAsignado; set => CadeteAsignado = value; }
  
        public string VerDatosCliente()
        {
            return $"*** CLIENTE ASOCIADO AL PEDIDO NRO. {Nro} *** \n{cliente}";
        }

        public string VerDireccionCliente()
        {
            return $"Pedido NRO. {Nro} - Dirección del cliente: {cliente.Direccion}";
        }

        public override string ToString()
        {
            return $"PEDIDO NRO. {Nro} - Obs.: {Obs} - Cliente: {cliente.Nombre} - Cadete asignado: {(CadeteAsignado == null ? "NINGUNO" : Cadete.nombre)} - Estado: {estado}";
        }
    }
