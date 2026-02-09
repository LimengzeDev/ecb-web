using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F2 RID: 242
	[TypeLibType(4288)]
	[Guid("00020945-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FirstLetterException
	{
		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060007F4 RID: 2036
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060007F5 RID: 2037
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060007F6 RID: 2038
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060007F7 RID: 2039
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060007F8 RID: 2040
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060007F9 RID: 2041
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
