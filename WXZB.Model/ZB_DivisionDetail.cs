using System;

namespace WXZB.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class ZB_DivisionDetail
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00002F68 File Offset: 0x00001168
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00002F5B File Offset: 0x0000115B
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00002F8C File Offset: 0x0000118C
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00002F80 File Offset: 0x00001180
		public Guid GroupId
		{
			get
			{
				return this._groupid;
			}
			set
			{
				this._groupid = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00002FB0 File Offset: 0x000011B0
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00002FA4 File Offset: 0x000011A4
		public int? TypeId
		{
			get
			{
				return this._typeid;
			}
			set
			{
				this._typeid = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00002FD4 File Offset: 0x000011D4
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00002FC8 File Offset: 0x000011C8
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00002FF8 File Offset: 0x000011F8
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00002FEC File Offset: 0x000011EC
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x0000301C File Offset: 0x0000121C
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00003010 File Offset: 0x00001210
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00003040 File Offset: 0x00001240
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00003034 File Offset: 0x00001234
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

		// Token: 0x0400006A RID: 106
		private Guid _id;

		// Token: 0x0400006B RID: 107
		private Guid _groupid;

		// Token: 0x0400006C RID: 108
		private int? _typeid;

		// Token: 0x0400006D RID: 109
		private int? _columnid;

		// Token: 0x0400006E RID: 110
		private string _columnpath;

		// Token: 0x0400006F RID: 111
		private Guid _userid;

		// Token: 0x04000070 RID: 112
		private DateTime? _createdate;
	}
}
