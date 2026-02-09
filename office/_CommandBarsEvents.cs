using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200008C RID: 140
	[Guid("000C0352-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[ComImport]
	public interface _CommandBarsEvents
	{
		// Token: 0x06000581 RID: 1409
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void OnUpdate();
	}
}
