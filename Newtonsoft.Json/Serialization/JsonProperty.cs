using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000095 RID: 149
	public class JsonProperty
	{
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x000190DE File Offset: 0x000172DE
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x000190E6 File Offset: 0x000172E6
		internal JsonContract PropertyContract { get; set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x000190EF File Offset: 0x000172EF
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x000190F7 File Offset: 0x000172F7
		public string PropertyName { get; set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x00019100 File Offset: 0x00017300
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x00019108 File Offset: 0x00017308
		public Type DeclaringType { get; set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x00019111 File Offset: 0x00017311
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x00019119 File Offset: 0x00017319
		public int? Order { get; set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00019122 File Offset: 0x00017322
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x0001912A File Offset: 0x0001732A
		public string UnderlyingName { get; set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00019133 File Offset: 0x00017333
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x0001913B File Offset: 0x0001733B
		public IValueProvider ValueProvider { get; set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00019144 File Offset: 0x00017344
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x0001914C File Offset: 0x0001734C
		public Type PropertyType { get; set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00019155 File Offset: 0x00017355
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x0001915D File Offset: 0x0001735D
		public JsonConverter Converter { get; set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00019166 File Offset: 0x00017366
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x0001916E File Offset: 0x0001736E
		public JsonConverter MemberConverter { get; set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00019177 File Offset: 0x00017377
		// (set) Token: 0x06000756 RID: 1878 RVA: 0x0001917F File Offset: 0x0001737F
		public bool Ignored { get; set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x00019188 File Offset: 0x00017388
		// (set) Token: 0x06000758 RID: 1880 RVA: 0x00019190 File Offset: 0x00017390
		public bool Readable { get; set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00019199 File Offset: 0x00017399
		// (set) Token: 0x0600075A RID: 1882 RVA: 0x000191A1 File Offset: 0x000173A1
		public bool Writable { get; set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x000191AA File Offset: 0x000173AA
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x000191B2 File Offset: 0x000173B2
		public bool HasMemberAttribute { get; set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x000191BB File Offset: 0x000173BB
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x000191C3 File Offset: 0x000173C3
		public object DefaultValue
		{
			get
			{
				return this._defaultValue;
			}
			set
			{
				this._hasExplicitDefaultValue = true;
				this._defaultValue = value;
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x000191D3 File Offset: 0x000173D3
		internal object GetResolvedDefaultValue()
		{
			if (!this._hasExplicitDefaultValue && this.PropertyType != null)
			{
				return ReflectionUtils.GetDefaultValue(this.PropertyType);
			}
			return this._defaultValue;
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00019200 File Offset: 0x00017400
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x00019226 File Offset: 0x00017426
		public Required Required
		{
			get
			{
				Required? required = this._required;
				if (required == null)
				{
					return Required.Default;
				}
				return required.GetValueOrDefault();
			}
			set
			{
				this._required = new Required?(value);
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x00019234 File Offset: 0x00017434
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x0001923C File Offset: 0x0001743C
		public bool? IsReference { get; set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00019245 File Offset: 0x00017445
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x0001924D File Offset: 0x0001744D
		public NullValueHandling? NullValueHandling { get; set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00019256 File Offset: 0x00017456
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x0001925E File Offset: 0x0001745E
		public DefaultValueHandling? DefaultValueHandling { get; set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x00019267 File Offset: 0x00017467
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x0001926F File Offset: 0x0001746F
		public ReferenceLoopHandling? ReferenceLoopHandling { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00019278 File Offset: 0x00017478
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x00019280 File Offset: 0x00017480
		public ObjectCreationHandling? ObjectCreationHandling { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00019289 File Offset: 0x00017489
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x00019291 File Offset: 0x00017491
		public TypeNameHandling? TypeNameHandling { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0001929A File Offset: 0x0001749A
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x000192A2 File Offset: 0x000174A2
		public Predicate<object> ShouldSerialize { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x000192AB File Offset: 0x000174AB
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x000192B3 File Offset: 0x000174B3
		public Predicate<object> GetIsSpecified { get; set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x000192BC File Offset: 0x000174BC
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x000192C4 File Offset: 0x000174C4
		public Action<object, object> SetIsSpecified { get; set; }

		// Token: 0x06000774 RID: 1908 RVA: 0x000192CD File Offset: 0x000174CD
		public override string ToString()
		{
			return this.PropertyName;
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x000192D5 File Offset: 0x000174D5
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x000192DD File Offset: 0x000174DD
		public JsonConverter ItemConverter { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x000192E6 File Offset: 0x000174E6
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x000192EE File Offset: 0x000174EE
		public bool? ItemIsReference { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x000192F7 File Offset: 0x000174F7
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x000192FF File Offset: 0x000174FF
		public TypeNameHandling? ItemTypeNameHandling { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00019308 File Offset: 0x00017508
		// (set) Token: 0x0600077C RID: 1916 RVA: 0x00019310 File Offset: 0x00017510
		public ReferenceLoopHandling? ItemReferenceLoopHandling { get; set; }

		// Token: 0x04000224 RID: 548
		internal Required? _required;

		// Token: 0x04000225 RID: 549
		internal bool _hasExplicitDefaultValue;

		// Token: 0x04000226 RID: 550
		internal object _defaultValue;
	}
}
