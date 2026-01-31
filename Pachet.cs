using System;
using System.Collections.Generic;
using System.Text;

namespace Joc_21
{
    public class Pachet : GrupCarti 
    {
        public Pachet()
        {
           
            foreach (Culoare c in Enum.GetValues(typeof(Culoare)))
            {
                foreach (Valoare v in Enum.GetValues(typeof(Valoare)))
                {
                    carti.Add(new Carte(c, v));
                  
                }
            }
        }

        public void Amesteca()
        {
            Random r = new Random();
            for (int i = 0; i < carti.Count; i++)
            {
                int indexRandom = r.Next(carti.Count);
              
                Carte temp = carti[i];
                carti[i] = carti[indexRandom];
                carti[indexRandom] = temp;
            }
        }

        public Carte ImparteCarte()
        
        {
            if (carti.Count > 0)
            {
                Carte carteDeDat = carti[0];
                carti.RemoveAt(0);
                return carteDeDat;
                
                
            }
            return null;
        }
    }
}