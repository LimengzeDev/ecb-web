using System;

namespace NXWRZ.Model
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class nxwrz_push_config
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00002691 File Offset: 0x00000891
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00002688 File Offset: 0x00000888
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000026A2 File Offset: 0x000008A2
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00002699 File Offset: 0x00000899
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000026B3 File Offset: 0x000008B3
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x000026AA File Offset: 0x000008AA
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000026C4 File Offset: 0x000008C4
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000026BB File Offset: 0x000008BB
		public string Category
		{
			get
			{
				return this._category;
			}
			set
			{
				this._category = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000026D5 File Offset: 0x000008D5
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x000026CC File Offset: 0x000008CC
		public string PushType
		{
			get
			{
				return this._pushtype;
			}
			set
			{
				this._pushtype = value;
			}
		}

		// Token: 0x0400005A RID: 90
		private Guid _id;

		// Token: 0x0400005B RID: 91
		private int? _columnid;

		// Token: 0x0400005C RID: 92
		private string _columnpath;

		// Token: 0x0400005D RID: 93
		private string _category;

		// Token: 0x0400005E RID: 94
		private string _pushtype;
	}
}
