using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel
{
	// Token: 0x02000578 RID: 1400
	[ComVisible(true)]
	public interface ITypeDescriptorContext : IServiceProvider
	{
		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x060033DF RID: 13279
		IContainer Container { get; }

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x060033E0 RID: 13280
		object Instance { get; }

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x060033E1 RID: 13281
		PropertyDescriptor PropertyDescriptor { get; }

		// Token: 0x060033E2 RID: 13282
		bool OnComponentChanging();

		// Token: 0x060033E3 RID: 13283
		void OnComponentChanged();
	}
}
