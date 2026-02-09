using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000DE RID: 222
	public sealed class CompositeProperties
	{
		// Token: 0x0600068E RID: 1678 RVA: 0x0001A608 File Offset: 0x00019608
		internal CompositeProperties()
		{
		}

		// Token: 0x1700015D RID: 349
		public object this[string key]
		{
			get
			{
				object result;
				if (this.m_flattened != null)
				{
					result = this.m_flattened[key];
				}
				else
				{
					foreach (object obj in this.m_nestedProperties)
					{
						ReadOnlyPropertiesDictionary readOnlyPropertiesDictionary = (ReadOnlyPropertiesDictionary)obj;
						if (readOnlyPropertiesDictionary.Contains(key))
						{
							return readOnlyPropertiesDictionary[key];
						}
					}
					result = null;
				}
				return result;
			}
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001A6C8 File Offset: 0x000196C8
		public void Add(ReadOnlyPropertiesDictionary properties)
		{
			this.m_flattened = null;
			this.m_nestedProperties.Add(properties);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001A6E0 File Offset: 0x000196E0
		public PropertiesDictionary Flatten()
		{
			if (this.m_flattened == null)
			{
				this.m_flattened = new PropertiesDictionary();
				int num = this.m_nestedProperties.Count;
				while (--num >= 0)
				{
					ReadOnlyPropertiesDictionary readOnlyPropertiesDictionary = (ReadOnlyPropertiesDictionary)this.m_nestedProperties[num];
					foreach (object obj in ((IEnumerable)readOnlyPropertiesDictionary))
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						this.m_flattened[(string)dictionaryEntry.Key] = dictionaryEntry.Value;
					}
				}
			}
			return this.m_flattened;
		}

		// Token: 0x04000290 RID: 656
		private PropertiesDictionary m_flattened = null;

		// Token: 0x04000291 RID: 657
		private ArrayList m_nestedProperties = new ArrayList();
	}
}
