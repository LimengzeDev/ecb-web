using System;

namespace System.Web.Util
{
	// Token: 0x020001FB RID: 507
	public interface IWebPropertyAccessor
	{
		// Token: 0x06001905 RID: 6405
		object GetProperty(object target);

		// Token: 0x06001906 RID: 6406
		void SetProperty(object target, object value);
	}
}
