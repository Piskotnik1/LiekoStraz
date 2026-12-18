using System;

namespace LiekoStraz.Models
{
    // Jedna naplánovaná dávka lieku a informácia, či ju pacient užil.
    // Z týchto záznamov sa skladá denný plán aj história a štatistika dodržiavania liečby.
    public class ZaznamDavky
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid LiekId { get; set; }

        // Názov si odložíme aj sem, aby história dávala zmysel aj po vymazaní lieku.
        public string NazovLieku { get; set; } = "";
        public decimal Tablety { get; set; }

        // Kedy sa mal liek užiť.
        public DateTime Planovane { get; set; }

        // Či bol liek užitý a kedy.
        public bool Uzite { get; set; }
        public DateTime CasUzitia { get; set; }

        // Dávka je vynechaná, ak nebola užitá a od plánovaného času prešlo viac ako „tolerancia“ minút.
        public bool JeVynechana(DateTime teraz, int toleranciaMin)
        {
            return !Uzite && teraz > Planovane.AddMinutes(toleranciaMin);
        }

        // Či už je o dávke rozhodnuté (užitá alebo definitívne vynechaná) – iba také rátame do štatistík.
        public bool JeUzavreta(DateTime teraz, int toleranciaMin)
        {
            return Uzite || JeVynechana(teraz, toleranciaMin);
        }
    }
}
