using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000021 RID: 33
	[TypeLibType(4176)]
	[Guid("0002E159-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _ProjectTemplate
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600006C RID: 108
		[DispId(1)]
		Application Application { [DispId(1)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600006D RID: 109
		[DispId(2)]
		Application Parent { [DispId(2)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
