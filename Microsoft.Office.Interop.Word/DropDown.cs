using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000110 RID: 272
	[DefaultMember("Valid")]
	[TypeLibType(4288)]
	[Guid("00020925-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DropDown
	{
		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060009F1 RID: 2545
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060009F2 RID: 2546
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060009F3 RID: 2547
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060009F4 RID: 2548
		[DispId(0)]
		[IndexerName("Valid")]
		bool Valid { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060009F5 RID: 2549
		// (set) Token: 0x060009F6 RID: 2550
		[DispId(1)]
		int Default { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060009F7 RID: 2551
		// (set) Token: 0x060009F8 RID: 2552
		[DispId(2)]
		int Value { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060009F9 RID: 2553
		[DispId(3)]
		ListEntries ListEntries { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
