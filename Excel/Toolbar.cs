using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001D8 RID: 472
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[Guid("0002085C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Toolbar
	{
		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x060021C3 RID: 8643
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x060021C4 RID: 8644
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x060021C5 RID: 8645
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x060021C6 RID: 8646
		[DispId(553)]
		bool BuiltIn { [DispId(553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060021C7 RID: 8647
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x060021C8 RID: 8648
		// (set) Token: 0x060021C9 RID: 8649
		[DispId(123)]
		int Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x060021CA RID: 8650
		// (set) Token: 0x060021CB RID: 8651
		[DispId(127)]
		int Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x060021CC RID: 8652
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x060021CD RID: 8653
		// (set) Token: 0x060021CE RID: 8654
		[DispId(133)]
		int Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x060021CF RID: 8655
		// (set) Token: 0x060021D0 RID: 8656
		[DispId(176)]
		XlToolbarProtection Protection { [DispId(176)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(176)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021D1 RID: 8657
		[DispId(555)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x060021D2 RID: 8658
		[DispId(964)]
		ToolbarButtons ToolbarButtons { [DispId(964)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x060021D3 RID: 8659
		// (set) Token: 0x060021D4 RID: 8660
		[DispId(126)]
		int Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x060021D5 RID: 8661
		// (set) Token: 0x060021D6 RID: 8662
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x060021D7 RID: 8663
		// (set) Token: 0x060021D8 RID: 8664
		[DispId(122)]
		int Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
