using System;

namespace Ionic.Zip
{
	// Token: 0x02000030 RID: 48
	public class ZipErrorEventArgs : ZipProgressEventArgs
	{
		// Token: 0x06000174 RID: 372 RVA: 0x000070C8 File Offset: 0x000052C8
		private ZipErrorEventArgs()
		{
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000070D0 File Offset: 0x000052D0
		internal static ZipErrorEventArgs Saving(string archiveName, ZipEntry entry, Exception exception)
		{
			return new ZipErrorEventArgs
			{
				EventType = ZipProgressEventType.Error_Saving,
				ArchiveName = archiveName,
				CurrentEntry = entry,
				_exc = exception
			};
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00007108 File Offset: 0x00005308
		public Exception Exception
		{
			get
			{
				return this._exc;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00007110 File Offset: 0x00005310
		public string FileName
		{
			get
			{
				return base.CurrentEntry.LocalFileName;
			}
		}

		// Token: 0x040000D1 RID: 209
		private Exception _exc;
	}
}
