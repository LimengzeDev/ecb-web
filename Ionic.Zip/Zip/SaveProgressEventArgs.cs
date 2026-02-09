using System;

namespace Ionic.Zip
{
	// Token: 0x0200002E RID: 46
	public class SaveProgressEventArgs : ZipProgressEventArgs
	{
		// Token: 0x06000162 RID: 354 RVA: 0x00006E88 File Offset: 0x00005088
		internal SaveProgressEventArgs(string archiveName, bool before, int entriesTotal, int entriesSaved, ZipEntry entry) : base(archiveName, before ? ZipProgressEventType.Saving_BeforeWriteEntry : ZipProgressEventType.Saving_AfterWriteEntry)
		{
			base.EntriesTotal = entriesTotal;
			base.CurrentEntry = entry;
			this._entriesSaved = entriesSaved;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00006EB8 File Offset: 0x000050B8
		internal SaveProgressEventArgs()
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00006EC0 File Offset: 0x000050C0
		internal SaveProgressEventArgs(string archiveName, ZipProgressEventType flavor) : base(archiveName, flavor)
		{
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00006ECC File Offset: 0x000050CC
		internal static SaveProgressEventArgs ByteUpdate(string archiveName, ZipEntry entry, long bytesXferred, long totalBytes)
		{
			return new SaveProgressEventArgs(archiveName, ZipProgressEventType.Saving_EntryBytesRead)
			{
				ArchiveName = archiveName,
				CurrentEntry = entry,
				BytesTransferred = bytesXferred,
				TotalBytesToTransfer = totalBytes
			};
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00006F04 File Offset: 0x00005104
		internal static SaveProgressEventArgs Started(string archiveName)
		{
			return new SaveProgressEventArgs(archiveName, ZipProgressEventType.Saving_Started);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00006F20 File Offset: 0x00005120
		internal static SaveProgressEventArgs Completed(string archiveName)
		{
			return new SaveProgressEventArgs(archiveName, ZipProgressEventType.Saving_Completed);
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00006F3C File Offset: 0x0000513C
		public int EntriesSaved
		{
			get
			{
				return this._entriesSaved;
			}
		}

		// Token: 0x040000CE RID: 206
		private int _entriesSaved;
	}
}
