using System;

namespace Ionic.Zip
{
	// Token: 0x0200002D RID: 45
	public class AddProgressEventArgs : ZipProgressEventArgs
	{
		// Token: 0x0600015D RID: 349 RVA: 0x00006E14 File Offset: 0x00005014
		internal AddProgressEventArgs()
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006E1C File Offset: 0x0000501C
		private AddProgressEventArgs(string archiveName, ZipProgressEventType flavor) : base(archiveName, flavor)
		{
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00006E28 File Offset: 0x00005028
		internal static AddProgressEventArgs AfterEntry(string archiveName, ZipEntry entry, int entriesTotal)
		{
			return new AddProgressEventArgs(archiveName, ZipProgressEventType.Adding_AfterAddEntry)
			{
				EntriesTotal = entriesTotal,
				CurrentEntry = entry
			};
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00006E50 File Offset: 0x00005050
		internal static AddProgressEventArgs Started(string archiveName)
		{
			return new AddProgressEventArgs(archiveName, ZipProgressEventType.Adding_Started);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00006E6C File Offset: 0x0000506C
		internal static AddProgressEventArgs Completed(string archiveName)
		{
			return new AddProgressEventArgs(archiveName, ZipProgressEventType.Adding_Completed);
		}
	}
}
