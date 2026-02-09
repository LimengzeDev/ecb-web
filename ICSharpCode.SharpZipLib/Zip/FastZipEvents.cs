using System;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000047 RID: 71
	public class FastZipEvents
	{
		// Token: 0x060002D8 RID: 728 RVA: 0x000117C4 File Offset: 0x000107C4
		public bool OnDirectoryFailure(string directory, Exception e)
		{
			bool result = false;
			DirectoryFailureHandler directoryFailure = this.DirectoryFailure;
			if (directoryFailure != null)
			{
				ScanFailureEventArgs scanFailureEventArgs = new ScanFailureEventArgs(directory, e);
				directoryFailure(this, scanFailureEventArgs);
				result = scanFailureEventArgs.ContinueRunning;
			}
			return result;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x000117F8 File Offset: 0x000107F8
		public bool OnFileFailure(string file, Exception e)
		{
			FileFailureHandler fileFailure = this.FileFailure;
			bool flag = fileFailure != null;
			if (flag)
			{
				ScanFailureEventArgs scanFailureEventArgs = new ScanFailureEventArgs(file, e);
				fileFailure(this, scanFailureEventArgs);
				flag = scanFailureEventArgs.ContinueRunning;
			}
			return flag;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00011830 File Offset: 0x00010830
		public bool OnProcessFile(string file)
		{
			bool result = true;
			ProcessFileHandler processFile = this.ProcessFile;
			if (processFile != null)
			{
				ScanEventArgs scanEventArgs = new ScanEventArgs(file);
				processFile(this, scanEventArgs);
				result = scanEventArgs.ContinueRunning;
			}
			return result;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00011860 File Offset: 0x00010860
		public bool OnCompletedFile(string file)
		{
			bool result = true;
			CompletedFileHandler completedFile = this.CompletedFile;
			if (completedFile != null)
			{
				ScanEventArgs scanEventArgs = new ScanEventArgs(file);
				completedFile(this, scanEventArgs);
				result = scanEventArgs.ContinueRunning;
			}
			return result;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00011890 File Offset: 0x00010890
		public bool OnProcessDirectory(string directory, bool hasMatchingFiles)
		{
			bool result = true;
			ProcessDirectoryHandler processDirectory = this.ProcessDirectory;
			if (processDirectory != null)
			{
				DirectoryEventArgs directoryEventArgs = new DirectoryEventArgs(directory, hasMatchingFiles);
				processDirectory(this, directoryEventArgs);
				result = directoryEventArgs.ContinueRunning;
			}
			return result;
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002DD RID: 733 RVA: 0x000118C4 File Offset: 0x000108C4
		// (set) Token: 0x060002DE RID: 734 RVA: 0x000118D8 File Offset: 0x000108D8
		public TimeSpan ProgressInterval
		{
			get
			{
				return this.progressInterval_;
			}
			set
			{
				this.progressInterval_ = value;
			}
		}

		// Token: 0x040001ED RID: 493
		public ProcessDirectoryHandler ProcessDirectory;

		// Token: 0x040001EE RID: 494
		public ProcessFileHandler ProcessFile;

		// Token: 0x040001EF RID: 495
		public ProgressHandler Progress;

		// Token: 0x040001F0 RID: 496
		public CompletedFileHandler CompletedFile;

		// Token: 0x040001F1 RID: 497
		public DirectoryFailureHandler DirectoryFailure;

		// Token: 0x040001F2 RID: 498
		public FileFailureHandler FileFailure;

		// Token: 0x040001F3 RID: 499
		private TimeSpan progressInterval_ = TimeSpan.FromSeconds(3.0);
	}
}
