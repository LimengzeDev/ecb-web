using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000560 RID: 1376
	[Serializable]
	public sealed class PersonalizationStateQuery
	{
		// Token: 0x060045E4 RID: 17892 RVA: 0x000E6558 File Offset: 0x000E4758
		static PersonalizationStateQuery()
		{
			PersonalizationStateQuery._knownPropertyTypeMappings["PathToMatch"] = typeof(string);
			PersonalizationStateQuery._knownPropertyTypeMappings["UserInactiveSinceDate"] = typeof(DateTime);
			PersonalizationStateQuery._knownPropertyTypeMappings["UsernameToMatch"] = typeof(string);
		}

		// Token: 0x060045E5 RID: 17893 RVA: 0x000E65BF File Offset: 0x000E47BF
		public PersonalizationStateQuery()
		{
			this._data = new HybridDictionary(true);
			this._data["UserInactiveSinceDate"] = PersonalizationAdministration.DefaultInactiveSinceDate;
		}

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x060045E6 RID: 17894 RVA: 0x000E65ED File Offset: 0x000E47ED
		// (set) Token: 0x060045E7 RID: 17895 RVA: 0x000E65FF File Offset: 0x000E47FF
		public string PathToMatch
		{
			get
			{
				return (string)this["PathToMatch"];
			}
			set
			{
				if (value != null)
				{
					value = value.Trim();
				}
				this._data["PathToMatch"] = value;
			}
		}

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x060045E8 RID: 17896 RVA: 0x000E6620 File Offset: 0x000E4820
		// (set) Token: 0x060045E9 RID: 17897 RVA: 0x000E663F File Offset: 0x000E483F
		public DateTime UserInactiveSinceDate
		{
			get
			{
				object obj = this["UserInactiveSinceDate"];
				return (DateTime)obj;
			}
			set
			{
				this._data["UserInactiveSinceDate"] = value;
			}
		}

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x060045EA RID: 17898 RVA: 0x000E6657 File Offset: 0x000E4857
		// (set) Token: 0x060045EB RID: 17899 RVA: 0x000E6669 File Offset: 0x000E4869
		public string UsernameToMatch
		{
			get
			{
				return (string)this["UsernameToMatch"];
			}
			set
			{
				if (value != null)
				{
					value = value.Trim();
				}
				this._data["UsernameToMatch"] = value;
			}
		}

		// Token: 0x17001499 RID: 5273
		public object this[string queryKey]
		{
			get
			{
				queryKey = StringUtil.CheckAndTrimString(queryKey, "queryKey");
				return this._data[queryKey];
			}
			set
			{
				queryKey = StringUtil.CheckAndTrimString(queryKey, "queryKey");
				if (PersonalizationStateQuery._knownPropertyTypeMappings.ContainsKey(queryKey))
				{
					Type type = PersonalizationStateQuery._knownPropertyTypeMappings[queryKey];
					if ((value == null && type.IsValueType) || (value != null && !type.IsAssignableFrom(value.GetType())))
					{
						throw new ArgumentException(SR.GetString("PersonalizationStateQuery_IncorrectValueType", new object[]
						{
							queryKey,
							type.FullName
						}));
					}
				}
				this._data[queryKey] = value;
			}
		}

		// Token: 0x04002682 RID: 9858
		private static readonly Dictionary<string, Type> _knownPropertyTypeMappings = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04002683 RID: 9859
		private HybridDictionary _data;
	}
}
