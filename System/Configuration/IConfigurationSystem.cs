using System;
using System.Runtime.InteropServices;

namespace System.Configuration
{
	// Token: 0x02000090 RID: 144
	[ComVisible(false)]
	public interface IConfigurationSystem
	{
		// Token: 0x06000568 RID: 1384
		object GetConfig(string configKey);

		// Token: 0x06000569 RID: 1385
		void Init();
	}
}
