using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging; 
using Avalonia;
using Avalonia.Platform; 
using RpgCreator.Models; 
using System;
using System.Collections.Generic;
using System.Linq; 
using System.IO;

namespace RpgCreator
{
    // Petite classe interne pour l'objet bonus
    public class ArtefactBonus
    {
        public string Nom { get; set; } = "";
        public string Description { get; set; } = "";
    }

    public partial class MainWindow : Window
    {
        private List<RaceBase> _racesDisponibles = null!;
        private List<Archetype> _archetypesDisponibles = null!; 
        
        // Liste pour l'aléatoire
        private List<ArtefactBonus> _artefactsDisponibles = null!;
        private ArtefactBonus? _artefactObtenu = null;

        private int _indexPageActuelle = 0;
        private Control[] _pages = null!; 

        private int _reservePoints = 0;
        private int _reserveBase = 0;
        private bool _enMiseAJour = false; 

        public MainWindow()
        {
            InitializeComponent(); 
            InitialiserDonnees();
            InitialiserPages(); 
            
            if (NumPuissance != null) NumPuissance.IsEnabled = false;
            if (NumVolonte != null) NumVolonte.IsEnabled = false;
            if (NumAgilite != null) NumAgilite.IsEnabled = false;
        }

        private void InitialiserDonnees()
        {
            // 1. FOND ECRAN
            try 
            {
                var uri = new Uri("avares://RpgCreator/Assets/AionBackground.png");
                using (var stream = AssetLoader.Open(uri))
                {
                    var bitmap = new Bitmap(stream);
                    this.Background = new ImageBrush(bitmap) { Stretch = Stretch.UniformToFill, Opacity = 0.9 };
                }
            }
            catch { Console.WriteLine("Erreur fond écran"); }

            // 2. FACTIONS
            _racesDisponibles = new List<RaceBase> { new Elyseen(), new Asmodien() };

            // 3. ARCHETYPES
            _archetypesDisponibles = new List<Archetype>
            {
                new Archetype { Nom = "Guerrier", SousClasses = new List<ClasseBase> { new Gladiateur(), new Templier() } },
                new Archetype { Nom = "Éclaireur", SousClasses = new List<ClasseBase> { new Rodeur(), new Assassin() } },
                new Archetype { Nom = "Mage", SousClasses = new List<ClasseBase> { new Sorcier(), new Spiritualiste() } },
                new Archetype { Nom = "Prêtre", SousClasses = new List<ClasseBase> { new Clerc(), new Aede() } }
            };

            // 4. ARTEFACTS (NOUVEAU)
            _artefactsDisponibles = new List<ArtefactBonus>
            {
                new ArtefactBonus { Nom = "Pierre Divine de Silence", Description = "Une pierre rare qui empêche la magie." },
                new ArtefactBonus { Nom = "Sérum de Vie Supérieur", Description = "Restaure instantanément la santé." },
                new ArtefactBonus { Nom = "Fragment de l'Abysse", Description = "Un éclat pulsant d'énergie obscure." },
                new ArtefactBonus { Nom = "Parchemin de Course", Description = "Augmente la vitesse de déplacement." },
                new ArtefactBonus { Nom = "Pierre de Mana : Critique", Description = "Augmente les chances de coups critiques." },
                new ArtefactBonus { Nom = "Anneau de l'Initié", Description = "Un bijou simple mais ancien." }
            };

            if (ListeSelectionRace != null) ListeSelectionRace.ItemsSource = _racesDisponibles;
            if (ListeSelectionArchetype != null) ListeSelectionArchetype.ItemsSource = _archetypesDisponibles;

            // Charger les images par défaut
            ChargerImageLocale(_racesDisponibles[0], "Elyseen.png");
            ChargerImageLocale(_racesDisponibles[1], "Asmodien.png");
            ChargerImageLocale(_archetypesDisponibles[0], "GuerrierElyseen.png");
            ChargerImageLocale(_archetypesDisponibles[1], "EclaireurElyseen.png");
            ChargerImageLocale(_archetypesDisponibles[2], "MageElyseen.png");
            ChargerImageLocale(_archetypesDisponibles[3], "PretreElyseen.png");
        }

        private string NettoyerNomFichier(string entree)
        {
            if (string.IsNullOrEmpty(entree)) return "";
            return entree.Replace("é", "e").Replace("É", "E")
                         .Replace("è", "e").Replace("È", "E")
                         .Replace("ê", "e").Replace("Ê", "E")
                         .Replace("ô", "o").Replace("Ô", "O")
                         .Replace("à", "a").Replace("À", "A")
                         .Replace(" ", ""); 
        }

        private void MettreAJourImagesClassePourRace(string nomRace)
        {
            string raceNettoyee = NettoyerNomFichier(nomRace); 
            foreach (var archetype in _archetypesDisponibles)
            {
                string archNettoye = NettoyerNomFichier(archetype.Nom);
                ChargerImageLocale(archetype, $"{archNettoye}{raceNettoyee}.png");
                foreach (var sousClasse in archetype.SousClasses)
                {
                    string classeNettoyee = NettoyerNomFichier(sousClasse.Nom);
                    ChargerImageLocale(sousClasse, $"{classeNettoyee}{raceNettoyee}.png");
                }
            }
        }

        private void ChargerImageLocale(object modele, string nomFichier)
        {
            try 
            {
                var uri = new Uri($"avares://RpgCreator/Assets/{nomFichier}");
                using (var stream = AssetLoader.Open(uri))
                {
                    var bitmap = new Bitmap(stream);
                    if (modele is RaceBase r) r.Image = bitmap;
                    if (modele is Archetype a) a.Image = bitmap;
                    if (modele is ClasseBase c) c.Image = bitmap;
                }
            }
            catch { Console.WriteLine($"[MANQUANT] : {nomFichier}"); }
        }

        private void InitialiserPages()
        {
            if (PageIdentite != null && PageRace != null && PageClasse != null && PageStats != null && PageHeritage != null && PageFinale != null)
            {
                _pages = new Control[] { PageIdentite, PageRace, PageClasse, PageStats, PageHeritage, PageFinale };
                MettreAJourNavigation();
            }
        }

        // --- NAVIGATION ---
        private void SurClicSuivant(object? sender, RoutedEventArgs e)
        {
            if (!PeutAvancer()) return;
            if (_indexPageActuelle < _pages.Length - 1) { _indexPageActuelle++; MettreAJourNavigation(); }
        }
        private void SurClicRetour(object? sender, RoutedEventArgs e)
        {
            if (_indexPageActuelle > 0) { _indexPageActuelle--; MettreAJourNavigation(); }
        }

        private bool PeutAvancer()
        {
            switch (_indexPageActuelle)
            {
                case 0: return !string.IsNullOrWhiteSpace(SaisieNom?.Text); // Nom
                case 1: return ListeSelectionRace?.SelectedItem != null;    // Race
                case 2: return ListeSelectionClasse?.SelectedItem != null;  // Classe
                case 3: return int.Parse(TxtPointsReserve?.Text ?? "0") >= 0 && NumPuissance?.IsEnabled == true; // Stats
                case 4: return _artefactObtenu != null; // Artefact
                default: return true;
            }
        }

        private void MettreAJourNavigation()
        {
            if (_pages == null) return;
            foreach (var p in _pages) p.IsVisible = false;
            _pages[_indexPageActuelle].IsVisible = true;
            if (BtnRetour != null) BtnRetour.IsEnabled = _indexPageActuelle > 0;
            if (BtnSuivant != null) BtnSuivant.IsVisible = _indexPageActuelle < _pages.Length - 1;
            if (_indexPageActuelle == _pages.Length - 1) MettreAJourApercu();
        }

        // --- EVENEMENTS LOGIQUES ---

        public void SurChangementNom(object? sender, TextChangedEventArgs e) { }

        public void SurChangementArchetype(object? sender, SelectionChangedEventArgs e)
        {
            if (ListeSelectionArchetype == null || ListeSelectionClasse == null) return;
            var arch = ListeSelectionArchetype.SelectedItem as Archetype;
            if (arch == null) return;
            ListeSelectionClasse.ItemsSource = arch.SousClasses;
            ListeSelectionClasse.SelectedItem = null;
        }

        public void SurChangementRace(object? sender, SelectionChangedEventArgs e)
        {
            if (ListeSelectionRace == null || TxtBonusRace == null || ListeSelectionArchetype == null) return;
            var raceSelectionnee = ListeSelectionRace.SelectedItem as RaceBase;
            if (raceSelectionnee == null) return;

            TxtBonusRace.Text = $"Bonus : +{raceSelectionnee.BonusPuissance} PUI, +{raceSelectionnee.BonusVolonte} VOL";
            MettreAJourImagesClassePourRace(raceSelectionnee.Nom);

            var selectionActuelle = ListeSelectionArchetype.SelectedItem;
            ListeSelectionArchetype.ItemsSource = null;
            ListeSelectionClasse.ItemsSource = null;
            ListeSelectionArchetype.ItemsSource = _archetypesDisponibles;
            
            if (selectionActuelle != null)
            {
                 ListeSelectionArchetype.SelectedItem = selectionActuelle;
                 if (selectionActuelle is Archetype arch) ListeSelectionClasse.ItemsSource = arch.SousClasses;
            }
        }

        public void SurChangementClasse(object? sender, SelectionChangedEventArgs e) { }

        // --- GESTION DES DÉS ---
        public void SurClicLancerDes(object? sender, RoutedEventArgs e)
        {
            if (NumPuissance == null || NumVolonte == null || NumAgilite == null || TxtErreur == null) return;

            if (BtnLancerDes != null)
            {
                BtnLancerDes.IsEnabled = false;
                BtnLancerDes.Content = "✧ FLUX D'ÉTHER STABILISÉ ✧";
            }

            Random rnd = new Random();
            _reserveBase = rnd.Next(15, 26);
            _reservePoints = _reserveBase;
            _enMiseAJour = true;
            NumPuissance.Value = 1; NumVolonte.Value = 1; NumAgilite.Value = 1;
            NumPuissance.IsEnabled = NumVolonte.IsEnabled = NumAgilite.IsEnabled = true;
            _enMiseAJour = false;
            TxtErreur.Text = "";
            MettreAJourAffichagePoints();
        }

        public void SurChangementStats(object? sender, NumericUpDownValueChangedEventArgs e)
        {
            if (_enMiseAJour) return; 
            if (NumPuissance == null || NumVolonte == null || NumAgilite == null || TxtPointsReserve == null || TxtErreur == null) return;
            
            int p = (int)(NumPuissance.Value ?? 1);
            int v = (int)(NumVolonte.Value ?? 1);
            int a = (int)(NumAgilite.Value ?? 1);
            
            int cout = (p + v + a) - 3;
            int reste = _reserveBase - cout;

            if (reste < 0)
            {
                _enMiseAJour = true;
                var controle = sender as NumericUpDown;
                if (controle != null) controle.Value = e.OldValue;
                TxtErreur.Text = "Plus assez d'Éther !"; 
                TxtErreur.Foreground = Avalonia.Media.Brushes.OrangeRed;
                _enMiseAJour = false;
            }
            else
            {
                TxtPointsReserve.Text = reste.ToString();
                TxtErreur.Text = ""; 
                TxtPointsReserve.Foreground = Avalonia.Media.Brushes.DeepSkyBlue; 
            }
        }

        private void MettreAJourAffichagePoints() { if (TxtPointsReserve != null) TxtPointsReserve.Text = _reservePoints.ToString(); }

        // --- NOUVEAU : GESTION ARTEFACT ALEATOIRE ---
        public void SurClicArtefact(object? sender, RoutedEventArgs e)
        {
            if (TxtNomArtefact == null || TxtDescArtefact == null || BtnArtefact == null) return;

            Random rnd = new Random();
            int index = rnd.Next(_artefactsDisponibles.Count);
            _artefactObtenu = _artefactsDisponibles[index];

            // Affichage
            TxtNomArtefact.Text = _artefactObtenu.Nom;
            TxtDescArtefact.Text = _artefactObtenu.Description;
            TxtNomArtefact.Foreground = Brushes.Gold;

            // Bloquer le bouton (Une seule tentative)
            BtnArtefact.IsEnabled = false;
            BtnArtefact.Content = "✧ ARTEFACT LIÉ À VOTRE ÂME ✧";
        }

        // --- EXPORT ET FINAL ---
        public void SurClicExportImage(object? sender, RoutedEventArgs e)
        {
            try 
            {
                var cible = this.FindControl<Border>("BordureApercu");
                if (cible != null)
                {
                    var taillePixel = new PixelSize((int)(cible.Bounds.Width * 1.5), (int)(cible.Bounds.Height * 1.5));
                    var bitmap = new RenderTargetBitmap(taillePixel, new Vector(144, 144));
                    bitmap.Render(cible);
                    bitmap.Save($"Daeva_{SaisieNom?.Text ?? "Inconnu"}_{DateTime.Now:HHmmss}.png");
                    if(TxtErreur != null) { TxtErreur.Foreground = Avalonia.Media.Brushes.LightGreen; TxtErreur.Text = "Données Sauvegardées."; }
                }
            }
            catch (Exception ex) { if(TxtErreur != null) { TxtErreur.Foreground = Avalonia.Media.Brushes.Red; TxtErreur.Text = ex.Message; } }
        }

        private void MettreAJourApercu()
        {
            if (ApercuNom == null || SaisieNom == null || ListeSelectionRace == null || ListeSelectionClasse == null) return;
            string nom = SaisieNom.Text ?? "Inconnu";
            var race = ListeSelectionRace.SelectedItem as RaceBase;
            var classe = ListeSelectionClasse.SelectedItem as ClasseBase;
            
            ApercuNom.Text = nom;
            if (race != null)
            {
                string nomClasse = classe != null ? classe.Nom : "Initié";
                ApercuRaceClasse.Text = $"{race.Nom} | {nomClasse}";
                
                int bp = (NumPuissance != null) ? (int)(NumPuissance.Value ?? 1) : 1;
                int bv = (NumVolonte != null) ? (int)(NumVolonte.Value ?? 1) : 1;
                int ba = (NumAgilite != null) ? (int)(NumAgilite.Value ?? 1) : 1;
                ValPuissance.Text = (bp + race.BonusPuissance).ToString();
                ValVolonte.Text = (bv + race.BonusVolonte).ToString();
                ValAgilite.Text = ba.ToString();
                
                ListeCompetences.ItemsSource = new List<string>(race.ObtenirCompetencesRaciales());
                
                // --- CORRECTION ICI ---
                var inventaireComplet = new List<string>();
                
                if (classe != null) 
                {
                    // Nous convertissons chaque objet en string pour éviter l'erreur CS1503
                    inventaireComplet.AddRange(classe.ObtenirInventaireDepart().Select(i => i.ToString()));
                }
                
                // On ajoute l'artefact gagné s'il existe
                if (_artefactObtenu != null)
                {
                    inventaireComplet.Add($"★ {_artefactObtenu.Nom} (Héritage)");
                }

                ListeInventaire.ItemsSource = inventaireComplet;
            }
        }
    }
}