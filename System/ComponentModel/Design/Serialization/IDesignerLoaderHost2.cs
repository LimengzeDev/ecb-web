using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000607 RID: 1543
	public interface IDesignerLoaderHost2 : IDesignerLoaderHost, IDesignerHost, IServiceContainer, IServiceProvider
	{
		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x060038A1 RID: 14497
		// (set) Token: 0x060038A2 RID: 14498
		bool IgnoreErrorsDuringReload { get; set; }

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x060038A3 RID: 14499
		// (set) Token: 0x060038A4 RID: 14500
		bool CanReloadWithErrors { get; set; }
	}
}
