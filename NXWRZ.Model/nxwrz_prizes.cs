using System;

namespace NXWRZ.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class nxwrz_prizes
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00002623 File Offset: 0x00000823
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x0000261A File Offset: 0x0000081A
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

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00002634 File Offset: 0x00000834
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000262B File Offset: 0x0000082B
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

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00002645 File Offset: 0x00000845
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x0000263C File Offset: 0x0000083C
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

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00002656 File Offset: 0x00000856
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000264D File Offset: 0x0000084D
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00002667 File Offset: 0x00000867
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000265E File Offset: 0x0000085E
		public bool IsShowWinner
		{
			get
			{
				return this._isshowwinner;
			}
			set
			{
				this._isshowwinner = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00002678 File Offset: 0x00000878
		// (set) Token: 0x060000BA RID: 186 RVA: 0x0000266F File Offset: 0x0000086F
		public int? OrderId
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

		// Token: 0x04000054 RID: 84
		private Guid _id;

		// Token: 0x04000055 RID: 85
		private int? _columnid;

		// Token: 0x04000056 RID: 86
		private string _columnpath;

		// Token: 0x04000057 RID: 87
		private string _name;

		// Token: 0x04000058 RID: 88
		private bool _isshowwinner;

		// Token: 0x04000059 RID: 89
		private int? _orderid;
	}
}
