using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000212 RID: 530
	[TypeLibType(4288)]
	[Guid("000209D7-0000-0000-C000-000000000046")]
	[ComImport]
	public interface EmailAuthor
	{
		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060018CB RID: 6347
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060018CC RID: 6348
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x060018CD RID: 6349
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x060018CE RID: 6350
		[DispId(103)]
		Style Style { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
