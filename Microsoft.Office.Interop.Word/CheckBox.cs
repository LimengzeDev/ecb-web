using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200010F RID: 271
	[DefaultMember("Valid")]
	[Guid("00020926-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CheckBox
	{
		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060009E5 RID: 2533
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060009E6 RID: 2534
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060009E7 RID: 2535
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060009E8 RID: 2536
		[DispId(0)]
		[IndexerName("Valid")]
		bool Valid { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060009E9 RID: 2537
		// (set) Token: 0x060009EA RID: 2538
		[DispId(1)]
		bool AutoSize { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060009EB RID: 2539
		// (set) Token: 0x060009EC RID: 2540
		[DispId(2)]
		float Size { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060009ED RID: 2541
		// (set) Token: 0x060009EE RID: 2542
		[DispId(3)]
		bool Default { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060009EF RID: 2543
		// (set) Token: 0x060009F0 RID: 2544
		[DispId(4)]
		bool Value { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
