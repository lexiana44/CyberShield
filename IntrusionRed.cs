using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberShield
{
    public class IntrusionRed : Alerta
    {
        public string IpOrigen { get; set; }

        public IntrusionRed(string codigo, string ipOrigen)
            : base(codigo)
        {
            IpOrigen = ipOrigen;
        }

        public override string DispararProtocolo()
        {
            return $"Código: {Codigo}. Bloqueando la IP {IpOrigen} y notificando al administrador.";
        }
    }
}