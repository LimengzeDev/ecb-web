using System;

namespace ClassBrand.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class ecb_place
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00002B08 File Offset: 0x00000D08
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00002AFB File Offset: 0x00000CFB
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00002B2C File Offset: 0x00000D2C
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00002B20 File Offset: 0x00000D20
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00002B50 File Offset: 0x00000D50
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00002B44 File Offset: 0x00000D44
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00002B74 File Offset: 0x00000D74
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00002B68 File Offset: 0x00000D68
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002B98 File Offset: 0x00000D98
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00002B8C File Offset: 0x00000D8C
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00002BBC File Offset: 0x00000DBC
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00002BB0 File Offset: 0x00000DB0
		public string ShortName
		{
			get
			{
				return this._shortname;
			}
			set
			{
				this._shortname = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002BE0 File Offset: 0x00000DE0
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00002BD4 File Offset: 0x00000DD4
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._location = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002C04 File Offset: 0x00000E04
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00002BF8 File Offset: 0x00000DF8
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00002C28 File Offset: 0x00000E28
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00002C1C File Offset: 0x00000E1C
		public int? MaxNum
		{
			get
			{
				return this._maxnum;
			}
			set
			{
				this._maxnum = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00002C4C File Offset: 0x00000E4C
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00002C40 File Offset: 0x00000E40
		public int SortID
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x0400004A RID: 74
		private Guid _id;

		// Token: 0x0400004B RID: 75
		private int? _columnid;

		// Token: 0x0400004C RID: 76
		private string _columnpath;

		// Token: 0x0400004D RID: 77
		private string _code;

		// Token: 0x0400004E RID: 78
		private string _name;

		// Token: 0x0400004F RID: 79
		private string _shortname;

		// Token: 0x04000050 RID: 80
		private string _location;

		// Token: 0x04000051 RID: 81
		private string _categorycode;

		// Token: 0x04000052 RID: 82
		private int? _maxnum;

		// Token: 0x04000053 RID: 83
		private int _sortid;
	}
}
