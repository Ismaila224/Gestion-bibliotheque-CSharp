using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_bibliotheque
{
    public class Livre
    {
        public int  ISBN { get; set; } 
        public String titre {  get; set; }
        public String auteur { get; set; }
        public bool disponible { get; set; }
    }
}
