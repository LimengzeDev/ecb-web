using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200023C RID: 572
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002442F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Validation
	{
		// Token: 0x17001815 RID: 6165
		// (get) Token: 0x0600314A RID: 12618
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001816 RID: 6166
		// (get) Token: 0x0600314B RID: 12619
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001817 RID: 6167
		// (get) Token: 0x0600314C RID: 12620
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600314D RID: 12621
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Add([In] XlDVType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17001818 RID: 6168
		// (get) Token: 0x0600314E RID: 12622
		[DispId(1605)]
		int AlertStyle { [DispId(1605)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001819 RID: 6169
		// (get) Token: 0x0600314F RID: 12623
		// (set) Token: 0x06003150 RID: 12624
		[DispId(1606)]
		bool IgnoreBlank { [DispId(1606)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1606)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700181A RID: 6170
		// (get) Token: 0x06003151 RID: 12625
		// (set) Token: 0x06003152 RID: 12626
		[DispId(1607)]
		int IMEMode { [DispId(1607)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1607)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700181B RID: 6171
		// (get) Token: 0x06003153 RID: 12627
		// (set) Token: 0x06003154 RID: 12628
		[DispId(1608)]
		bool InCellDropdown { [DispId(1608)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1608)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003155 RID: 12629
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700181C RID: 6172
		// (get) Token: 0x06003156 RID: 12630
		// (set) Token: 0x06003157 RID: 12631
		[DispId(1609)]
		string ErrorMessage { [DispId(1609)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1609)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700181D RID: 6173
		// (get) Token: 0x06003158 RID: 12632
		// (set) Token: 0x06003159 RID: 12633
		[DispId(1610)]
		string ErrorTitle { [DispId(1610)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700181E RID: 6174
		// (get) Token: 0x0600315A RID: 12634
		// (set) Token: 0x0600315B RID: 12635
		[DispId(1611)]
		string InputMessage { [DispId(1611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700181F RID: 6175
		// (get) Token: 0x0600315C RID: 12636
		// (set) Token: 0x0600315D RID: 12637
		[DispId(1612)]
		string InputTitle { [DispId(1612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001820 RID: 6176
		// (get) Token: 0x0600315E RID: 12638
		[DispId(1579)]
		string Formula1 { [DispId(1579)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x0600315F RID: 12639
		[DispId(1580)]
		string Formula2 { [DispId(1580)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003160 RID: 12640
		[DispId(1581)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Modify([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x06003161 RID: 12641
		[DispId(797)]
		int Operator { [DispId(797)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x06003162 RID: 12642
		// (set) Token: 0x06003163 RID: 12643
		[DispId(1613)]
		bool ShowError { [DispId(1613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x06003164 RID: 12644
		// (set) Token: 0x06003165 RID: 12645
		[DispId(1614)]
		bool ShowInput { [DispId(1614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x06003166 RID: 12646
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x06003167 RID: 12647
		[DispId(6)]
		bool Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
