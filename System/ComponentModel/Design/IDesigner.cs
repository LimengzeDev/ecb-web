using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	// Token: 0x020005E4 RID: 1508
	[ComVisible(true)]
	public interface IDesigner : IDisposable
	{
		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x060037DC RID: 14300
		IComponent Component { get; }

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x060037DD RID: 14301
		DesignerVerbCollection Verbs { get; }

		// Token: 0x060037DE RID: 14302
		void DoDefaultAction();

		// Token: 0x060037DF RID: 14303
		void Initialize(IComponent component);
	}
}
