using System.ComponentModel.DataAnnotations;
using LexiconCollectionsRefactor.Helpers;

namespace LexiconCollectionsRefactor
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
            Remove
        }

        public static void Display(Action<MenuSelections> callback)
        {
            Console.Clear();
            ConsoleHelper.DisplayWithDivider(["Garage", "Welcome to the main menu", "Please select an option:"]);
            List<(string, MenuSelections)> menuSelections = new List<(string, MenuSelections)>();
            foreach (MenuSelections menuSelection in Enum.GetValues(typeof(MenuSelections)))
            {
                menuSelections.Add((menuSelection.GetDisplayName(), menuSelection));
            }

            MenuSelections userMenuSelection = ConsoleHelper.KeyboardConsolSelection("", menuSelections, ConsoleHelper.Directions.column);

            callback(userMenuSelection);
        }
    }
}
