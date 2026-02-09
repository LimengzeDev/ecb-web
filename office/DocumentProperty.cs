using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000075 RID: 117
	[TypeLibType(4096)]
	[DefaultMember("Value")]
	[Guid("2DF8D04E-5BFA-101B-BDE5-00AA0044DE52")]
	[ComImport]
	public interface DocumentProperty
	{
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060004F3 RID: 1267
		[DispId(1)]
		object Parent { [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060004F4 RID: 1268
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060004F5 RID: 1269
		// (set) Token: 0x060004F6 RID: 1270
		[DispId(3)]
		string Name { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060004F7 RID: 1271
		// (set) Token: 0x060004F8 RID: 1272
		[DispId(0)]
		[IndexerName("Value")]
		object Value { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060004F9 RID: 1273
		// (set) Token: 0x060004FA RID: 1274
		[DispId(5)]
		MsoDocProperties Type { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060004FB RID: 1275
		// (set) Token: 0x060004FC RID: 1276
		[DispId(6)]
		bool LinkToContent { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060004FD RID: 1277
		// (set) Token: 0x060004FE RID: 1278
		[DispId(7)]
		string LinkSource { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060004FF RID: 1279
		[DispId(1610743820)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000500 RID: 1280
		[DispId(1610743821)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
