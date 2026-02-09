using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200001C RID: 28
	[InterfaceType(2)]
	[Guid("0002E131-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface _dispCommandBarControlEvents
	{
		// Token: 0x06000064 RID: 100
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Click([MarshalAs(UnmanagedType.IDispatch)] [In] object CommandBarControl, [In] ref bool handled, [In] ref bool CancelDefault);
	}
}
