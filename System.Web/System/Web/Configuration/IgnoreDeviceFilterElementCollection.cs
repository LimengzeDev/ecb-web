using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000709 RID: 1801
	[ConfigurationCollection(typeof(IgnoreDeviceFilterElement), AddItemName = "filter", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class IgnoreDeviceFilterElementCollection : ConfigurationElementCollection
	{
		// Token: 0x060056F5 RID: 22261 RVA: 0x00123EA5 File Offset: 0x001220A5
		public IgnoreDeviceFilterElementCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001920 RID: 6432
		// (get) Token: 0x060056F6 RID: 22262 RVA: 0x0012FFB7 File Offset: 0x0012E1B7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return IgnoreDeviceFilterElementCollection._properties;
			}
		}

		// Token: 0x060056F7 RID: 22263 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(IgnoreDeviceFilterElement deviceFilter)
		{
			this.BaseAdd(deviceFilter);
		}

		// Token: 0x060056F8 RID: 22264 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x060056F9 RID: 22265 RVA: 0x001248DC File Offset: 0x00122ADC
		public void Remove(IgnoreDeviceFilterElement deviceFilter)
		{
			base.BaseRemove(this.GetElementKey(deviceFilter));
		}

		// Token: 0x060056FA RID: 22266 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x17001921 RID: 6433
		public IgnoreDeviceFilterElement this[string name]
		{
			get
			{
				return (IgnoreDeviceFilterElement)base.BaseGet(name);
			}
		}

		// Token: 0x17001922 RID: 6434
		public IgnoreDeviceFilterElement this[int index]
		{
			get
			{
				return (IgnoreDeviceFilterElement)base.BaseGet(index);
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

		// Token: 0x060056FE RID: 22270 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060056FF RID: 22271 RVA: 0x0012FFDA File Offset: 0x0012E1DA
		protected override ConfigurationElement CreateNewElement()
		{
			return new IgnoreDeviceFilterElement();
		}

		// Token: 0x06005700 RID: 22272 RVA: 0x0012FFE1 File Offset: 0x0012E1E1
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((IgnoreDeviceFilterElement)element).Name;
		}

		// Token: 0x17001923 RID: 6435
		// (get) Token: 0x06005701 RID: 22273 RVA: 0x0012FFEE File Offset: 0x0012E1EE
		protected override string ElementName
		{
			get
			{
				return "filter";
			}
		}

		// Token: 0x17001924 RID: 6436
		// (get) Token: 0x06005702 RID: 22274 RVA: 0x0000782E File Offset: 0x00005A2E
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x04002E30 RID: 11824
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
