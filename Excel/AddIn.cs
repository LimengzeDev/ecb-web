using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001D6 RID: 470
	[InterfaceType(2)]
	[Guid("00020857-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface AddIn
	{
		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x060021AC RID: 8620
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x060021AD RID: 8621
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x060021AE RID: 8622
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x060021AF RID: 8623
		[DispId(574)]
		string Author { [DispId(574)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x060021B0 RID: 8624
		[DispId(575)]
		string Comments { [TypeLibFunc(64)] [DispId(575)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x060021B1 RID: 8625
		[DispId(289)]
		string FullName { [DispId(289)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x060021B2 RID: 8626
		// (set) Token: 0x060021B3 RID: 8627
		[DispId(550)]
		bool Installed { [DispId(550)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(550)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x060021B4 RID: 8628
		[DispId(577)]
		string Keywords { [DispId(577)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x060021B5 RID: 8629
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x060021B6 RID: 8630
		[DispId(291)]
		string Path { [DispId(291)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x060021B7 RID: 8631
		[DispId(953)]
		string Subject { [DispId(953)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x060021B8 RID: 8632
		[DispId(199)]
		string Title { [TypeLibFunc(64)] [DispId(199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x060021B9 RID: 8633
		[DispId(1523)]
		string progID { [DispId(1523)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x060021BA RID: 8634
		[DispId(2043)]
		string CLSID { [DispId(2043)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
