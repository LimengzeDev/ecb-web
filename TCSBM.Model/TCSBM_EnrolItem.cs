using System;

namespace TCSBM.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class TCSBM_EnrolItem
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002104 File Offset: 0x00000304
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000020F7 File Offset: 0x000002F7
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002128 File Offset: 0x00000328
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000211C File Offset: 0x0000031C
		public string ColumnId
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000214C File Offset: 0x0000034C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002140 File Offset: 0x00000340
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002170 File Offset: 0x00000370
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002164 File Offset: 0x00000364
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002194 File Offset: 0x00000394
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002188 File Offset: 0x00000388
		public string Code
		{
			get
			{
				return this._code;
			}
			set
			{
				this._code = value;
			}
		}

		// Token: 0x04000006 RID: 6
		private int _id;

		// Token: 0x04000007 RID: 7
		private string _columnid;

		// Token: 0x04000008 RID: 8
		private string _columnpath;

		// Token: 0x04000009 RID: 9
		private string _name;

		// Token: 0x0400000A RID: 10
		private string _code;
	}
}
