using System;
using System.Collections;

namespace System.Configuration
{
	// Token: 0x02000098 RID: 152
	[Serializable]
	public class SettingsAttributeDictionary : Hashtable
	{
		// Token: 0x06000592 RID: 1426 RVA: 0x0002297D File Offset: 0x00020B7D
		public SettingsAttributeDictionary()
		{
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00022985 File Offset: 0x00020B85
		public SettingsAttributeDictionary(SettingsAttributeDictionary attributes) : base(attributes)
		{
		}
	}
}
