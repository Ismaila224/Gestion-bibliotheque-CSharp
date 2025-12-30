using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_bibliotheque
{
    public class Emprunt
    {
        public String nomEmprunteur { get; set; }
        public DateTime dateEmprunt { get; set; }
        public Livre livreEmprunte { get; set; }

    }
}
