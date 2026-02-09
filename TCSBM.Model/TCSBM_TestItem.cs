using System;

namespace TCSBM.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class TCSBM_TestItem
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000083 RID: 131 RVA: 0x0000294C File Offset: 0x00000B4C
		// (set) Token: 0x06000082 RID: 130 RVA: 0x0000293F File Offset: 0x00000B3F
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00002970 File Offset: 0x00000B70
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00002964 File Offset: 0x00000B64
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
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002994 File Offset: 0x00000B94
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00002988 File Offset: 0x00000B88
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
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000029B8 File Offset: 0x00000BB8
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000029AC File Offset: 0x00000BAC
		public int? EnrolItemId
		{
			get
			{
				return this._enrolitemid;
			}
			set
			{
				this._enrolitemid = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008B RID: 139 RVA: 0x000029DC File Offset: 0x00000BDC
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000029D0 File Offset: 0x00000BD0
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

		// Token: 0x04000040 RID: 64
		private int _id;

		// Token: 0x04000041 RID: 65
		private int? _columnid;

		// Token: 0x04000042 RID: 66
		private string _columnpath;

		// Token: 0x04000043 RID: 67
		private int? _enrolitemid;

		// Token: 0x04000044 RID: 68
		private string _name;
	}
}
