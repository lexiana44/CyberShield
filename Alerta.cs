using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberShield
{
    public class Alerta
    {
        private string _codigo;

        public string Codigo
        {
            get { return _codigo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _codigo = "ALERTA-SIN-CODIGO";
                }
                else
                {
                    _codigo = value;
                }
            }
        }

        public Alerta(string codigo)
        {
            Codigo = codigo;
        }

        public virtual string DispararProtocolo()
        {
            return $"Se activó el protocolo general para la alerta {Codigo}.";
        }
    }
}