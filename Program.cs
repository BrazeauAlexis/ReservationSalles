using System.Text;
using ReservationSalles.Donnees;
using ReservationSalles.Interface;

// Affichage et saisie des accents dans la console Windows.
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var depot = new DepotDonnees();
var menu = new MenuConsole(depot);
menu.Demarrer();
