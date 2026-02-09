using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000130 RID: 304
	[Guid("00024410-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IOLEObjectEvents
	{
		// Token: 0x06001274 RID: 4724
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GotFocus();

		// Token: 0x06001275 RID: 4725
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LostFocus();
	}
}
