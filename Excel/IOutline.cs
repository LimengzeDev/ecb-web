using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200013A RID: 314
	[TypeLibType(4112)]
	[Guid("000208AB-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IOutline
	{
		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x0600147B RID: 5243
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x0600147C RID: 5244
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x0600147D RID: 5245
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x0600147E RID: 5246
		// (set) Token: 0x0600147F RID: 5247
		[DispId(959)]
		bool AutomaticStyles { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001480 RID: 5248
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowLevels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowLevels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnLevels);

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06001481 RID: 5249
		// (set) Token: 0x06001482 RID: 5250
		[DispId(961)]
		XlSummaryColumn SummaryColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06001483 RID: 5251
		// (set) Token: 0x06001484 RID: 5252
		[DispId(902)]
		XlSummaryRow SummaryRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
