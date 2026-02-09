using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000216 RID: 534
	[Guid("000209DE-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HorizontalLineFormat
	{
		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06001925 RID: 6437
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06001926 RID: 6438
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06001927 RID: 6439
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06001928 RID: 6440
		// (set) Token: 0x06001929 RID: 6441
		[DispId(2)]
		float PercentWidth { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x0600192A RID: 6442
		// (set) Token: 0x0600192B RID: 6443
		[DispId(3)]
		bool NoShade { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x0600192C RID: 6444
		// (set) Token: 0x0600192D RID: 6445
		[DispId(4)]
		WdHorizontalLineAlignment Alignment { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x0600192E RID: 6446
		// (set) Token: 0x0600192F RID: 6447
		[DispId(5)]
		WdHorizontalLineWidthType WidthType { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
