using System;

namespace ZBPK.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class pk_place_category
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002978 File Offset: 0x00000B78
		// (set) Token: 0x06000086 RID: 134 RVA: 0x0000296B File Offset: 0x00000B6B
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000089 RID: 137 RVA: 0x0000299C File Offset: 0x00000B9C
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00002990 File Offset: 0x00000B90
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600008B RID: 139 RVA: 0x000029C0 File Offset: 0x00000BC0
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000029B4 File Offset: 0x00000BB4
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000029E4 File Offset: 0x00000BE4
		// (set) Token: 0x0600008C RID: 140 RVA: 0x000029D8 File Offset: 0x00000BD8
		public string CategoryCode
		{
			get
			{
				return this._categorycode;
			}
			set
			{
				this._categorycode = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002A08 File Offset: 0x00000C08
		// (set) Token: 0x0600008E RID: 142 RVA: 0x000029FC File Offset: 0x00000BFC
		public string CategoryName
		{
			get
			{
				return this._categoryname;
			}
			set
			{
				this._categoryname = value;
			}
		}

		// Token: 0x0400003F RID: 63
		private Guid _id;

		// Token: 0x04000040 RID: 64
		private int? _columnid;

		// Token: 0x04000041 RID: 65
		private string _columnpath;

		// Token: 0x04000042 RID: 66
		private string _categorycode;

		// Token: 0x04000043 RID: 67
		private string _categoryname;
	}
}
