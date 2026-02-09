using System;

namespace OA.Model
{
	// Token: 0x0200005A RID: 90
	[Serializable]
	public class OA_Menu
	{
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00006404 File Offset: 0x00004604
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x000063FB File Offset: 0x000045FB
		public int MenuID
		{
			get
			{
				return this._menuid;
			}
			set
			{
				this._menuid = value;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00006415 File Offset: 0x00004615
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x0000640C File Offset: 0x0000460C
		public string MenuName
		{
			get
			{
				return this._menuname;
			}
			set
			{
				this._menuname = value;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00006426 File Offset: 0x00004626
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x0000641D File Offset: 0x0000461D
		public string LoweredMenuName
		{
			get
			{
				return this._loweredmenuname;
			}
			set
			{
				this._loweredmenuname = value;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00006437 File Offset: 0x00004637
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x0000642E File Offset: 0x0000462E
		public string ModuleName
		{
			get
			{
				return this._modulename;
			}
			set
			{
				this._modulename = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00006448 File Offset: 0x00004648
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0000643F File Offset: 0x0000463F
		public string MenuUrl
		{
			get
			{
				return this._menuurl;
			}
			set
			{
				this._menuurl = value;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x00006459 File Offset: 0x00004659
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x00006450 File Offset: 0x00004650
		public string ActiveMenu
		{
			get
			{
				return this._activemenu;
			}
			set
			{
				this._activemenu = value;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0000646A File Offset: 0x0000466A
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x00006461 File Offset: 0x00004661
		public int? ParentID
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0000647B File Offset: 0x0000467B
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x00006472 File Offset: 0x00004672
		public int? MenuDepth
		{
			get
			{
				return this._menudepth;
			}
			set
			{
				this._menudepth = value;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0000648C File Offset: 0x0000468C
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x00006483 File Offset: 0x00004683
		public int? OrderID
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

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0000649D File Offset: 0x0000469D
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x00006494 File Offset: 0x00004694
		public string IcoCss
		{
			get
			{
				return this._icocss;
			}
			set
			{
				this._icocss = value;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x000064AE File Offset: 0x000046AE
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x000064A5 File Offset: 0x000046A5
		public bool IsVisible
		{
			get
			{
				return this._isvisible;
			}
			set
			{
				this._isvisible = value;
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x000064BF File Offset: 0x000046BF
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x000064B6 File Offset: 0x000046B6
		public bool IsGlobal
		{
			get
			{
				return this._isglobal;
			}
			set
			{
				this._isglobal = value;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x000064D0 File Offset: 0x000046D0
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x000064C7 File Offset: 0x000046C7
		public string Target
		{
			get
			{
				return this._target;
			}
			set
			{
				this._target = value;
			}
		}

		// Token: 0x040003C9 RID: 969
		private int _menuid;

		// Token: 0x040003CA RID: 970
		private string _menuname;

		// Token: 0x040003CB RID: 971
		private string _loweredmenuname;

		// Token: 0x040003CC RID: 972
		private string _modulename;

		// Token: 0x040003CD RID: 973
		private string _menuurl;

		// Token: 0x040003CE RID: 974
		private string _activemenu;

		// Token: 0x040003CF RID: 975
		private int? _parentid;

		// Token: 0x040003D0 RID: 976
		private int? _menudepth;

		// Token: 0x040003D1 RID: 977
		private int? _orderid;

		// Token: 0x040003D2 RID: 978
		private string _icocss;

		// Token: 0x040003D3 RID: 979
		private bool _isvisible;

		// Token: 0x040003D4 RID: 980
		private bool _isglobal;

		// Token: 0x040003D5 RID: 981
		private string _target;
	}
}
