using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020000E9 RID: 233
	[TypeLibType(4112)]
	[Guid("00020855-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IBorders : IEnumerable
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000675 RID: 1653
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000676 RID: 1654
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000677 RID: 1655
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000678 RID: 1656
		// (set) Token: 0x06000679 RID: 1657
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x0600067A RID: 1658
		// (set) Token: 0x0600067B RID: 1659
		[DispId(97)]
		object ColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600067C RID: 1660
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600067D RID: 1661
		[DispId(170)]
		Border Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600067E RID: 1662
		// (set) Token: 0x0600067F RID: 1663
		[DispId(119)]
		object LineStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000680 RID: 1664
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000681 RID: 1665
		// (set) Token: 0x06000682 RID: 1666
		[DispId(6)]
		object Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000683 RID: 1667
		// (set) Token: 0x06000684 RID: 1668
		[DispId(120)]
		object Weight { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002D9 RID: 729
		[DispId(0)]
		[IndexerName("_Default")]
		Border this[[In] XlBordersIndex Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
