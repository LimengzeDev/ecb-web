using System;

namespace System.ComponentModel.Design
{
	// Token: 0x020005EF RID: 1519
	public interface IInheritanceService
	{
		// Token: 0x06003824 RID: 14372
		void AddInheritedComponents(IComponent component, IContainer container);

		// Token: 0x06003825 RID: 14373
		InheritanceAttribute GetInheritanceAttribute(IComponent component);
	}
}
