using LexiconCollectionsRefactor.Entities.Vehicles;
using LexiconCollectionsRefactor.Helpers;
using System.ComponentModel.DataAnnotations;

namespace LexiconCollectionsRefactor.App
{
    public class Menu()
    {
        public enum MenuSelections
        {
            [Display(Name = "Close application")]
            CloseApp,
            [Display(Name = "List vehicles in garage")]
            List,
            [Display(Name = "Add vehicle to garage")]
            Add,
            [Display(Name = "Remove vehicle from garage")]
            Remove,
            [Display(Name = "Populate garage")]
            Populate,
            [Display(Name = "Save vehicles to file")]
            Save
        }

        public enum SubMenuSelections
        {
            [Display(Name = "All")]
            All,
            [Display(Name = "By vehicle type")]
            ByType,
            [Display(Name = "By registration number")]
            ByRegNo,
            [Display(Name = "By property")]
            ByProperty
        }

        public static void Display(out MenuSelections userMenuSelection)
        {
            Console.Clear();
            ConsoleHelper.DisplayWithDivider(["Garage", "Welcome to the main menu", "Please select an option:"]);
            List<(string, MenuSelections)> menuSelections = Enum.GetValues<MenuSelections>().Cast<MenuSelections>().Select(x => (x.GetDisplayName(), x)).ToList();
            userMenuSelection = ConsoleHelper.KeyboardConsoleSelection("", menuSelections, ConsoleHelper.Directions.column);
        }

        public static void DisplayListSubMenu(out SubMenuSelections userSubMenuSelection)
        {
            Console.Clear();
            ConsoleHelper.DisplayWithDivider(["List:"]);
            List<(string, SubMenuSelections)> subMenuSelections = Enum.GetValues<SubMenuSelections>().Cast<SubMenuSelections>().Select(x => (x.GetDisplayName(), x)).ToList();
            userSubMenuSelection = ConsoleHelper.KeyboardConsoleSelection("", subMenuSelections, ConsoleHelper.Directions.column);
        }
    }
}
