using System;

namespace Ionic.Zip
{
	// Token: 0x0200002F RID: 47
	public class ExtractProgressEventArgs : ZipProgressEventArgs
	{
		// Token: 0x06000169 RID: 361 RVA: 0x00006F44 File Offset: 0x00005144
		internal ExtractProgressEventArgs(string archiveName, bool before, int entriesTotal, int entriesExtracted, ZipEntry entry, string extractLocation) : base(archiveName, before ? ZipProgressEventType.Extracting_BeforeExtractEntry : ZipProgressEventType.Extracting_AfterExtractEntry)
		{
			base.EntriesTotal = entriesTotal;
			base.CurrentEntry = entry;
			this._entriesExtracted = entriesExtracted;
			this._target = extractLocation;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00006F7C File Offset: 0x0000517C
		internal ExtractProgressEventArgs(string archiveName, ZipProgressEventType flavor) : base(archiveName, flavor)
		{
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00006F88 File Offset: 0x00005188
		internal ExtractProgressEventArgs()
		{
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00006F90 File Offset: 0x00005190
		internal static ExtractProgressEventArgs BeforeExtractEntry(string archiveName, ZipEntry entry, string extractLocation)
		{
			return new ExtractProgressEventArgs
			{
				ArchiveName = archiveName,
				EventType = ZipProgressEventType.Extracting_BeforeExtractEntry,
				CurrentEntry = entry,
				_target = extractLocation
			};
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00006FC8 File Offset: 0x000051C8
		internal static ExtractProgressEventArgs ExtractExisting(string archiveName, ZipEntry entry, string extractLocation)
		{
			return new ExtractProgressEventArgs
			{
				ArchiveName = archiveName,
				EventType = ZipProgressEventType.Extracting_ExtractEntryWouldOverwrite,
				CurrentEntry = entry,
				_target = extractLocation
			};
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00007000 File Offset: 0x00005200
		internal static ExtractProgressEventArgs AfterExtractEntry(string archiveName, ZipEntry entry, string extractLocation)
		{
			return new ExtractProgressEventArgs
			{
				ArchiveName = archiveName,
				EventType = ZipProgressEventType.Extracting_AfterExtractEntry,
				CurrentEntry = entry,
				_target = extractLocation
			};
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00007038 File Offset: 0x00005238
		internal static ExtractProgressEventArgs ExtractAllStarted(string archiveName, string extractLocation)
		{
			return new ExtractProgressEventArgs(archiveName, ZipProgressEventType.Extracting_BeforeExtractAll)
			{
				_target = extractLocation
			};
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000705C File Offset: 0x0000525C
		internal static ExtractProgressEventArgs ExtractAllCompleted(string archiveName, string extractLocation)
		{
			return new ExtractProgressEventArgs(archiveName, ZipProgressEventType.Extracting_AfterExtractAll)
			{
				_target = extractLocation
			};
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00007080 File Offset: 0x00005280
		internal static ExtractProgressEventArgs ByteUpdate(string archiveName, ZipEntry entry, long bytesWritten, long totalBytes)
		{
			return new ExtractProgressEventArgs(archiveName, ZipProgressEventType.Extracting_EntryBytesWritten)
			{
				ArchiveName = archiveName,
				CurrentEntry = entry,
				BytesTransferred = bytesWritten,
				TotalBytesToTransfer = totalBytes
			};
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000172 RID: 370 RVA: 0x000070B8 File Offset: 0x000052B8
		public int EntriesExtracted
		{
			get
			{
				return this._entriesExtracted;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000173 RID: 371 RVA: 0x000070C0 File Offset: 0x000052C0
		public string ExtractLocation
		{
			get
			{
				return this._target;
			}
		}

		// Token: 0x040000CF RID: 207
		private int _entriesExtracted;

		// Token: 0x040000D0 RID: 208
		private string _target;
	}
}
