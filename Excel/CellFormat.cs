using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000279 RID: 633
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024450-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CellFormat
	{
		// Token: 0x17001B20 RID: 6944
		// (get) Token: 0x06003672 RID: 13938
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B21 RID: 6945
		// (get) Token: 0x06003673 RID: 13939
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B22 RID: 6946
		// (get) Token: 0x06003674 RID: 13940
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B23 RID: 6947
		// (get) Token: 0x06003675 RID: 13941
		// (set) Token: 0x06003676 RID: 13942
		[DispId(435)]
		Borders Borders { [DispId(435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17001B24 RID: 6948
		// (get) Token: 0x06003677 RID: 13943
		// (set) Token: 0x06003678 RID: 13944
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17001B25 RID: 6949
		// (get) Token: 0x06003679 RID: 13945
		// (set) Token: 0x0600367A RID: 13946
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17001B26 RID: 6950
		// (get) Token: 0x0600367B RID: 13947
		// (set) Token: 0x0600367C RID: 13948
		[DispId(193)]
		object NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B27 RID: 6951
		// (get) Token: 0x0600367D RID: 13949
		// (set) Token: 0x0600367E RID: 13950
		[DispId(1097)]
		object NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B28 RID: 6952
		// (get) Token: 0x0600367F RID: 13951
		// (set) Token: 0x06003680 RID: 13952
		[DispId(1063)]
		object AddIndent { [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B29 RID: 6953
		// (get) Token: 0x06003681 RID: 13953
		// (set) Token: 0x06003682 RID: 13954
		[DispId(201)]
		object IndentLevel { [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B2A RID: 6954
		// (get) Token: 0x06003683 RID: 13955
		// (set) Token: 0x06003684 RID: 13956
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B2B RID: 6955
		// (get) Token: 0x06003685 RID: 13957
		// (set) Token: 0x06003686 RID: 13958
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B2C RID: 6956
		// (get) Token: 0x06003687 RID: 13959
		// (set) Token: 0x06003688 RID: 13960
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B2D RID: 6957
		// (get) Token: 0x06003689 RID: 13961
		// (set) Token: 0x0600368A RID: 13962
		[DispId(209)]
		object ShrinkToFit { [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B2E RID: 6958
		// (get) Token: 0x0600368B RID: 13963
		// (set) Token: 0x0600368C RID: 13964
		[DispId(276)]
		object WrapText { [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B2F RID: 6959
		// (get) Token: 0x0600368D RID: 13965
		// (set) Token: 0x0600368E RID: 13966
		[DispId(269)]
		object Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B30 RID: 6960
		// (get) Token: 0x0600368F RID: 13967
		// (set) Token: 0x06003690 RID: 13968
		[DispId(262)]
		object FormulaHidden { [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B31 RID: 6961
		// (get) Token: 0x06003691 RID: 13969
		// (set) Token: 0x06003692 RID: 13970
		[DispId(208)]
		object MergeCells { [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06003693 RID: 13971
		[DispId(111)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Clear();
	}
}
