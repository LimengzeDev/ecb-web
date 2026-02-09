using System;

namespace ECB.PC.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class ecb_ClassBrands
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00002BEC File Offset: 0x00000DEC
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00002BE0 File Offset: 0x00000DE0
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

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002C10 File Offset: 0x00000E10
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00002C04 File Offset: 0x00000E04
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

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002C34 File Offset: 0x00000E34
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00002C28 File Offset: 0x00000E28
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00002C58 File Offset: 0x00000E58
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00002C4C File Offset: 0x00000E4C
		public string SeriaNo
		{
			get
			{
				return this._seriano;
			}
			set
			{
				this._seriano = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00002C7C File Offset: 0x00000E7C
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00002C70 File Offset: 0x00000E70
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00002CA0 File Offset: 0x00000EA0
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00002C94 File Offset: 0x00000E94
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00002CC4 File Offset: 0x00000EC4
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00002CB8 File Offset: 0x00000EB8
		public DateTime? LastEditTime
		{
			get
			{
				return this._lastedittime;
			}
			set
			{
				this._lastedittime = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00002CE8 File Offset: 0x00000EE8
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00002CDC File Offset: 0x00000EDC
		public string Version
		{
			get
			{
				return this._version;
			}
			set
			{
				this._version = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00002D0C File Offset: 0x00000F0C
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00002D00 File Offset: 0x00000F00
		public int? BrandsType
		{
			get
			{
				return this._brandstype;
			}
			set
			{
				this._brandstype = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002D30 File Offset: 0x00000F30
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00002D24 File Offset: 0x00000F24
		public DateTime? LastOpenTime
		{
			get
			{
				return this._lastopentime;
			}
			set
			{
				this._lastopentime = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002D54 File Offset: 0x00000F54
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00002D48 File Offset: 0x00000F48
		public int? IsOnline
		{
			get
			{
				return this._isonline;
			}
			set
			{
				this._isonline = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00002D78 File Offset: 0x00000F78
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00002D6C File Offset: 0x00000F6C
		public decimal? OnlineTime
		{
			get
			{
				return this._onlinetime;
			}
			set
			{
				this._onlinetime = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00002D9C File Offset: 0x00000F9C
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00002D90 File Offset: 0x00000F90
		public int? IsTest
		{
			get
			{
				return this._istest;
			}
			set
			{
				this._istest = value;
			}
		}

		// Token: 0x0400005A RID: 90
		private Guid _id;

		// Token: 0x0400005B RID: 91
		private int? _columnid;

		// Token: 0x0400005C RID: 92
		private string _columnpath;

		// Token: 0x0400005D RID: 93
		private string _seriano;

		// Token: 0x0400005E RID: 94
		private Guid _classid;

		// Token: 0x0400005F RID: 95
		private string _name;

		// Token: 0x04000060 RID: 96
		private DateTime? _lastedittime;

		// Token: 0x04000061 RID: 97
		private string _version;

		// Token: 0x04000062 RID: 98
		private int? _brandstype;

		// Token: 0x04000063 RID: 99
		private DateTime? _lastopentime;

		// Token: 0x04000064 RID: 100
		private int? _isonline;

		// Token: 0x04000065 RID: 101
		private decimal? _onlinetime;

		// Token: 0x04000066 RID: 102
		private int? _istest;
	}
}
