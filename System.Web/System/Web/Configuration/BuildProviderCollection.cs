using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006AE RID: 1710
	[ConfigurationCollection(typeof(BuildProvider))]
	public sealed class BuildProviderCollection : ConfigurationElementCollection
	{
		// Token: 0x060052F6 RID: 21238 RVA: 0x00123EA5 File Offset: 0x001220A5
		public BuildProviderCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x060052F7 RID: 21239 RVA: 0x00123EB2 File Offset: 0x001220B2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return BuildProviderCollection._properties;
			}
		}

		// Token: 0x1700179A RID: 6042
		public BuildProvider this[string name]
		{
			get
			{
				return (BuildProvider)base.BaseGet(name);
			}
		}

		// Token: 0x1700179B RID: 6043
		public BuildProvider this[int index]
		{
			get
			{
				return (BuildProvider)base.BaseGet(index);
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

		// Token: 0x060052FB RID: 21243 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(BuildProvider buildProvider)
		{
			this.BaseAdd(buildProvider);
		}

		// Token: 0x060052FC RID: 21244 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x060052FD RID: 21245 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x060052FE RID: 21246 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060052FF RID: 21247 RVA: 0x00123ED5 File Offset: 0x001220D5
		protected override ConfigurationElement CreateNewElement()
		{
			return new BuildProvider();
		}

		// Token: 0x06005300 RID: 21248 RVA: 0x00123EDC File Offset: 0x001220DC
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((BuildProvider)element).Extension;
		}

		// Token: 0x04002B7A RID: 11130
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
