using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000017 RID: 23
	[InterfaceType(2)]
	[Guid("4EF6100A-AF88-11D0-9846-00C04FC29993")]
	[ComImport]
	public interface IFontEventsDisp
	{
		// Token: 0x0600009D RID: 157
		[DispId(9)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void FontChanged([MarshalAs(UnmanagedType.BStr)] [In] string PropertyName);
	}
}
