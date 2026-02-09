using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000277 RID: 631
	public interface IBindableComponent : IComponent, IDisposable
	{
		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x0600263D RID: 9789
		ControlBindingsCollection DataBindings { get; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x0600263E RID: 9790
		// (set) Token: 0x0600263F RID: 9791
		BindingContext BindingContext { get; set; }
	}
}
