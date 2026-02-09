using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001E0 RID: 480
	[TypeLibType(4304)]
	[Guid("000209F7-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IApplicationEvents
	{
		// Token: 0x060018AE RID: 6318
		[TypeLibFunc(65)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x060018AF RID: 6319
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x060018B0 RID: 6320
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentChange();
	}
}
