using System;

namespace System.ComponentModel.Design
{
	// Token: 0x020005ED RID: 1517
	public interface IExtenderProviderService
	{
		// Token: 0x0600381B RID: 14363
		void AddExtenderProvider(IExtenderProvider provider);

		// Token: 0x0600381C RID: 14364
		void RemoveExtenderProvider(IExtenderProvider provider);
	}
}
