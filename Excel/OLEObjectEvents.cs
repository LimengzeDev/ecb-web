using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000219 RID: 537
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[Guid("00024410-0000-0000-C000-000000000046")]
	[ComImport]
	public interface OLEObjectEvents
	{
		// Token: 0x06002C87 RID: 11399
		[DispId(1541)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void GotFocus();

		// Token: 0x06002C88 RID: 11400
		[DispId(1542)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void LostFocus();
	}
}
