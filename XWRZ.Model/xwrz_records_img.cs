using System;

namespace XWRZ.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class xwrz_records_img
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000023C1 File Offset: 0x000005C1
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000023B8 File Offset: 0x000005B8
		public int Id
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000023D2 File Offset: 0x000005D2
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000023C9 File Offset: 0x000005C9
		public int ColumnId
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000023E3 File Offset: 0x000005E3
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000023DA File Offset: 0x000005DA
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000023F4 File Offset: 0x000005F4
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000023EB File Offset: 0x000005EB
		public int RecordId
		{
			get
			{
				return this._recordid;
			}
			set
			{
				this._recordid = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002405 File Offset: 0x00000605
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000023FC File Offset: 0x000005FC
		public Guid ImgUrl
		{
			get
			{
				return this._imgurl;
			}
			set
			{
				this._imgurl = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002416 File Offset: 0x00000616
		// (set) Token: 0x06000072 RID: 114 RVA: 0x0000240D File Offset: 0x0000060D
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002427 File Offset: 0x00000627
		// (set) Token: 0x06000074 RID: 116 RVA: 0x0000241E File Offset: 0x0000061E
		public Guid userid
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

		// Token: 0x04000031 RID: 49
		private int _id;

		// Token: 0x04000032 RID: 50
		private int _columnid;

		// Token: 0x04000033 RID: 51
		private string _columnpath;

		// Token: 0x04000034 RID: 52
		private int _recordid;

		// Token: 0x04000035 RID: 53
		private Guid _imgurl;

		// Token: 0x04000036 RID: 54
		private DateTime? _uploadtime;

		// Token: 0x04000037 RID: 55
		private Guid _userid;
	}
}
