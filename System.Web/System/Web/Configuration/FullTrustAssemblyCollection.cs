using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006E4 RID: 1764
	[ConfigurationCollection(typeof(string))]
	public sealed class FullTrustAssemblyCollection : ConfigurationElementCollection
	{
		// Token: 0x17001834 RID: 6196
		// (get) Token: 0x060054D8 RID: 21720 RVA: 0x00128803 File Offset: 0x00126A03
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FullTrustAssemblyCollection._properties;
			}
		}

		// Token: 0x17001835 RID: 6197
		public FullTrustAssembly this[int index]
		{
			get
			{
				return (FullTrustAssembly)base.BaseGet(index);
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

		// Token: 0x060054DB RID: 21723 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(FullTrustAssembly fullTrustAssembly)
		{
			this.BaseAdd(fullTrustAssembly);
		}

		// Token: 0x060054DC RID: 21724 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		// Token: 0x060054DD RID: 21725 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x060054DE RID: 21726 RVA: 0x00128818 File Offset: 0x00126A18
		protected override ConfigurationElement CreateNewElement()
		{
			return new FullTrustAssembly();
		}

		// Token: 0x060054DF RID: 21727 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060054E0 RID: 21728 RVA: 0x0012881F File Offset: 0x00126A1F
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((FullTrustAssembly)element).AssemblyName + ((FullTrustAssembly)element).Version;
		}

		// Token: 0x060054E1 RID: 21729 RVA: 0x00117C1B File Offset: 0x00115E1B
		internal bool IsRemoved(string key)
		{
			return base.BaseIsRemoved(key);
		}

		// Token: 0x04002C7F RID: 11391
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
