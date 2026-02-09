using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000699 RID: 1689
	[ConfigurationCollection(typeof(AssemblyInfo))]
	public sealed class AssemblyCollection : ConfigurationElementCollection
	{
		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x06005150 RID: 20816 RVA: 0x00117BA7 File Offset: 0x00115DA7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AssemblyCollection._properties;
			}
		}

		// Token: 0x17001752 RID: 5970
		public AssemblyInfo this[int index]
		{
			get
			{
				return (AssemblyInfo)base.BaseGet(index);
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

		// Token: 0x17001753 RID: 5971
		public AssemblyInfo this[string assemblyName]
		{
			get
			{
				return (AssemblyInfo)base.BaseGet(assemblyName);
			}
		}

		// Token: 0x06005154 RID: 20820 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(AssemblyInfo assemblyInformation)
		{
			this.BaseAdd(assemblyInformation);
		}

		// Token: 0x06005155 RID: 20821 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		// Token: 0x06005156 RID: 20822 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005157 RID: 20823 RVA: 0x00117BFF File Offset: 0x00115DFF
		protected override ConfigurationElement CreateNewElement()
		{
			return new AssemblyInfo();
		}

		// Token: 0x06005158 RID: 20824 RVA: 0x00117C06 File Offset: 0x00115E06
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((AssemblyInfo)element).Assembly;
		}

		// Token: 0x06005159 RID: 20825 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0600515A RID: 20826 RVA: 0x00117C1B File Offset: 0x00115E1B
		internal bool IsRemoved(string key)
		{
			return base.BaseIsRemoved(key);
		}

		// Token: 0x04002AF6 RID: 10998
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
