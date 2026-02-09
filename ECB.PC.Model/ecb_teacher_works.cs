using System;

namespace ECB.PC.Model
{
	// Token: 0x02000032 RID: 50
	[Serializable]
	public class ecb_teacher_works
	{
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00006010 File Offset: 0x00004210
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00006004 File Offset: 0x00004204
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

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00006034 File Offset: 0x00004234
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00006028 File Offset: 0x00004228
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

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00006058 File Offset: 0x00004258
		// (set) Token: 0x060003CA RID: 970 RVA: 0x0000604C File Offset: 0x0000424C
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

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0000607C File Offset: 0x0000427C
		// (set) Token: 0x060003CC RID: 972 RVA: 0x00006070 File Offset: 0x00004270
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

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060003CF RID: 975 RVA: 0x000060A0 File Offset: 0x000042A0
		// (set) Token: 0x060003CE RID: 974 RVA: 0x00006094 File Offset: 0x00004294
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

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x000060C4 File Offset: 0x000042C4
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x000060B8 File Offset: 0x000042B8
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

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x000060E8 File Offset: 0x000042E8
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x000060DC File Offset: 0x000042DC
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

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0000610C File Offset: 0x0000430C
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00006100 File Offset: 0x00004300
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

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00006130 File Offset: 0x00004330
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x00006124 File Offset: 0x00004324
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

		// Token: 0x040001D3 RID: 467
		private Guid _id;

		// Token: 0x040001D4 RID: 468
		private int? _columnid;

		// Token: 0x040001D5 RID: 469
		private string _columnpath;

		// Token: 0x040001D6 RID: 470
		private Guid _userid;

		// Token: 0x040001D7 RID: 471
		private DateTime? _uploadtime;

		// Token: 0x040001D8 RID: 472
		private string _uploadfilepath;

		// Token: 0x040001D9 RID: 473
		private string _worksdesc;

		// Token: 0x040001DA RID: 474
		private string _title;

		// Token: 0x040001DB RID: 475
		private string _uploadfilename;
	}
}
