using System;

namespace System.Web.UI
{
	// Token: 0x02000296 RID: 662
	public interface IAttributeAccessor
	{
		// Token: 0x06001F71 RID: 8049
		string GetAttribute(string key);

		// Token: 0x06001F72 RID: 8050
		void SetAttribute(string key, string value);
	}
}
