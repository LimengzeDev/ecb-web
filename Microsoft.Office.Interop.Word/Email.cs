using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000215 RID: 533
	[Guid("000209DD-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Email
	{
		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06001921 RID: 6433
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06001922 RID: 6434
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06001923 RID: 6435
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06001924 RID: 6436
		[DispId(105)]
		EmailAuthor CurrentEmailAuthor { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
