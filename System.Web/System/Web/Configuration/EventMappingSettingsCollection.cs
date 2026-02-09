using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006D5 RID: 1749
	[ConfigurationCollection(typeof(EventMappingSettings))]
	public sealed class EventMappingSettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x170017FE RID: 6142
		// (get) Token: 0x0600542A RID: 21546 RVA: 0x00127058 File Offset: 0x00125258
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return EventMappingSettingsCollection._properties;
			}
		}

		// Token: 0x170017FF RID: 6143
		public EventMappingSettings this[string key]
		{
			get
			{
				return (EventMappingSettings)base.BaseGet(key);
			}
		}

		// Token: 0x17001800 RID: 6144
		public EventMappingSettings this[int index]
		{
			get
			{
				return (EventMappingSettings)base.BaseGet(index);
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

		// Token: 0x0600542F RID: 21551 RVA: 0x0012707B File Offset: 0x0012527B
		protected override ConfigurationElement CreateNewElement()
		{
			return new EventMappingSettings();
		}

		// Token: 0x06005430 RID: 21552 RVA: 0x00127082 File Offset: 0x00125282
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((EventMappingSettings)element).Name;
		}

		// Token: 0x06005431 RID: 21553 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(EventMappingSettings eventMappingSettings)
		{
			this.BaseAdd(eventMappingSettings);
		}

		// Token: 0x06005432 RID: 21554 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005433 RID: 21555 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005434 RID: 21556 RVA: 0x00118C56 File Offset: 0x00116E56
		public void Insert(int index, EventMappingSettings eventMappingSettings)
		{
			this.BaseAdd(index, eventMappingSettings);
		}

		// Token: 0x06005435 RID: 21557 RVA: 0x00127090 File Offset: 0x00125290
		public int IndexOf(string name)
		{
			ConfigurationElement configurationElement = base.BaseGet(name);
			if (configurationElement == null)
			{
				return -1;
			}
			return base.BaseIndexOf(configurationElement);
		}

		// Token: 0x06005436 RID: 21558 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06005437 RID: 21559 RVA: 0x001270B1 File Offset: 0x001252B1
		public bool Contains(string name)
		{
			return this.IndexOf(name) != -1;
		}

		// Token: 0x04002C40 RID: 11328
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
