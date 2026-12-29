using Microsoft.VisualBasic.FileIO;

namespace CommitExplorer {

    internal static class RecycleBin {

        internal static void Send(string path) {
            FileSystem.DeleteFile(path, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
        }
    }
}
