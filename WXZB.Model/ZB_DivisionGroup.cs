using System;

namespace WXZB.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class ZB_DivisionGroup
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00003070 File Offset: 0x00001270
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00003063 File Offset: 0x00001263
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00003094 File Offset: 0x00001294
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00003088 File Offset: 0x00001288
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000030B8 File Offset: 0x000012B8
		// (set) Token: 0x060000EF RID: 239 RVA: 0x000030AC File Offset: 0x000012AC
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000030DC File Offset: 0x000012DC
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x000030D0 File Offset: 0x000012D0
		public string GroupName
		{
			get
			{
				return this._groupname;
			}
			set
			{
				this._groupname = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00003100 File Offset: 0x00001300
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x000030F4 File Offset: 0x000012F4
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

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00003124 File Offset: 0x00001324
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00003118 File Offset: 0x00001318
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x04000071 RID: 113
		private Guid _id;

		// Token: 0x04000072 RID: 114
		private int? _columnid;

		// Token: 0x04000073 RID: 115
		private string _columnpath;

		// Token: 0x04000074 RID: 116
		private string _groupname;

		// Token: 0x04000075 RID: 117
		private Guid _userid;

		// Token: 0x04000076 RID: 118
		private DateTime? _createdate;
	}
}
