using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001E3 RID: 483
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[Guid("00020868-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MenuItem
	{
		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x06002259 RID: 8793
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x0600225A RID: 8794
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x0600225B RID: 8795
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x0600225C RID: 8796
		// (set) Token: 0x0600225D RID: 8797
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x0600225E RID: 8798
		// (set) Token: 0x0600225F RID: 8799
		[DispId(599)]
		bool Checked { [DispId(599)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(599)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002260 RID: 8800
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06002261 RID: 8801
		// (set) Token: 0x06002262 RID: 8802
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06002263 RID: 8803
		// (set) Token: 0x06002264 RID: 8804
		[DispId(355)]
		int HelpContextID { [DispId(355)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(355)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06002265 RID: 8805
		// (set) Token: 0x06002266 RID: 8806
		[DispId(360)]
		string HelpFile { [DispId(360)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(360)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06002267 RID: 8807
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06002268 RID: 8808
		// (set) Token: 0x06002269 RID: 8809
		[DispId(596)]
		string OnAction { [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x0600226A RID: 8810
		// (set) Token: 0x0600226B RID: 8811
		[DispId(386)]
		string StatusBar { [DispId(386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
