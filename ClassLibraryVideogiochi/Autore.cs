using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ClassLibraryVideogiochi {
    public class Autore {
        private string nome;
        private string cognome;
        private string luogoNascita;
        private DateTime dataNascita;
        private BindingList<Videogioco> videogiochi;

        public Autore(string nome, string cognome, string luogoNascita, DateTime dataNascita) {
            this.nome = nome;
            this.cognome = cognome;
            this.luogoNascita = luogoNascita;
            this.dataNascita = dataNascita;
            this.videogiochi = new BindingList<Videogioco>();
        }

        public string Nome { get => nome; }
        public string Cognome { get => cognome; }
        public string LuogoNascita { get => luogoNascita; }
        public DateTime DataNascita { get => dataNascita; }
        public BindingList<Videogioco> Videogiochi { get => videogiochi; }

        public bool AddVideogioco(Videogioco videogioco) {
            if (videogiochi.Contains(videogioco)) return false;
            videogiochi.Add(videogioco);
            return true;
        }
    }
}
