namespace Otus.Delegates
{
    public class DirectoryWalker
    {
        public event EventHandler<FileArgs> FileFound;

        public void Walk(string path)
        {
            WalkDirectory(path);
        }

        private void WalkDirectory(string path)
        {
            string[] files;
            try
            {
                files = Directory.GetFiles(path);
            }
            catch (UnauthorizedAccessException)
            {
                // Нет доступа к каталогу
                return;
            }

            foreach (var file in files)
            {
                var args = new FileArgs(file);
                OnFileFound(args);
                if (args.Cancel)
                    return;
            }

            string[] directories;
            try
            {
                directories = Directory.GetDirectories(path);
            }
            catch (UnauthorizedAccessException)
            {
                return;
            }

            foreach (var dir in directories)
            {
                WalkDirectory(dir);
            }
        }

        protected virtual void OnFileFound(FileArgs e)
        {
            FileFound?.Invoke(this, e);
        }
    }

    public class FileArgs : EventArgs
    {
        public string FileName { get; }
        public bool Cancel { get; set; }

        public FileArgs(string fileName)
        {
            FileName = fileName;
            Cancel = false;
        }
    }
}
