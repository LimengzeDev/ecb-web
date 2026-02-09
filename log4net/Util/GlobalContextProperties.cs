using System;

namespace log4net.Util
{
	// Token: 0x020000E8 RID: 232
	public sealed class GlobalContextProperties : ContextPropertiesBase
	{
		// Token: 0x060006E2 RID: 1762 RVA: 0x0001B3DA File Offset: 0x0001A3DA
		internal GlobalContextProperties()
		{
		}

		// Token: 0x1700017C RID: 380
		public override object this[string key]
		{
			get
			{
				return this.m_readOnlyProperties[key];
			}
			set
			{
				lock (this.m_syncRoot)
				{
					PropertiesDictionary propertiesDictionary = new PropertiesDictionary(this.m_readOnlyProperties);
					propertiesDictionary[key] = value;
					this.m_readOnlyProperties = new ReadOnlyPropertiesDictionary(propertiesDictionary);
				}
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0001B48C File Offset: 0x0001A48C
		public void Remove(string key)
		{
			lock (this.m_syncRoot)
			{
				if (this.m_readOnlyProperties.Contains(key))
				{
					PropertiesDictionary propertiesDictionary = new PropertiesDictionary(this.m_readOnlyProperties);
					propertiesDictionary.Remove(key);
					this.m_readOnlyProperties = new ReadOnlyPropertiesDictionary(propertiesDictionary);
				}
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001B50C File Offset: 0x0001A50C
		public void Clear()
		{
			lock (this.m_syncRoot)
			{
				this.m_readOnlyProperties = new ReadOnlyPropertiesDictionary();
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001B560 File Offset: 0x0001A560
		internal ReadOnlyPropertiesDictionary GetReadOnlyProperties()
		{
			return this.m_readOnlyProperties;
		}

		// Token: 0x040002A3 RID: 675
		private volatile ReadOnlyPropertiesDictionary m_readOnlyProperties = new ReadOnlyPropertiesDictionary();

		// Token: 0x040002A4 RID: 676
		private readonly object m_syncRoot = new object();
	}
}
