using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002A8 RID: 680
	[Guid("0002442E-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDummy
	{
		// Token: 0x0600386D RID: 14445
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _ActiveSheetOrChart();

		// Token: 0x0600386E RID: 14446
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RGB();

		// Token: 0x0600386F RID: 14447
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChDir();

		// Token: 0x06003870 RID: 14448
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoScript();

		// Token: 0x06003871 RID: 14449
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DirectObject();

		// Token: 0x06003872 RID: 14450
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshDocument();
	}
}
