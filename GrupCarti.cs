using System;
using System.Collections.Generic;
using System.Text;

namespace Joc_21
{
    public class GrupCarti 
    {
        protected List<Carte> carti = new List<Carte>();
       

        public void AdaugaCarte(Carte c)
        
        {
            carti.Add(c);
        }
    }
}