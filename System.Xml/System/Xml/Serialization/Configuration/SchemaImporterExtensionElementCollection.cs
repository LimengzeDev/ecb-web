using System;
using System.Configuration;

namespace System.Xml.Serialization.Configuration
{
	// Token: 0x020001CF RID: 463
	[ConfigurationCollection(typeof(SchemaImporterExtensionElement))]
	public sealed class SchemaImporterExtensionElementCollection : ConfigurationElementCollection
	{
		// Token: 0x17000676 RID: 1654
		public SchemaImporterExtensionElement this[int index]
		{
			get
			{
				return (SchemaImporterExtensionElement)base.BaseGet(index);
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

		// Token: 0x17000677 RID: 1655
		public SchemaImporterExtensionElement this[string name]
		{
			get
			{
				return (SchemaImporterExtensionElement)base.BaseGet(name);
			}
			set
			{
				if (base.BaseGet(name) != null)
				{
					base.BaseRemove(name);
				}
				this.BaseAdd(value);
			}
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x000AA892 File Offset: 0x000A8A92
		public void Add(SchemaImporterExtensionElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x000AA89B File Offset: 0x000A8A9B
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x000AA8A3 File Offset: 0x000A8AA3
		protected override ConfigurationElement CreateNewElement()
		{
			return new SchemaImporterExtensionElement();
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x000AA8AA File Offset: 0x000A8AAA
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SchemaImporterExtensionElement)element).Key;
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x000AA8B7 File Offset: 0x000A8AB7
		public int IndexOf(SchemaImporterExtensionElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x000AA8C0 File Offset: 0x000A8AC0
		public void Remove(SchemaImporterExtensionElement element)
		{
			base.BaseRemove(element.Key);
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x000AA8CE File Offset: 0x000A8ACE
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x000AA8D7 File Offset: 0x000A8AD7
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
