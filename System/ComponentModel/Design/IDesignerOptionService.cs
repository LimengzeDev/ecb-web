using System;

namespace System.ComponentModel.Design
{
	// Token: 0x020005E9 RID: 1513
	public interface IDesignerOptionService
	{
		// Token: 0x0600380D RID: 14349
		object GetOptionValue(string pageName, string valueName);

		// Token: 0x0600380E RID: 14350
		void SetOptionValue(string pageName, string valueName, object value);
	}
}
