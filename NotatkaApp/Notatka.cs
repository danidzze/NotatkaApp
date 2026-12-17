using System;
using System.Collections.Generic;
using System.Text;

namespace NotatkaApp;
    public class Notatka
    {
        public string Tytul { get; set; }
        public string Tresc { get; set; }
        public bool Wazna { get; set; }

        public Notatka(string tytul, string tresc)
        {
            Tytul = tytul;
            Tresc = tresc;
            Wazna = false;
        }
    }
