namespace DivaSongIndexer;

public partial class IndexViewerForm : Form
{
    public IndexViewerForm(PVData[][] pvDataCollections)
    {
        InitializeComponent();
        //var mockPVDataCollection1 = GetMockPVDataCollection(10);
        //var mockPVDataCollection2 = GetMockPVDataCollection(15);


        //PVData[] allPVDataCollectionsFlat = mockPVDataCollection1.Concat(mockPVDataCollection2).ToArray();
        pvDataPreviewDataGridView.DataSource = FlattenPVDataCollections(pvDataCollections);
    }

    private PVData[] FlattenPVDataCollections(PVData[][] pvDataCollections)
    {
        var flatPVDataList = new List<PVData>();
        foreach (var pvDataColl in pvDataCollections)
        {
            foreach (var pvData in pvDataColl)
            {
                flatPVDataList.Add(pvData);
            }
        }
        
        return flatPVDataList.ToArray();
    }

    private PVData[] GetMockPVDataCollection(int collectionSize=10)
    {
        var mockDataCollection = new PVData[collectionSize];
        var rand = new Random();

        string mainSource = $"Source{rand.Next(1000, 10000)}";

        for (int i = 0; i < collectionSize; i++)
        {
            mockDataCollection[i] = new PVData() { 
                ID = i, 
                Name = $"Name{i}", 
                NameEN = $"NameEN{i}",
                Source = mainSource,
                Artist = $"Artist{i}",
                ArtistEN = $"ArtistEN{i}",
                DifficultyEasy = rand.Next(1, 3),
                DifficultyNormal = rand.Next(3, 5),
                DifficultyHard = rand.Next(6, 8),
                DifficultyEX = rand.Next(7, 10),
                DifficultEXEX = rand.Next(8, 10),
            };
        }

        return mockDataCollection;
    }

    private async Task WIP_ExportSongIndex()
    {
        //string outputFilePath = Path.Join(outputDirectoryPath, DirectoryHelper.GenerateOutputFileName());
        //await CsvPVDataExporter.OutputPVDataToFile(outputFilePath, pvData);
    }
}
