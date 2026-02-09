using System;

namespace OA.Model
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public class OA_Files
	{
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00004C2F File Offset: 0x00002E2F
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x00004C26 File Offset: 0x00002E26
		public int FileID
		{
			get
			{
				return this._fileid;
			}
			set
			{
				this._fileid = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00004C40 File Offset: 0x00002E40
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x00004C37 File Offset: 0x00002E37
		public Guid MailID
		{
			get
			{
				return this._mailid;
			}
			set
			{
				this._mailid = value;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x00004C51 File Offset: 0x00002E51
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00004C48 File Offset: 0x00002E48
		public string FileName
		{
			get
			{
				return this._filename;
			}
			set
			{
				this._filename = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00004C62 File Offset: 0x00002E62
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x00004C59 File Offset: 0x00002E59
		public string FileType
		{
			get
			{
				return this._filetype;
			}
			set
			{
				this._filetype = value;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00004C73 File Offset: 0x00002E73
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x00004C6A File Offset: 0x00002E6A
		public int? FileSize
		{
			get
			{
				return this._filesize;
			}
			set
			{
				this._filesize = value;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00004C84 File Offset: 0x00002E84
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x00004C7B File Offset: 0x00002E7B
		public string FilePath
		{
			get
			{
				return this._filepath;
			}
			set
			{
				this._filepath = value;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00004C95 File Offset: 0x00002E95
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x00004C8C File Offset: 0x00002E8C
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00004CA6 File Offset: 0x00002EA6
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00004C9D File Offset: 0x00002E9D
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x04000274 RID: 628
		private int _fileid;

		// Token: 0x04000275 RID: 629
		private Guid _mailid;

		// Token: 0x04000276 RID: 630
		private string _filename;

		// Token: 0x04000277 RID: 631
		private string _filetype;

		// Token: 0x04000278 RID: 632
		private int? _filesize;

		// Token: 0x04000279 RID: 633
		private string _filepath;

		// Token: 0x0400027A RID: 634
		private DateTime? _createtime;

		// Token: 0x0400027B RID: 635
		private bool _isdelete;
	}
}
