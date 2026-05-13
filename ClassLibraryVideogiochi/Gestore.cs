using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ClassLibraryVideogiochi {
    public class Gestore {
        private BindingList<Videogioco> videogiochi;
        private BindingList<Autore> autori;

        public Gestore() { 
            videogiochi = new BindingList<Videogioco>();
            autori = new BindingList<Autore>();
        }

        public bool AddVideogioco(Videogioco v) {
            if (videogiochi.Contains(v)) return false;
            videogiochi.Add(v);
            return true;
        }

        public bool AddAutore(Autore a) {
            if (autori.Contains(a)) return false;
            autori.Add(a);
            return true;

        }

        public BindingList<Videogioco> Videogiochi { get => videogiochi; set => videogiochi = value; }
        public BindingList<Autore> Autori { get => autori; set => autori = value; }

        public static Gestore GetSampleData() {
            Gestore g = new Gestore();

            Videogioco v1 = new Videogioco("Civilization", 1988, "strategia", 0, true, "pic.jpg");
            Autore a1 = new Autore("Sid", "Mayer", "Medesano", new DateTime(1960, 3, 20));
            v1.AddAutore(a1);
            Videogioco v2 = new Videogioco("The secret of Monkey Island", 1990, "avventura grafica", 4, true, "");
            Videogioco v3 = new Videogioco("Eye of the Beholder", 1991, "GDR", 10, false, "");
            Autore a2 = new Autore("Cadel", "Evans", "Austra", DateTime.Today);
            v3.AddAutore(a2);
            v3.AddAutore(a1);
            g.AddVideogioco(v1);
            g.AddVideogioco(v2);
            g.AddVideogioco(v3);
            g.AddAutore(a1);
            g.AddAutore(a2);
            return g;
        }
    }
}
