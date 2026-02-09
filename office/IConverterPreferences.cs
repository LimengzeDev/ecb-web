using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001D7 RID: 471
	[TypeLibType(256)]
	[InterfaceType(1)]
	[Guid("000C03D4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IConverterPreferences
	{
		// Token: 0x060010C7 RID: 4295
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrGetMacroEnabled(out int pfMacroEnabled);

		// Token: 0x060010C8 RID: 4296
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrCheckFormat(out int pFormat);

		// Token: 0x060010C9 RID: 4297
		[MethodImpl(MethodImplOptions.InternalCall)]
		void HrGetLossySave(out int pfLossySave);
	}
}
