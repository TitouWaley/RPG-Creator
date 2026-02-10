using System.Collections.Generic;
using Avalonia.Media.Imaging;

namespace RpgCreator.Models
{
    public enum Rarete { Commun, Rare, Legendaire, Unique }

    public class Objet
    {
        public string Nom { get; set; } = string.Empty;
        public Rarete Rarete { get; set; }
        public string Type { get; set; } = string.Empty;
        public override string ToString() => $"{Nom} ({Type})";
    }

    // --- FACTIONS (Races) ---
    public abstract class RaceBase
    {
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int BonusVolonte { get; set; } = 0; // Ancien BonusInt
        public int BonusPuissance { get; set; } = 0; // Ancien BonusStr
        public Bitmap? Image { get; set; }
        public abstract List<string> ObtenirCompetencesRaciales(); 
    }

    public class Elyseen : RaceBase
    {
        public Elyseen() 
        { 
            Nom = "Elyséen"; 
            Description = "Serviteurs de la Lumière, vivant à Sanctum.";
            BonusVolonte = 2; 
        } 
        public override List<string> ObtenirCompetencesRaciales() => new List<string> { "Fureur de la lumière", "Protection divine" };
    }

    public class Asmodien : RaceBase
    {
        public Asmodien() 
        { 
            Nom = "Asmodien"; 
            Description = "Survivants des Ténèbres, vivant à Pandaemonium.";
            BonusPuissance = 2; 
        } 
        public override List<string> ObtenirCompetencesRaciales() => new List<string> { "Rage des ténèbres", "Griffes acérées" };
    }

    // --- ARCHETYPES (Classe Primaire) ---
    public class Archetype
    {
        public string Nom { get; set; } = string.Empty;
        public Bitmap? Image { get; set; }
        public List<ClasseBase> SousClasses { get; set; } = new List<ClasseBase>();
    }

    // --- CLASSES (Spécialisations - Daeva) ---
    public abstract class ClasseBase
    {
        public string Nom { get; set; } = string.Empty;
        public Bitmap? Image { get; set; }
        public abstract List<Objet> ObtenirInventaireDepart(); 
    }

    // 1. BRANCHE GUERRIER
    public class Gladiateur : ClasseBase
    {
        public Gladiateur() => Nom = "Gladiateur";
        public override List<Objet> ObtenirInventaireDepart() => new List<Objet> 
        { 
            new Objet { Nom = "Guisarme", Type = "Arme d'hast", Rarete = Rarete.Commun },
            new Objet { Nom = "Armure de Plates", Type = "Armure", Rarete = Rarete.Commun }
        };
    }
    public class Templier : ClasseBase
    {
        public Templier() => Nom = "Templier";
        public override List<Objet> ObtenirInventaireDepart() => new List<Objet> 
        { 
            new Objet { Nom = "Épée & Bouclier", Type = "Arme", Rarete = Rarete.Commun },
            new Objet { Nom = "Pierre de vie", Type = "Conso", Rarete = Rarete.Commun }
        };
    }

    // 2. BRANCHE ÉCLAIREUR
    public class Rodeur : ClasseBase
    {
        public Rodeur() => Nom = "Rôdeur";
        public override List<Objet> ObtenirInventaireDepart() => new List<Objet> 
        { 
            new Objet { Nom = "Arc Long", Type = "Arme", Rarete = Rarete.Commun },
            new Objet { Nom = "Piège Explosif", Type = "Compétence", Rarete = Rarete.Rare }
        };
    }
    public class Assassin : ClasseBase
    {
        public Assassin() => Nom = "Assassin";
        public override List<Objet> ObtenirInventaireDepart() => new List<Objet> 
        { 
            new Objet { Nom = "Dague x2", Type = "Arme", Rarete = Rarete.Commun },
            new Objet { Nom = "Poison", Type = "Conso", Rarete = Rarete.Commun }
        };
    }

    // 3. BRANCHE MAGE
    public class Sorcier : ClasseBase
    {
        public Sorcier() => Nom = "Sorcier";
        public override List<Objet> ObtenirInventaireDepart() => new List<Objet> 
        { 
            new Objet { Nom = "Grimoire", Type = "Livre", Rarete = Rarete.Rare },
            new Objet { Nom = "Robe en tissu", Type = "Armure", Rarete = Rarete.Commun }
        };
    }
    public class Spiritualiste : ClasseBase
    {
        public Spiritualiste() => Nom = "Spiritualiste";
        public override List<Objet> ObtenirInventaireDepart() => new List<Objet> 
        { 
            new Objet { Nom = "Orbe", Type = "Arme", Rarete = Rarete.Commun },
            new Objet { Nom = "Esprit de Feu", Type = "Invocation", Rarete = Rarete.Rare }
        };
    }

    // 4. BRANCHE PRÊTRE
    public class Clerc : ClasseBase
    {
        public Clerc() => Nom = "Clerc";
        public override List<Objet> ObtenirInventaireDepart() => new List<Objet> 
        { 
            new Objet { Nom = "Masse & Bouclier", Type = "Arme", Rarete = Rarete.Commun },
            new Objet { Nom = "Racine de traitement", Type = "Conso", Rarete = Rarete.Commun }
        };
    }
    public class Aede : ClasseBase
    {
        public Aede() => Nom = "Aède";
        public override List<Objet> ObtenirInventaireDepart() => new List<Objet> 
        { 
            new Objet { Nom = "Bâton", Type = "Arme", Rarete = Rarete.Commun },
            new Objet { Nom = "Mantra de Victoire", Type = "Buff", Rarete = Rarete.Rare }
        };
    }
}