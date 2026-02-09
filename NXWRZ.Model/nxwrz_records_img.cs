using System;

namespace NXWRZ.Model
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class nxwrz_records_img
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000280E File Offset: 0x00000A0E
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00002805 File Offset: 0x00000A05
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000281F File Offset: 0x00000A1F
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00002816 File Offset: 0x00000A16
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00002830 File Offset: 0x00000A30
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00002827 File Offset: 0x00000A27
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00002841 File Offset: 0x00000A41
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00002838 File Offset: 0x00000A38
		public Guid RecordId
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002852 File Offset: 0x00000A52
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00002849 File Offset: 0x00000A49
		public string ImgUrl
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00002863 File Offset: 0x00000A63
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x0000285A File Offset: 0x00000A5A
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00002874 File Offset: 0x00000A74
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000286B File Offset: 0x00000A6B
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

		// Token: 0x04000072 RID: 114
		private Guid _id;

		// Token: 0x04000073 RID: 115
		private int? _columnid;

		// Token: 0x04000074 RID: 116
		private string _columnpath;

		// Token: 0x04000075 RID: 117
		private Guid _recordid;

		// Token: 0x04000076 RID: 118
		private string _imgurl;

		// Token: 0x04000077 RID: 119
		private Guid _userid;

		// Token: 0x04000078 RID: 120
		private DateTime? _uploadtime;

		// Token: 0x04000079 RID: 121
		public Guid ClassId;

		// Token: 0x0400007A RID: 122
		public Guid ItemId;
	}
}
