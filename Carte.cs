using System;
using System.Collections.Generic;
using System.Text;

namespace Joc_21 
{
    
    public enum Culoare 
    {
        Inima,
        Romb,
        Trefla,
        Pica
    }

    public enum Valoare 
    {
        Doi = 2, Trei = 3, Patru = 4, Cinci = 5, Sase = 6, Sapte = 7, Opt = 8, Noua = 9, Zece = 10,
        Valet = 12, Dama = 13, Popa = 14, As = 11
    }

    public class Carte 
    {
        public Culoare Culoare { get; set; }
        public Valoare Valoare { get; set; }

        public Carte(Culoare culoare, Valoare valoare)
        {
            this.Culoare = culoare;
            this.Valoare = valoare;
        }

        public int Punctaj
        {
            get
            {
                if ((int)Valoare <= 10) return (int)Valoare; 
                if (Valoare == Valoare.As) return 11;        
                return 10;
                
            }
        }
    }
}