using System;
using System.Reflection;

namespace System.Web.UI
{
	// Token: 0x020002F2 RID: 754
	public abstract class PropertyEntry
	{
		// Token: 0x060022F7 RID: 8951 RVA: 0x000031C1 File Offset: 0x000013C1
		internal PropertyEntry()
		{
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060022F8 RID: 8952 RVA: 0x00071EDF File Offset: 0x000700DF
		// (set) Token: 0x060022F9 RID: 8953 RVA: 0x00071EE7 File Offset: 0x000700E7
		public string Filter
		{
			get
			{
				return this._filter;
			}
			set
			{
				this._filter = value;
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x00071EF0 File Offset: 0x000700F0
		// (set) Token: 0x060022FB RID: 8955 RVA: 0x00071EF8 File Offset: 0x000700F8
		internal int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				this._order = value;
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x060022FC RID: 8956 RVA: 0x00071F01 File Offset: 0x00070101
		// (set) Token: 0x060022FD RID: 8957 RVA: 0x00071F09 File Offset: 0x00070109
		internal int Index
		{
			get
			{
				return this._index;
			}
			set
			{
				this._index = value;
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060022FE RID: 8958 RVA: 0x00071F12 File Offset: 0x00070112
		// (set) Token: 0x060022FF RID: 8959 RVA: 0x00071F1A File Offset: 0x0007011A
		public PropertyInfo PropertyInfo
		{
			get
			{
				return this._propertyInfo;
			}
			set
			{
				this._propertyInfo = value;
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06002300 RID: 8960 RVA: 0x00071F23 File Offset: 0x00070123
		// (set) Token: 0x06002301 RID: 8961 RVA: 0x00071F2B File Offset: 0x0007012B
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

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06002302 RID: 8962 RVA: 0x00071F34 File Offset: 0x00070134
		// (set) Token: 0x06002303 RID: 8963 RVA: 0x00071F3C File Offset: 0x0007013C
		public Type Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06002304 RID: 8964 RVA: 0x00071F45 File Offset: 0x00070145
		public Type DeclaringType
		{
			get
			{
				if (this._propertyInfo == null)
				{
					return null;
				}
				return this._propertyInfo.DeclaringType;
			}
		}

		// Token: 0x04001C8F RID: 7311
		private string _filter;

		// Token: 0x04001C90 RID: 7312
		private PropertyInfo _propertyInfo;

		// Token: 0x04001C91 RID: 7313
		private string _name;

		// Token: 0x04001C92 RID: 7314
		private Type _type;

		// Token: 0x04001C93 RID: 7315
		private int _index;

		// Token: 0x04001C94 RID: 7316
		private int _order;
	}
}
