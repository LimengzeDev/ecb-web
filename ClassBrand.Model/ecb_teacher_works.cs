using System;

namespace ClassBrand.Model
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class ecb_teacher_works
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00002EB0 File Offset: 0x000010B0
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00002EA3 File Offset: 0x000010A3
		public Guid Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00002ED4 File Offset: 0x000010D4
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00002EC8 File Offset: 0x000010C8
		public int? ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002EF8 File Offset: 0x000010F8
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00002EEC File Offset: 0x000010EC
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00002F1C File Offset: 0x0000111C
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00002F10 File Offset: 0x00001110
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00002F40 File Offset: 0x00001140
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00002F34 File Offset: 0x00001134
		public DateTime? UploadTime
		{
			get
			{
				return this._uploadtime;
			}
			set
			{
				this._uploadtime = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00002F64 File Offset: 0x00001164
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00002F58 File Offset: 0x00001158
		public string UploadFilePath
		{
			get
			{
				return this._uploadfilepath;
			}
			set
			{
				this._uploadfilepath = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00002F88 File Offset: 0x00001188
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00002F7C File Offset: 0x0000117C
		public string WorksDesc
		{
			get
			{
				return this._worksdesc;
			}
			set
			{
				this._worksdesc = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00002FAC File Offset: 0x000011AC
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00002FA0 File Offset: 0x000011A0
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00002FD0 File Offset: 0x000011D0
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00002FC4 File Offset: 0x000011C4
		public string UploadFileName
		{
			get
			{
				return this._uploadfilename;
			}
			set
			{
				this._uploadfilename = value;
			}
		}

		// Token: 0x04000063 RID: 99
		private Guid _id;

		// Token: 0x04000064 RID: 100
		private int? _columnid;

		// Token: 0x04000065 RID: 101
		private string _columnpath;

		// Token: 0x04000066 RID: 102
		private Guid _userid;

		// Token: 0x04000067 RID: 103
		private DateTime? _uploadtime;

		// Token: 0x04000068 RID: 104
		private string _uploadfilepath;

		// Token: 0x04000069 RID: 105
		private string _worksdesc;

		// Token: 0x0400006A RID: 106
		private string _title;

		// Token: 0x0400006B RID: 107
		private string _uploadfilename;
	}
}
