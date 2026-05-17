using LexiconCollectionsRefactor.Helpers;

namespace LexiconCollectionsRefactor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            do
            {
                Menu.Display(HandleMenuResponse);
            }
            while (appIsRunning);
        }

        private static bool appIsRunning = true;

        private static void HandleMenuResponse(Menu.MenuSelections menuSelection)
        {
            switch (menuSelection)
            {
                case Menu.MenuSelections.CloseApp:
                    CloseApp();
                    break;
                case Menu.MenuSelections.List:
                    Console.WriteLine("\n\nListing vehicles...");
                    ConsoleHelper.GoBackOrCloseApp(closeApp: CloseApp);
                    break;
                case Menu.MenuSelections.Add:
                    Console.WriteLine("\n\nAdding vehicle...");
                    ConsoleHelper.GoBackOrCloseApp(closeApp: CloseApp);
                    break;
                case Menu.MenuSelections.Remove:
                    Console.WriteLine("\n\nRemoving vehicle...");
                    ConsoleHelper.GoBackOrCloseApp(closeApp: CloseApp);
                    break;
            }
        }

        private static void CloseApp()
        {
            Console.WriteLine("\n\nClosing application...");
            appIsRunning = false;
        }
    }
}
