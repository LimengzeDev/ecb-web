using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200073C RID: 1852
	[ConfigurationCollection(typeof(ProtocolElement))]
	public sealed class ProtocolCollection : ConfigurationElementCollection
	{
		// Token: 0x170019DA RID: 6618
		// (get) Token: 0x06005947 RID: 22855 RVA: 0x001374A7 File Offset: 0x001356A7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProtocolCollection._properties;
			}
		}

		// Token: 0x170019DB RID: 6619
		// (get) Token: 0x06005948 RID: 22856 RVA: 0x001374AE File Offset: 0x001356AE
		public string[] AllKeys
		{
			get
			{
				return (string[])base.BaseGetAllKeys();
			}
		}

		// Token: 0x06005949 RID: 22857 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(ProtocolElement protocolElement)
		{
			this.BaseAdd(protocolElement);
		}

		// Token: 0x0600594A RID: 22858 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x0600594B RID: 22859 RVA: 0x001248DC File Offset: 0x00122ADC
		public void Remove(ProtocolElement protocolElement)
		{
			base.BaseRemove(this.GetElementKey(protocolElement));
		}

		// Token: 0x0600594C RID: 22860 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x170019DC RID: 6620
		public ProtocolElement this[string name]
		{
			get
			{
				return (ProtocolElement)base.BaseGet(name);
			}
		}

		// Token: 0x170019DD RID: 6621
		public ProtocolElement this[int index]
		{
			get
			{
				return (ProtocolElement)base.BaseGet(index);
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

		// Token: 0x06005950 RID: 22864 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005951 RID: 22865 RVA: 0x001374D7 File Offset: 0x001356D7
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProtocolElement();
		}

		// Token: 0x06005952 RID: 22866 RVA: 0x001374E0 File Offset: 0x001356E0
		protected override object GetElementKey(ConfigurationElement element)
		{
			string name = ((ProtocolElement)element).Name;
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(SR.GetString("Config_collection_add_element_without_key"));
			}
			return name;
		}

		// Token: 0x04002F58 RID: 12120
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
