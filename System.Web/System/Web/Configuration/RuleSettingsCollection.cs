using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200074B RID: 1867
	[ConfigurationCollection(typeof(RuleSettings))]
	public sealed class RuleSettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x17001A05 RID: 6661
		// (get) Token: 0x060059E7 RID: 23015 RVA: 0x00139BF3 File Offset: 0x00137DF3
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return RuleSettingsCollection._properties;
			}
		}

		// Token: 0x17001A06 RID: 6662
		public RuleSettings this[int index]
		{
			get
			{
				return (RuleSettings)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x17001A07 RID: 6663
		public RuleSettings this[string key]
		{
			get
			{
				return (RuleSettings)base.BaseGet(key);
			}
		}

		// Token: 0x060059EC RID: 23020 RVA: 0x00139C16 File Offset: 0x00137E16
		protected override ConfigurationElement CreateNewElement()
		{
			return new RuleSettings();
		}

		// Token: 0x060059ED RID: 23021 RVA: 0x00139C1D File Offset: 0x00137E1D
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((RuleSettings)element).Name;
		}

		// Token: 0x060059EE RID: 23022 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(RuleSettings ruleSettings)
		{
			this.BaseAdd(ruleSettings);
		}

		// Token: 0x060059EF RID: 23023 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060059F0 RID: 23024 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x060059F1 RID: 23025 RVA: 0x00118C56 File Offset: 0x00116E56
		public void Insert(int index, RuleSettings eventSettings)
		{
			this.BaseAdd(index, eventSettings);
		}

		// Token: 0x060059F2 RID: 23026 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x060059F3 RID: 23027 RVA: 0x00139C2C File Offset: 0x00137E2C
		public int IndexOf(string name)
		{
			ConfigurationElement configurationElement = base.BaseGet(name);
			if (configurationElement == null)
			{
				return -1;
			}
			return base.BaseIndexOf(configurationElement);
		}

		// Token: 0x060059F4 RID: 23028 RVA: 0x00139C4D File Offset: 0x00137E4D
		public bool Contains(string name)
		{
			return this.IndexOf(name) != -1;
		}

		// Token: 0x04002FB9 RID: 12217
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
