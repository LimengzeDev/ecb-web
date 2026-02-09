using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006D8 RID: 1752
	[ConfigurationCollection(typeof(ExpressionBuilder))]
	public sealed class ExpressionBuilderCollection : ConfigurationElementCollection
	{
		// Token: 0x0600545C RID: 21596 RVA: 0x00123EA5 File Offset: 0x001220A5
		public ExpressionBuilderCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001806 RID: 6150
		// (get) Token: 0x0600545D RID: 21597 RVA: 0x0012794B File Offset: 0x00125B4B
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ExpressionBuilderCollection._properties;
			}
		}

		// Token: 0x17001807 RID: 6151
		public ExpressionBuilder this[string name]
		{
			get
			{
				return (ExpressionBuilder)base.BaseGet(name);
			}
		}

		// Token: 0x17001808 RID: 6152
		public ExpressionBuilder this[int index]
		{
			get
			{
				return (ExpressionBuilder)base.BaseGet(index);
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

		// Token: 0x06005461 RID: 21601 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(ExpressionBuilder buildProvider)
		{
			this.BaseAdd(buildProvider);
		}

		// Token: 0x06005462 RID: 21602 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06005463 RID: 21603 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005464 RID: 21604 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005465 RID: 21605 RVA: 0x0012796E File Offset: 0x00125B6E
		protected override ConfigurationElement CreateNewElement()
		{
			return new ExpressionBuilder();
		}

		// Token: 0x06005466 RID: 21606 RVA: 0x00127975 File Offset: 0x00125B75
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ExpressionBuilder)element).ExpressionPrefix;
		}

		// Token: 0x04002C48 RID: 11336
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
