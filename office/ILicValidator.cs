using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DF RID: 223
	[TypeLibType(4304)]
	[Guid("919AA22C-B9AD-11D3-8D59-0050048384E3")]
	[ComImport]
	public interface ILicValidator
	{
		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060007EF RID: 2031
		[DispId(1)]
		object Products { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060007F0 RID: 2032
		// (set) Token: 0x060007F1 RID: 2033
		[DispId(2)]
		int Selection { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
