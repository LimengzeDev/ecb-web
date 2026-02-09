using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001D2 RID: 466
	[InterfaceType(2)]
	[Guid("00024411-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface DocEvents
	{
		// Token: 0x06002157 RID: 8535
		[DispId(1543)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x06002158 RID: 8536
		[DispId(1537)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06002159 RID: 8537
		[DispId(1534)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x0600215A RID: 8538
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x0600215B RID: 8539
		[DispId(1530)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x0600215C RID: 8540
		[DispId(279)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Calculate();

		// Token: 0x0600215D RID: 8541
		[DispId(1545)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Change([MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x0600215E RID: 8542
		[DispId(1470)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void FollowHyperlink([MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);

		// Token: 0x0600215F RID: 8543
		[DispId(2156)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotTableUpdate([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
	}
}
