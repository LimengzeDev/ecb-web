using System;

namespace Ionic.Zip
{
	// Token: 0x0200002B RID: 43
	public class ZipProgressEventArgs : EventArgs
	{
		// Token: 0x06000146 RID: 326 RVA: 0x00006C90 File Offset: 0x00004E90
		internal ZipProgressEventArgs()
		{
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006C98 File Offset: 0x00004E98
		internal ZipProgressEventArgs(string archiveName, ZipProgressEventType flavor)
		{
			this._archiveName = archiveName;
			this._flavor = flavor;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00006CB0 File Offset: 0x00004EB0
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00006CB8 File Offset: 0x00004EB8
		public int EntriesTotal
		{
			get
			{
				return this._entriesTotal;
			}
			set
			{
				this._entriesTotal = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00006CC4 File Offset: 0x00004EC4
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00006CCC File Offset: 0x00004ECC
		public ZipEntry CurrentEntry
		{
			get
			{
				return this._latestEntry;
			}
			set
			{
				this._latestEntry = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00006CD8 File Offset: 0x00004ED8
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00006CE0 File Offset: 0x00004EE0
		public bool Cancel
		{
			get
			{
				return this._cancel;
			}
			set
			{
				this._cancel = (this._cancel || value);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00006CFC File Offset: 0x00004EFC
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00006D04 File Offset: 0x00004F04
		public ZipProgressEventType EventType
		{
			get
			{
				return this._flavor;
			}
			set
			{
				this._flavor = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00006D10 File Offset: 0x00004F10
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00006D18 File Offset: 0x00004F18
		public string ArchiveName
		{
			get
			{
				return this._archiveName;
			}
			set
			{
				this._archiveName = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00006D24 File Offset: 0x00004F24
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00006D2C File Offset: 0x00004F2C
		public long BytesTransferred
		{
			get
			{
				return this._bytesTransferred;
			}
			set
			{
				this._bytesTransferred = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00006D38 File Offset: 0x00004F38
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00006D40 File Offset: 0x00004F40
		public long TotalBytesToTransfer
		{
			get
			{
				return this._totalBytesToTransfer;
			}
			set
			{
				this._totalBytesToTransfer = value;
			}
		}

		// Token: 0x040000C7 RID: 199
		private int _entriesTotal;

		// Token: 0x040000C8 RID: 200
		private bool _cancel;

		// Token: 0x040000C9 RID: 201
		private ZipEntry _latestEntry;

		// Token: 0x040000CA RID: 202
		private ZipProgressEventType _flavor;

		// Token: 0x040000CB RID: 203
		private string _archiveName;

		// Token: 0x040000CC RID: 204
		private long _bytesTransferred;

		// Token: 0x040000CD RID: 205
		private long _totalBytesToTransfer;
	}
}
