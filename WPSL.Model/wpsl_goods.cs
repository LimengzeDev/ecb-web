using System;

namespace WPSL.Model
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class wpsl_goods
	{
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002740 File Offset: 0x00000940
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00002737 File Offset: 0x00000937
		public string SerialNo
		{
			get
			{
				return this._serialno;
			}
			set
			{
				this._serialno = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00002751 File Offset: 0x00000951
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00002748 File Offset: 0x00000948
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00002762 File Offset: 0x00000962
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00002759 File Offset: 0x00000959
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002773 File Offset: 0x00000973
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x0000276A File Offset: 0x0000096A
		public int? BrandId
		{
			get
			{
				return this._brandid;
			}
			set
			{
				this._brandid = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00002784 File Offset: 0x00000984
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000277B File Offset: 0x0000097B
		public string Unit
		{
			get
			{
				return this._unit;
			}
			set
			{
				this._unit = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00002795 File Offset: 0x00000995
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x0000278C File Offset: 0x0000098C
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000027A6 File Offset: 0x000009A6
		// (set) Token: 0x060000DB RID: 219 RVA: 0x0000279D File Offset: 0x0000099D
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000027B7 File Offset: 0x000009B7
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000027AE File Offset: 0x000009AE
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000027C8 File Offset: 0x000009C8
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000027BF File Offset: 0x000009BF
		public Guid LastEditor
		{
			get
			{
				return this._lasteditor;
			}
			set
			{
				this._lasteditor = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000027D9 File Offset: 0x000009D9
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x000027D0 File Offset: 0x000009D0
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

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000027EA File Offset: 0x000009EA
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x000027E1 File Offset: 0x000009E1
		public int ColumnId
		{
			get
			{
				return this._columnId;
			}
			set
			{
				this._columnId = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x000027FB File Offset: 0x000009FB
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x000027F2 File Offset: 0x000009F2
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

		// Token: 0x04000062 RID: 98
		private string _serialno;

		// Token: 0x04000063 RID: 99
		private string _name;

		// Token: 0x04000064 RID: 100
		private int? _typeid;

		// Token: 0x04000065 RID: 101
		private int? _brandid;

		// Token: 0x04000066 RID: 102
		private string _unit;

		// Token: 0x04000067 RID: 103
		private string _description;

		// Token: 0x04000068 RID: 104
		private Guid _creator;

		// Token: 0x04000069 RID: 105
		private DateTime? _createtime;

		// Token: 0x0400006A RID: 106
		private Guid _lasteditor;

		// Token: 0x0400006B RID: 107
		private DateTime? _lastedittime;

		// Token: 0x0400006C RID: 108
		private int _columnId;

		// Token: 0x0400006D RID: 109
		private string _columnpath;
	}
}
