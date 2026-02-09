using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001DA RID: 474
	[Guid("0002085E-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[ComImport]
	public interface ToolbarButton
	{
		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x060021E1 RID: 8673
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x060021E2 RID: 8674
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x060021E3 RID: 8675
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x060021E4 RID: 8676
		[DispId(553)]
		bool BuiltIn { [DispId(553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x060021E5 RID: 8677
		// (set) Token: 0x060021E6 RID: 8678
		[DispId(554)]
		bool BuiltInFace { [DispId(554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021E7 RID: 8679
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Interface)] [In] Toolbar Toolbar, [In] int Before);

		// Token: 0x060021E8 RID: 8680
		[DispId(966)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CopyFace();

		// Token: 0x060021E9 RID: 8681
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060021EA RID: 8682
		[DispId(562)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Edit();

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x060021EB RID: 8683
		// (set) Token: 0x060021EC RID: 8684
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x060021ED RID: 8685
		// (set) Token: 0x060021EE RID: 8686
		[DispId(355)]
		int HelpContextID { [DispId(355)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(355)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x060021EF RID: 8687
		// (set) Token: 0x060021F0 RID: 8688
		[DispId(360)]
		string HelpFile { [DispId(360)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(360)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x060021F1 RID: 8689
		[DispId(570)]
		int ID { [DispId(570)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x060021F2 RID: 8690
		[DispId(561)]
		bool IsGap { [DispId(561)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060021F3 RID: 8691
		[DispId(637)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Interface)] [In] Toolbar Toolbar, [In] int Before);

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x060021F4 RID: 8692
		// (set) Token: 0x060021F5 RID: 8693
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x060021F6 RID: 8694
		// (set) Token: 0x060021F7 RID: 8695
		[DispId(596)]
		string OnAction { [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060021F8 RID: 8696
		[DispId(967)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PasteFace();

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x060021F9 RID: 8697
		// (set) Token: 0x060021FA RID: 8698
		[DispId(560)]
		bool Pushed { [DispId(560)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(560)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021FB RID: 8699
		[DispId(555)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x060021FC RID: 8700
		// (set) Token: 0x060021FD RID: 8701
		[DispId(386)]
		string StatusBar { [DispId(386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x060021FE RID: 8702
		// (set) Token: 0x060021FF RID: 8703
		[DispId(122)]
		int Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
