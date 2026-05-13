using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ClassLibraryVideogiochi {
    public class Videogioco {
        private string nome;
        private int anno;
        private string genere;
        private int etaMin;
        private bool disponibile;
        private string pathImmagine;
        private BindingList<Autore> autori;

        public Videogioco(string nome, int anno, string genere, int etaMin, bool disponibile, string pathImmagine) {
            this.nome = nome;
            this.anno = anno;
            this.genere = genere;
            this.etaMin = etaMin;
            this.disponibile = disponibile;
            this.pathImmagine = pathImmagine;
            this.autori = new BindingList<Autore>();
        }

        public BindingList<Autore> Autori { get => autori; }
        public string Nome { get => nome; set => nome = value; }
        public int Anno { get => anno; set => anno = value; }
        public string Genere { get => genere; set => genere = value; }
        public int EtaMin { get => etaMin; set => etaMin = value; }
        public bool Disponibile { get => disponibile; set => disponibile = value; }
        public string PathImmagine { get => pathImmagine; set => pathImmagine = value; }

        public bool AddAutore(Autore autore) {
            if (autori.Contains(autore)) return false;
            autori.Add(autore);
            autore.AddVideogioco(this);
            return true;
        }

        public static BindingList<Videogioco> GetSampleData() {
            return new BindingList<Videogioco>() {
                new Videogioco("Civilization", 1988, "strategia", 0, true, "pic.jpg"),
                new Videogioco("The Secret of Monkey Island", 1999, "avventura grafica", 4, true, ""),
                new Videogioco("Eye of the Beholder", 1991, "GDR", 10, false, ""),
            };
        }
    }
}
