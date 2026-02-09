using System;

namespace log4net.Util
{
	// Token: 0x0200010D RID: 269
	public sealed class ThreadContextProperties : ContextPropertiesBase
	{
		// Token: 0x06000818 RID: 2072 RVA: 0x0001FD79 File Offset: 0x0001ED79
		internal ThreadContextProperties()
		{
		}

		// Token: 0x170001B9 RID: 441
		public override object this[string key]
		{
			get
			{
				object result;
				if (ThreadContextProperties._dictionary != null)
				{
					result = ThreadContextProperties._dictionary[key];
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				this.GetProperties(true)[key] = value;
			}
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0001FDC4 File Offset: 0x0001EDC4
		public void Remove(string key)
		{
			if (ThreadContextProperties._dictionary != null)
			{
				ThreadContextProperties._dictionary.Remove(key);
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0001FDEC File Offset: 0x0001EDEC
		public string[] GetKeys()
		{
			string[] result;
			if (ThreadContextProperties._dictionary != null)
			{
				result = ThreadContextProperties._dictionary.GetKeys();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0001FE1C File Offset: 0x0001EE1C
		public void Clear()
		{
			if (ThreadContextProperties._dictionary != null)
			{
				ThreadContextProperties._dictionary.Clear();
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0001FE44 File Offset: 0x0001EE44
		internal PropertiesDictionary GetProperties(bool create)
		{
			if (ThreadContextProperties._dictionary == null && create)
			{
				ThreadContextProperties._dictionary = new PropertiesDictionary();
			}
			return ThreadContextProperties._dictionary;
		}

		// Token: 0x040002F2 RID: 754
		[ThreadStatic]
		private static PropertiesDictionary _dictionary;
	}
}
