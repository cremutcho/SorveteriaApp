using System;
using System.Collections.Generic;

namespace SorveteriaApp.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public DateTime Data { get; set; }
        public decimal Total { get; set; }
        public List<PedidoItem> Itens { get; set; }
    }
}
