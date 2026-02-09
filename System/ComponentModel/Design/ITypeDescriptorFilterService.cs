using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F7 RID: 1527
	public interface ITypeDescriptorFilterService
	{
		// Token: 0x06003849 RID: 14409
		bool FilterAttributes(IComponent component, IDictionary attributes);

		// Token: 0x0600384A RID: 14410
		bool FilterEvents(IComponent component, IDictionary events);

		// Token: 0x0600384B RID: 14411
		bool FilterProperties(IComponent component, IDictionary properties);
	}
}
