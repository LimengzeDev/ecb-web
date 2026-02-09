using System;

namespace OA.Model
{
	// Token: 0x0200003D RID: 61
	[Serializable]
	public class OA_GongWen_Files
	{
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00004F41 File Offset: 0x00003141
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x00004F38 File Offset: 0x00003138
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

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x00004F52 File Offset: 0x00003152
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x00004F49 File Offset: 0x00003149
		public int? GongWenID
		{
			get
			{
				return this._gongwenid;
			}
			set
			{
				this._gongwenid = value;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00004F63 File Offset: 0x00003163
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x00004F5A File Offset: 0x0000315A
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

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x00004F74 File Offset: 0x00003174
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x00004F6B File Offset: 0x0000316B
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

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00004F85 File Offset: 0x00003185
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x00004F7C File Offset: 0x0000317C
		public int? Size
		{
			get
			{
				return this._size;
			}
			set
			{
				this._size = value;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x00004F96 File Offset: 0x00003196
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x00004F8D File Offset: 0x0000318D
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

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x00004FA7 File Offset: 0x000031A7
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x00004F9E File Offset: 0x0000319E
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

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00004FB8 File Offset: 0x000031B8
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x00004FAF File Offset: 0x000031AF
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x0400029E RID: 670
		private int _fileid;

		// Token: 0x0400029F RID: 671
		private int? _gongwenid;

		// Token: 0x040002A0 RID: 672
		private string _filename;

		// Token: 0x040002A1 RID: 673
		private string _filepath;

		// Token: 0x040002A2 RID: 674
		private int? _size;

		// Token: 0x040002A3 RID: 675
		private bool _isdelete;

		// Token: 0x040002A4 RID: 676
		private DateTime? _createtime;

		// Token: 0x040002A5 RID: 677
		private Guid _createuser;
	}
}
