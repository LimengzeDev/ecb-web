using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F5 RID: 1525
	[ComVisible(true)]
	public interface IServiceContainer : IServiceProvider
	{
		// Token: 0x06003841 RID: 14401
		void AddService(Type serviceType, object serviceInstance);

		// Token: 0x06003842 RID: 14402
		void AddService(Type serviceType, object serviceInstance, bool promote);

		// Token: 0x06003843 RID: 14403
		void AddService(Type serviceType, ServiceCreatorCallback callback);

		// Token: 0x06003844 RID: 14404
		void AddService(Type serviceType, ServiceCreatorCallback callback, bool promote);

		// Token: 0x06003845 RID: 14405
		void RemoveService(Type serviceType);

		// Token: 0x06003846 RID: 14406
		void RemoveService(Type serviceType, bool promote);
	}
}
