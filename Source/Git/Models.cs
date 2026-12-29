using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CommitExplorer.Git {

    internal sealed class Commit {
        internal string Hash { get; init; }
        internal string[] Parents { get; init; } = Array.Empty<string>();
        internal string Author { get; init; } = "";
        internal string Email { get; init; } = "";
        // the time in the author's own time zone
        internal DateTimeOffset Date { get; init; }
        internal string Subject { get; init; } = "";
        internal GraphRow Graph { get; set; }

        // The row above the newest commit that stands for changes that aren't committed yet.
        internal bool IsWorkingFolder => Hash == null;
        internal string ShortHash => Hash == null ? "" : Hash.Substring(0, Math.Min(8, Hash.Length));
    }

    internal enum ReferenceKind { Branch, RemoteBranch, Tag }

    internal sealed class Reference {
        internal ReferenceKind Kind { get; init; }
        internal string FullName { get; init; }
        internal string Name { get; init; }
        internal string Hash { get; init; }
        // a remote-tracking branch such as origin/master, or an empty string
        internal string Upstream { get; init; } = "";
        // where the upstream branch is on the remote, such as origin and refs/heads/master
        internal string UpstreamRemote { get; init; } = "";
        internal string UpstreamReference { get; init; } = "";
        internal bool UpstreamGone { get; init; }
        internal int Ahead { get; init; }
        internal int Behind { get; init; }
        internal bool IsCurrent { get; init; }
        internal string Remote { get; init; } = "";

        // what Git calls it in the message of a merge
        internal string Description => (Kind == ReferenceKind.Branch ? "branch '" : Kind == ReferenceKind.Tag ? "tag '" : "remote-tracking branch '") + Name + "'";
        internal string NameOnRemote => Remote.Length > 0 ? Name.Substring(Remote.Length + 1) : Name;
    }

    internal sealed class Stash {
        internal string Hash { get; init; }
        internal int Index { get; init; }
        internal DateTimeOffset Date { get; init; }
        internal string Description { get; init; }
    }

    internal enum OperationKind { None, Rebase, Merge, CherryPick, Revert }

    // An operation that Git stopped in the middle, usually because of conflicts.
    internal sealed class PendingOperation {
        internal static readonly PendingOperation None = new PendingOperation();

        internal OperationKind Kind { get; init; }
        internal int Step { get; init; }
        internal int Steps { get; init; }
        internal string Branch { get; init; } = "";

        internal bool Exists => Kind != OperationKind.None;
        internal bool CanSkip => Kind == OperationKind.Rebase || Kind == OperationKind.CherryPick || Kind == OperationKind.Revert;
    }

    internal sealed class RepositoryState {
        internal string Fingerprint { get; init; }
        internal List<Commit> Commits { get; init; }
        internal List<Reference> References { get; init; }
        internal List<Stash> Stashes { get; init; }
        internal List<string> Remotes { get; init; }
        // null while a commit instead of a branch is checked out
        internal string HeadBranch { get; init; }
        // null before the first commit
        internal string HeadHash { get; init; }
        internal bool Truncated { get; init; }

        internal Reference CurrentBranch => References.FirstOrDefault(r => r.IsCurrent);
        internal Reference FindUpstream(Reference branch) => References.FirstOrDefault(r => r.Kind == ReferenceKind.RemoteBranch && r.Name == branch.Upstream);
    }

    internal sealed class FileChange {
        internal string Path { get; init; }
        internal string OldPath { get; init; }
        // the letter Git uses: A added, M modified, D deleted, R renamed, C copied, T type changed
        internal char Status { get; init; }
        // -1 for a binary file
        internal int Added { get; init; }
        internal int Deleted { get; init; }

        internal bool IsBinary => Added < 0;
    }

    internal enum StageState { NotStaged, Partly, Staged }

    internal sealed class WorkingFile {
        internal string Path { get; init; }
        internal string OldPath { get; init; }
        // the letters of git status; '.' stands for unchanged
        internal char IndexStatus { get; init; } = '.';
        internal char FolderStatus { get; init; } = '.';
        internal bool IsUntracked { get; init; }
        internal bool IsConflict { get; init; }
        internal bool IsSubmodule { get; init; }

        internal bool HasStaged => IndexStatus != '.' && !IsUntracked && !IsConflict;
        internal bool HasUnstaged => FolderStatus != '.' || IsUntracked || IsConflict;
        internal StageState State => !HasStaged ? StageState.NotStaged : HasUnstaged ? StageState.Partly : StageState.Staged;
        internal char Status => IsConflict ? 'U' : IsUntracked ? 'A' : IndexStatus != '.' ? IndexStatus : FolderStatus;
    }

    internal sealed class WorkingState {
        internal List<WorkingFile> Files { get; init; }
        internal PendingOperation Operation { get; init; }
        // the message Git prepared for the commit that ends a merge, or an empty string
        internal string PreparedMessage { get; init; } = "";

        internal int StagedCount => Files.Count(f => f.HasStaged);
        internal int ConflictCount => Files.Count(f => f.IsConflict);
    }

    internal sealed class CommitDetails {
        internal string Hash { get; init; }
        internal string Message { get; init; }
        internal string Author { get; init; }
        internal string AuthorEmail { get; init; }
        internal DateTimeOffset AuthorDate { get; init; }
        internal string Committer { get; init; }
        internal DateTimeOffset CommitDate { get; init; }
        internal string[] Parents { get; init; }
        internal List<FileChange> Files { get; init; }
    }
}
