using System;

namespace OA.Model
{
	// Token: 0x02000060 RID: 96
	[Serializable]
	public class UserGroup
	{
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x00006A57 File Offset: 0x00004C57
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x00006A4E File Offset: 0x00004C4E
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

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00006A68 File Offset: 0x00004C68
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x00006A5F File Offset: 0x00004C5F
		public int? ColumnID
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

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x00006A79 File Offset: 0x00004C79
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x00006A70 File Offset: 0x00004C70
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

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x00006A8A File Offset: 0x00004C8A
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x00006A81 File Offset: 0x00004C81
		public string GroupName
		{
			get
			{
				return this._groupname;
			}
			set
			{
				this._groupname = value;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x00006A9B File Offset: 0x00004C9B
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x00006A92 File Offset: 0x00004C92
		public int? RoleLevel
		{
			get
			{
				return this._rolelevel;
			}
			set
			{
				this._rolelevel = value;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00006AAC File Offset: 0x00004CAC
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x00006AA3 File Offset: 0x00004CA3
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

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00006ABD File Offset: 0x00004CBD
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x00006AB4 File Offset: 0x00004CB4
		public string EduTypeCode
		{
			get
			{
				return this._edutypecode;
			}
			set
			{
				this._edutypecode = value;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x00006ACE File Offset: 0x00004CCE
		// (set) Token: 0x060008AA RID: 2218 RVA: 0x00006AC5 File Offset: 0x00004CC5
		public bool IsDefault
		{
			get
			{
				return this._isdefault;
			}
			set
			{
				this._isdefault = value;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x00006ADF File Offset: 0x00004CDF
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x00006AD6 File Offset: 0x00004CD6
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

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00006AF0 File Offset: 0x00004CF0
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x00006AE7 File Offset: 0x00004CE7
		public bool IsSystem
		{
			get
			{
				return this._issystem;
			}
			set
			{
				this._issystem = value;
			}
		}

		// Token: 0x0400041F RID: 1055
		private Guid _id;

		// Token: 0x04000420 RID: 1056
		private int? _columnid;

		// Token: 0x04000421 RID: 1057
		private string _columnpath;

		// Token: 0x04000422 RID: 1058
		private string _groupname;

		// Token: 0x04000423 RID: 1059
		private int? _rolelevel;

		// Token: 0x04000424 RID: 1060
		private Guid _creator;

		// Token: 0x04000425 RID: 1061
		private string _edutypecode;

		// Token: 0x04000426 RID: 1062
		private bool _isdefault;

		// Token: 0x04000427 RID: 1063
		private int? _orderid;

		// Token: 0x04000428 RID: 1064
		private bool _issystem;
	}
}
