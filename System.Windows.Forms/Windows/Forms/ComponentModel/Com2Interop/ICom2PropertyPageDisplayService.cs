using System;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004C3 RID: 1219
	public interface ICom2PropertyPageDisplayService
	{
		// Token: 0x06005166 RID: 20838
		void ShowPropertyPage(string title, object component, int dispid, Guid pageGuid, IntPtr parentHandle);
	}
}
