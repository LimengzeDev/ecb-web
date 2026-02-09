using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000726 RID: 1830
	[ConfigurationCollection(typeof(string))]
	public sealed class PartialTrustVisibleAssemblyCollection : ConfigurationElementCollection
	{
		// Token: 0x17001986 RID: 6534
		// (get) Token: 0x06005843 RID: 22595 RVA: 0x00134C90 File Offset: 0x00132E90
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PartialTrustVisibleAssemblyCollection._properties;
			}
		}

		// Token: 0x17001987 RID: 6535
		public PartialTrustVisibleAssembly this[int index]
		{
			get
			{
				return (PartialTrustVisibleAssembly)base.BaseGet(index);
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

		// Token: 0x06005846 RID: 22598 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(PartialTrustVisibleAssembly partialTrustVisibleAssembly)
		{
			this.BaseAdd(partialTrustVisibleAssembly);
		}

		// Token: 0x06005847 RID: 22599 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		// Token: 0x06005848 RID: 22600 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005849 RID: 22601 RVA: 0x00134CA5 File Offset: 0x00132EA5
		protected override ConfigurationElement CreateNewElement()
		{
			return new PartialTrustVisibleAssembly();
		}

		// Token: 0x0600584A RID: 22602 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0600584B RID: 22603 RVA: 0x00134CAC File Offset: 0x00132EAC
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((PartialTrustVisibleAssembly)element).AssemblyName;
		}

		// Token: 0x0600584C RID: 22604 RVA: 0x00117C1B File Offset: 0x00115E1B
		internal bool IsRemoved(string key)
		{
			return base.BaseIsRemoved(key);
		}

		// Token: 0x04002EE6 RID: 12006
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
