using System.Collections.Generic;

namespace LiekoStraz.Models
{
    // Údaje o pacientovi – tlačia sa na kartu liekov (pre lekára alebo záchranárov).
    public class Pacient
    {
        public string Meno { get; set; } = "";
        public string Alergie { get; set; } = "";
        public string Kontakt { get; set; } = "";
    }

    // Všetko, čo si aplikácia pamätá medzi spusteniami (ukladá sa do súboru XML).
    public class UlozeneData
    {
        public List<Liek> Lieky { get; set; } = new List<Liek>();
        public List<ZaznamDavky> Zaznamy { get; set; } = new List<ZaznamDavky>();
        public Pacient Pacient { get; set; } = new Pacient();

        // Či sa má pri pripomienke prehrať zvuk.
        public bool Zvuk { get; set; } = true;

        // Po koľkých minútach od plánovaného času sa neužitá dávka považuje za vynechanú.
        public int ToleranciaMin { get; set; } = 60;
    }
}
