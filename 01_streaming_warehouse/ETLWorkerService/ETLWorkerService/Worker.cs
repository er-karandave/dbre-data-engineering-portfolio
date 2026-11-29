namespace ETLWorkerService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var fileNameAndPath = GetFileNameAndPath();
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }
                await Task.Delay(1000, stoppingToken);
            }
        }

        public Dictionary<string, List<string>> GetFileNameAndPath()
        {
            Dictionary<string,string> fileNameAndPath = new Dictionary<string, string>();
            string filePath = "D:\\DB\\2025";
            var files = Directory.GetDirectories(filePath);
            Dictionary<string, List<string>> directoryFile = new Dictionary<string, List<string>>();
            foreach(string file in files)
            {
                string currentFolder = Path.GetFileName(file);
                string currentPath = Path.GetFullPath(file);
                var currentPathSubDirectories = Directory.GetDirectories(currentPath);
                if(currentPathSubDirectories.Length > 0)
                {
                    foreach(string subDirectory in currentPathSubDirectories)
                    {
                        string subDirectoryName = Path.GetFileName(subDirectory);
                        string subDirectoryPath = Path.GetFullPath(subDirectory);
                        List<string> subDirectoryFiles = Directory.GetFiles(subDirectoryPath).ToList();
                        directoryFile.Add(subDirectoryName, subDirectoryFiles);
                        fileNameAndPath.Add(subDirectoryName,subDirectoryPath);
                    }
                }
                List<string> currenSubDirectoryFiles = Directory.GetFiles(currentPath).ToList();
                directoryFile.Add(currentFolder, currenSubDirectoryFiles);
                fileNameAndPath.Add(currentFolder,currentPath);
            }

            return directoryFile;
        }
    }
}
