using System;
using System.Collections.Generic;
using System.Text;

namespace Joc_21

{
    public class Mana : GrupCarti
    {
        
        public List<Carte> Carti
       
        {
            get { return carti; }
        }

        public int CalculeazaPunctaj()
       
        {
            int punctaj = 0;
            int numarAsi = 0;

            foreach (Carte c in carti)
            {
                punctaj += c.Punctaj;
                if (c.Valoare == Valoare.As)
                
                {
                    numarAsi++;
                  
                }
            }
           
            while (punctaj > 21 && numarAsi > 0)
            {
            
                punctaj -= 10;
                numarAsi--;
            }

            return punctaj;
        }
    }
}