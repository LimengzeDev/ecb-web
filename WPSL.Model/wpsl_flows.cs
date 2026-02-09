using System;

namespace WPSL.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class wpsl_flows
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009B RID: 155 RVA: 0x0000257F File Offset: 0x0000077F
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002576 File Offset: 0x00000776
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00002590 File Offset: 0x00000790
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00002587 File Offset: 0x00000787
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000025A1 File Offset: 0x000007A1
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00002598 File Offset: 0x00000798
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000025B2 File Offset: 0x000007B2
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x000025A9 File Offset: 0x000007A9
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000025C3 File Offset: 0x000007C3
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000025BA File Offset: 0x000007BA
		public int? TypeCode
		{
			get
			{
				return this._typecode;
			}
			set
			{
				this._typecode = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000025D4 File Offset: 0x000007D4
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x000025CB File Offset: 0x000007CB
		public bool IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000025E5 File Offset: 0x000007E5
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x000025DC File Offset: 0x000007DC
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000025F6 File Offset: 0x000007F6
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000025ED File Offset: 0x000007ED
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

		// Token: 0x04000049 RID: 73
		private Guid _id;

		// Token: 0x0400004A RID: 74
		private int _columnId;

		// Token: 0x0400004B RID: 75
		private string _columnpath;

		// Token: 0x0400004C RID: 76
		private string _name;

		// Token: 0x0400004D RID: 77
		private int? _typecode;

		// Token: 0x0400004E RID: 78
		private bool _isenable;

		// Token: 0x0400004F RID: 79
		private DateTime? _createtime;

		// Token: 0x04000050 RID: 80
		private Guid _lasteditor;
	}
}
