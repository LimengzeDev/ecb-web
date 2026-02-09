using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000E5 RID: 229
	[Guid("00024411-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDocEvents
	{
		// Token: 0x060005A6 RID: 1446
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x060005A7 RID: 1447
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x060005A8 RID: 1448
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x060005A9 RID: 1449
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060005AA RID: 1450
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x060005AB RID: 1451
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Calculate();

		// Token: 0x060005AC RID: 1452
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Change([MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x060005AD RID: 1453
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FollowHyperlink([MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);

		// Token: 0x060005AE RID: 1454
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotTableUpdate([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
	}
}
