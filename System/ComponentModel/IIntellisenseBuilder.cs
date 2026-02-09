using System;

namespace System.ComponentModel
{
	// Token: 0x02000561 RID: 1377
	public interface IIntellisenseBuilder
	{
		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06003394 RID: 13204
		string Name { get; }

		// Token: 0x06003395 RID: 13205
		bool Show(string language, string value, ref string newValue);
	}
}
