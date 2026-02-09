using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000214 RID: 532
	[Guid("000209DC-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface EmailSignature
	{
		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06001919 RID: 6425
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x0600191A RID: 6426
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x0600191B RID: 6427
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x0600191C RID: 6428
		// (set) Token: 0x0600191D RID: 6429
		[DispId(103)]
		string NewMessageSignature { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x0600191E RID: 6430
		// (set) Token: 0x0600191F RID: 6431
		[DispId(104)]
		string ReplyMessageSignature { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06001920 RID: 6432
		[DispId(105)]
		EmailSignatureEntries EmailSignatureEntries { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
