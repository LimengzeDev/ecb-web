using System;

namespace Ionic.Zip
{
	// Token: 0x0200002C RID: 44
	public class ReadProgressEventArgs : ZipProgressEventArgs
	{
		// Token: 0x06000156 RID: 342 RVA: 0x00006D4C File Offset: 0x00004F4C
		internal ReadProgressEventArgs()
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00006D54 File Offset: 0x00004F54
		private ReadProgressEventArgs(string archiveName, ZipProgressEventType flavor) : base(archiveName, flavor)
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00006D60 File Offset: 0x00004F60
		internal static ReadProgressEventArgs Before(string archiveName, int entriesTotal)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_BeforeReadEntry)
			{
				EntriesTotal = entriesTotal
			};
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00006D84 File Offset: 0x00004F84
		internal static ReadProgressEventArgs After(string archiveName, ZipEntry entry, int entriesTotal)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_AfterReadEntry)
			{
				EntriesTotal = entriesTotal,
				CurrentEntry = entry
			};
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006DAC File Offset: 0x00004FAC
		internal static ReadProgressEventArgs Started(string archiveName)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_Started);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00006DC8 File Offset: 0x00004FC8
		internal static ReadProgressEventArgs ByteUpdate(string archiveName, ZipEntry entry, long bytesXferred, long totalBytes)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_ArchiveBytesRead)
			{
				CurrentEntry = entry,
				BytesTransferred = bytesXferred,
				TotalBytesToTransfer = totalBytes
			};
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00006DF8 File Offset: 0x00004FF8
		internal static ReadProgressEventArgs Completed(string archiveName)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_Completed);
		}
	}
}
