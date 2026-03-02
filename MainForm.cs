namespace DivaSongIndexer;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void modsDirectoryBrowseButton_Click(object sender, EventArgs e)
    {
        string? selectedDirectoryPath = DirectoryHelper.PromptUserForModsDirectoryPath();
        if (selectedDirectoryPath != null)
        {
            modsDirectoryTextBox.Text = selectedDirectoryPath;
        }
    }

    private async void createSongIndexButton_Click(object sender, EventArgs e)
    {
        // validate user-supplied mods directory path
        string modsDirectoryPath = modsDirectoryTextBox.Text;
        if (Directory.Exists(modsDirectoryPath) == false)
        {
            // if directory does not exist, prompt for path again
            string? selectedModsDirectoryPath = DirectoryHelper.PromptUserForModsDirectoryPath();
            if (selectedModsDirectoryPath == null) 
            {
                return; // stop; do not create index
            }
            else
            {
                modsDirectoryPath = selectedModsDirectoryPath;
                modsDirectoryTextBox.Text = selectedModsDirectoryPath;
            }
        }

        try
        {
            await CreateSongIndex(modsDirectoryPath);
        }
        catch (Exception ex)
        {
            // show error message box
            string messageText = ex.Message;
            string messageCaption = "Error";
            MessageBoxButtons buttons = MessageBoxButtons.OK;
            MessageBoxIcon icon = MessageBoxIcon.Error;
            MessageBox.Show(messageText, messageCaption, buttons, icon);
        }
    }

    private async Task CreateSongIndex(string modsDirectoryPath)
    {
        PVData[][] pvDataCollections;

        try
        {
            // show loading spinner
            loadingSpinnerPictureBox.Visible = true;

            // note: use Task.Run to move work off of main thread (allows loading animation)
            pvDataCollections = await Task.Run(() => PVDataExtractor.GetAllPVDataFromModsDirectory(modsDirectoryPath));
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            // hide loading spinner
            loadingSpinnerPictureBox.Visible = false;
        }

        using (var indexViewerForm = new IndexViewerForm(pvDataCollections))
        {
            indexViewerForm.ShowDialog();
        }
    }

}
