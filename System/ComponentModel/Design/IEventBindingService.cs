using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x020005EB RID: 1515
	[ComVisible(true)]
	public interface IEventBindingService
	{
		// Token: 0x06003812 RID: 14354
		string CreateUniqueMethodName(IComponent component, EventDescriptor e);

		// Token: 0x06003813 RID: 14355
		ICollection GetCompatibleMethods(EventDescriptor e);

		// Token: 0x06003814 RID: 14356
		EventDescriptor GetEvent(PropertyDescriptor property);

		// Token: 0x06003815 RID: 14357
		PropertyDescriptorCollection GetEventProperties(EventDescriptorCollection events);

		// Token: 0x06003816 RID: 14358
		PropertyDescriptor GetEventProperty(EventDescriptor e);

		// Token: 0x06003817 RID: 14359
		bool ShowCode();

		// Token: 0x06003818 RID: 14360
		bool ShowCode(int lineNumber);

		// Token: 0x06003819 RID: 14361
		bool ShowCode(IComponent component, EventDescriptor e);
	}
}
