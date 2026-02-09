using System;

namespace System.Data.Common
{
	// Token: 0x020002DF RID: 735
	public abstract class DbColumn
	{
		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x00126F04 File Offset: 0x00126304
		// (set) Token: 0x06002E18 RID: 11800 RVA: 0x00126F18 File Offset: 0x00126318
		public bool? AllowDBNull { get; protected set; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06002E19 RID: 11801 RVA: 0x00126F2C File Offset: 0x0012632C
		// (set) Token: 0x06002E1A RID: 11802 RVA: 0x00126F40 File Offset: 0x00126340
		public string BaseCatalogName { get; protected set; }

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002E1B RID: 11803 RVA: 0x00126F54 File Offset: 0x00126354
		// (set) Token: 0x06002E1C RID: 11804 RVA: 0x00126F68 File Offset: 0x00126368
		public string BaseColumnName { get; protected set; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06002E1D RID: 11805 RVA: 0x00126F7C File Offset: 0x0012637C
		// (set) Token: 0x06002E1E RID: 11806 RVA: 0x00126F90 File Offset: 0x00126390
		public string BaseSchemaName { get; protected set; }

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x00126FA4 File Offset: 0x001263A4
		// (set) Token: 0x06002E20 RID: 11808 RVA: 0x00126FB8 File Offset: 0x001263B8
		public string BaseServerName { get; protected set; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002E21 RID: 11809 RVA: 0x00126FCC File Offset: 0x001263CC
		// (set) Token: 0x06002E22 RID: 11810 RVA: 0x00126FE0 File Offset: 0x001263E0
		public string BaseTableName { get; protected set; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06002E23 RID: 11811 RVA: 0x00126FF4 File Offset: 0x001263F4
		// (set) Token: 0x06002E24 RID: 11812 RVA: 0x00127008 File Offset: 0x00126408
		public string ColumnName { get; protected set; }

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x0012701C File Offset: 0x0012641C
		// (set) Token: 0x06002E26 RID: 11814 RVA: 0x00127030 File Offset: 0x00126430
		public int? ColumnOrdinal { get; protected set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002E27 RID: 11815 RVA: 0x00127044 File Offset: 0x00126444
		// (set) Token: 0x06002E28 RID: 11816 RVA: 0x00127058 File Offset: 0x00126458
		public int? ColumnSize { get; protected set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06002E29 RID: 11817 RVA: 0x0012706C File Offset: 0x0012646C
		// (set) Token: 0x06002E2A RID: 11818 RVA: 0x00127080 File Offset: 0x00126480
		public bool? IsAliased { get; protected set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06002E2B RID: 11819 RVA: 0x00127094 File Offset: 0x00126494
		// (set) Token: 0x06002E2C RID: 11820 RVA: 0x001270A8 File Offset: 0x001264A8
		public bool? IsAutoIncrement { get; protected set; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06002E2D RID: 11821 RVA: 0x001270BC File Offset: 0x001264BC
		// (set) Token: 0x06002E2E RID: 11822 RVA: 0x001270D0 File Offset: 0x001264D0
		public bool? IsExpression { get; protected set; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06002E2F RID: 11823 RVA: 0x001270E4 File Offset: 0x001264E4
		// (set) Token: 0x06002E30 RID: 11824 RVA: 0x001270F8 File Offset: 0x001264F8
		public bool? IsHidden { get; protected set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06002E31 RID: 11825 RVA: 0x0012710C File Offset: 0x0012650C
		// (set) Token: 0x06002E32 RID: 11826 RVA: 0x00127120 File Offset: 0x00126520
		public bool? IsIdentity { get; protected set; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06002E33 RID: 11827 RVA: 0x00127134 File Offset: 0x00126534
		// (set) Token: 0x06002E34 RID: 11828 RVA: 0x00127148 File Offset: 0x00126548
		public bool? IsKey { get; protected set; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002E35 RID: 11829 RVA: 0x0012715C File Offset: 0x0012655C
		// (set) Token: 0x06002E36 RID: 11830 RVA: 0x00127170 File Offset: 0x00126570
		public bool? IsLong { get; protected set; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06002E37 RID: 11831 RVA: 0x00127184 File Offset: 0x00126584
		// (set) Token: 0x06002E38 RID: 11832 RVA: 0x00127198 File Offset: 0x00126598
		public bool? IsReadOnly { get; protected set; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002E39 RID: 11833 RVA: 0x001271AC File Offset: 0x001265AC
		// (set) Token: 0x06002E3A RID: 11834 RVA: 0x001271C0 File Offset: 0x001265C0
		public bool? IsUnique { get; protected set; }

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06002E3B RID: 11835 RVA: 0x001271D4 File Offset: 0x001265D4
		// (set) Token: 0x06002E3C RID: 11836 RVA: 0x001271E8 File Offset: 0x001265E8
		public int? NumericPrecision { get; protected set; }

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002E3D RID: 11837 RVA: 0x001271FC File Offset: 0x001265FC
		// (set) Token: 0x06002E3E RID: 11838 RVA: 0x00127210 File Offset: 0x00126610
		public int? NumericScale { get; protected set; }

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002E3F RID: 11839 RVA: 0x00127224 File Offset: 0x00126624
		// (set) Token: 0x06002E40 RID: 11840 RVA: 0x00127238 File Offset: 0x00126638
		public string UdtAssemblyQualifiedName { get; protected set; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002E41 RID: 11841 RVA: 0x0012724C File Offset: 0x0012664C
		// (set) Token: 0x06002E42 RID: 11842 RVA: 0x00127260 File Offset: 0x00126660
		public Type DataType { get; protected set; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002E43 RID: 11843 RVA: 0x00127274 File Offset: 0x00126674
		// (set) Token: 0x06002E44 RID: 11844 RVA: 0x00127288 File Offset: 0x00126688
		public string DataTypeName { get; protected set; }

		// Token: 0x17000774 RID: 1908
		public virtual object this[string property]
		{
			get
			{
				uint num = <PrivateImplementationDetails><System_Data_netmodule>.ComputeStringHash(property);
				if (num <= 2477638934U)
				{
					if (num <= 1067318116U)
					{
						if (num <= 687909556U)
						{
							if (num != 405521230U)
							{
								if (num == 687909556U)
								{
									if (property == "ColumnOrdinal")
									{
										return this.ColumnOrdinal;
									}
								}
							}
							else if (property == "DataTypeName")
							{
								return this.DataTypeName;
							}
						}
						else if (num != 720006947U)
						{
							if (num != 1005639113U)
							{
								if (num == 1067318116U)
								{
									if (property == "ColumnName")
									{
										return this.ColumnName;
									}
								}
							}
							else if (property == "IsHidden")
							{
								return this.IsHidden;
							}
						}
						else if (property == "IsLong")
						{
							return this.IsLong;
						}
					}
					else if (num <= 2215472237U)
					{
						if (num != 1154057342U)
						{
							if (num != 1309233724U)
							{
								if (num == 2215472237U)
								{
									if (property == "DataType")
									{
										return this.DataType;
									}
								}
							}
							else if (property == "IsKey")
							{
								return this.IsKey;
							}
						}
						else if (property == "ColumnSize")
						{
							return this.ColumnSize;
						}
					}
					else if (num != 2239129947U)
					{
						if (num != 2380251540U)
						{
							if (num == 2477638934U)
							{
								if (property == "IsUnique")
								{
									return this.IsUnique;
								}
							}
						}
						else if (property == "NumericPrecision")
						{
							return this.NumericPrecision;
						}
					}
					else if (property == "IsExpression")
					{
						return this.IsExpression;
					}
				}
				else if (num <= 3042527364U)
				{
					if (num <= 2711511624U)
					{
						if (num != 2504653387U)
						{
							if (num != 2586490225U)
							{
								if (num == 2711511624U)
								{
									if (property == "BaseServerName")
									{
										return this.BaseServerName;
									}
								}
							}
							else if (property == "UdtAssemblyQualifiedName")
							{
								return this.UdtAssemblyQualifiedName;
							}
						}
						else if (property == "IsIdentity")
						{
							return this.IsIdentity;
						}
					}
					else if (num != 2741140585U)
					{
						if (num != 2757192823U)
						{
							if (num == 3042527364U)
							{
								if (property == "BaseCatalogName")
								{
									return this.BaseCatalogName;
								}
							}
						}
						else if (property == "BaseTableName")
						{
							return this.BaseTableName;
						}
					}
					else if (property == "BaseColumnName")
					{
						return this.BaseColumnName;
					}
				}
				else if (num <= 3656290791U)
				{
					if (num != 3115085976U)
					{
						if (num != 3173893005U)
						{
							if (num == 3656290791U)
							{
								if (property == "IsReadOnly")
								{
									return this.IsReadOnly;
								}
							}
						}
						else if (property == "AllowDBNull")
						{
							return this.AllowDBNull;
						}
					}
					else if (property == "BaseSchemaName")
					{
						return this.BaseSchemaName;
					}
				}
				else if (num != 3912158903U)
				{
					if (num != 3938522122U)
					{
						if (num == 4233439846U)
						{
							if (property == "IsAliased")
							{
								return this.IsAliased;
							}
						}
					}
					else if (property == "NumericScale")
					{
						return this.NumericScale;
					}
				}
				else if (property == "IsAutoIncrement")
				{
					return this.IsAutoIncrement;
				}
				return null;
			}
		}
	}
}
