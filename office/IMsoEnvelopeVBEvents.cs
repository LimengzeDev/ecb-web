using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000B3 RID: 179
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000672AD-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoEnvelopeVBEvents
	{
		// Token: 0x06000707 RID: 1799
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EnvelopeShow();

		// Token: 0x06000708 RID: 1800
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EnvelopeHide();
	}
}
