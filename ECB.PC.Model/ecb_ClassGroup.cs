using System;

namespace ECB.PC.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class ecb_ClassGroup
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00003024 File Offset: 0x00001224
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00003018 File Offset: 0x00001218
		public Guid ID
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00003048 File Offset: 0x00001248
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000303C File Offset: 0x0000123C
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000306C File Offset: 0x0000126C
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00003060 File Offset: 0x00001260
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00003090 File Offset: 0x00001290
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00003084 File Offset: 0x00001284
		public int OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000030B4 File Offset: 0x000012B4
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000030A8 File Offset: 0x000012A8
		public DateTime CreateDate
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000030D8 File Offset: 0x000012D8
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000030CC File Offset: 0x000012CC
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000030FC File Offset: 0x000012FC
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000030F0 File Offset: 0x000012F0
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00003120 File Offset: 0x00001320
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00003114 File Offset: 0x00001314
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

		// Token: 0x04000078 RID: 120
		private Guid _id;

		// Token: 0x04000079 RID: 121
		private string _groupname;

		// Token: 0x0400007A RID: 122
		private Guid _classid;

		// Token: 0x0400007B RID: 123
		private int _orderid;

		// Token: 0x0400007C RID: 124
		private DateTime _createdate;

		// Token: 0x0400007D RID: 125
		private Guid _createuserid;

		// Token: 0x0400007E RID: 126
		private int _columnid;

		// Token: 0x0400007F RID: 127
		private string _columnpath;
	}
}
