using Microsoft.Win32;

namespace DivaSongIndexer;

internal class DirectoryHelper
{
    public static string? PromptUserForModsDirectoryPath()
    {
        string? dialogInitialDirectory = InferGameInstallDirectory();
        string dialogTitle = "Select Mods Folder";

        // show dialog and return result
        return PromptUserForDirectoryPath(dialogInitialDirectory, dialogTitle);
    }

    private static string? InferGameInstallDirectory()
    {
        string? inferredDirectory = null;

        // attempt to use game uninstall registry entry
        using (RegistryKey? key = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 1761390"))
        {
            var divaInstallLocation = key?.GetValue("InstallLocation") as string;
            if (divaInstallLocation != null)
            {
                inferredDirectory = divaInstallLocation;
            }
        }

        // if unable to infer from above
        if (inferredDirectory == null)
        {
            // attempt to use steam install path registry entry + default subdirectory names
            using (RegistryKey? key = Registry.LocalMachine.OpenSubKey(@"Software\WOW6432Node\Valve\Steam"))
            {
                var steamInstallLocation = key?.GetValue("InstallPath") as string;
                if (steamInstallLocation != null)
                {
                    inferredDirectory = Path.Join(steamInstallLocation, "steamapps", "common",
                        "Hatsune Miku Project DIVA Mega Mix Plus");
                }
            }

        }

        // if inferredDirectory is not valid, return null
        if (inferredDirectory == null || Directory.Exists(inferredDirectory) == false)
        {
            inferredDirectory = null;
        }

        return inferredDirectory;
    }

    public static string? PromptUserForOutputDirectoryPath()
    {
        string dialogInitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string dialogTitle = "Select Output Folder";

        // show dialog and return result
        return PromptUserForDirectoryPath(dialogInitialDirectory, dialogTitle);
    }

    private static string? PromptUserForDirectoryPath(string? dialogInitialDirectory, string? dialogTitle)
    {
        string? selectedPath = null;
        using (var folderBrowserDialog = new FolderBrowserDialog())
        {
            // set initial directory
            folderBrowserDialog.InitialDirectory = dialogInitialDirectory ?? "";

            // set description/title
            if (dialogTitle == null)
            {
                folderBrowserDialog.Description = "";
                folderBrowserDialog.UseDescriptionForTitle = false;
            }
            else
            {
                folderBrowserDialog.Description = dialogTitle;
                folderBrowserDialog.UseDescriptionForTitle = true;
            }

            // reset selected path (regardless if necessary) TODO: Delete
            //folderBrowserDialog.SelectedPath = "";

            // show dialog
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                selectedPath = folderBrowserDialog.SelectedPath;
            }
        }

        return selectedPath;
    }

    public static string GenerateOutputFileName()
    {
        return $"DivaSongIndexer_export_{DateTime.Now.ToString("yyyy-MM-ddTHH_mm_ss")}";
    }
}
