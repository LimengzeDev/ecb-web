using System;

namespace ECB.PC.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class ecb_ClassCadre
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00002DC0 File Offset: 0x00000FC0
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00002DB4 File Offset: 0x00000FB4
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

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00002DE4 File Offset: 0x00000FE4
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00002DD8 File Offset: 0x00000FD8
		public string CadreName
		{
			get
			{
				return this._cadrename;
			}
			set
			{
				this._cadrename = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00002E08 File Offset: 0x00001008
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00002DFC File Offset: 0x00000FFC
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00002E2C File Offset: 0x0000102C
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00002E20 File Offset: 0x00001020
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00002E50 File Offset: 0x00001050
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00002E44 File Offset: 0x00001044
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

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00002E74 File Offset: 0x00001074
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00002E68 File Offset: 0x00001068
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00002E98 File Offset: 0x00001098
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00002E8C File Offset: 0x0000108C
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00002EBC File Offset: 0x000010BC
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00002EB0 File Offset: 0x000010B0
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00002EE0 File Offset: 0x000010E0
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00002ED4 File Offset: 0x000010D4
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

		// Token: 0x04000067 RID: 103
		private Guid _id;

		// Token: 0x04000068 RID: 104
		private string _cadrename;

		// Token: 0x04000069 RID: 105
		private string _remark;

		// Token: 0x0400006A RID: 106
		private Guid _classid;

		// Token: 0x0400006B RID: 107
		private int _orderid;

		// Token: 0x0400006C RID: 108
		private DateTime _createdate;

		// Token: 0x0400006D RID: 109
		private Guid _createuserid;

		// Token: 0x0400006E RID: 110
		private int _columnid;

		// Token: 0x0400006F RID: 111
		private string _columnpath;
	}
}
