using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D8 RID: 472
	[InterfaceType(2)]
	[Guid("000209F3-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface OCXEvents
	{
		// Token: 0x0600184A RID: 6218
		[DispId(-2147417888)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void GotFocus();

		// Token: 0x0600184B RID: 6219
		[DispId(-2147417887)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void LostFocus();
	}
}
