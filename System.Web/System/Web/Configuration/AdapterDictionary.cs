using System;
using System.Collections.Specialized;

namespace System.Web.Configuration
{
	// Token: 0x02000697 RID: 1687
	[Serializable]
	public class AdapterDictionary : OrderedDictionary
	{
		// Token: 0x17001746 RID: 5958
		public string this[string key]
		{
			get
			{
				return (string)base[key];
			}
			set
			{
				base[key] = value;
			}
		}
	}
}
