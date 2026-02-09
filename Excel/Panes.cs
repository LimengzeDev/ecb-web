using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200020B RID: 523
	[InterfaceType(2)]
	[Guid("00020894-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Panes
	{
		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x0600298D RID: 10637
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x0600298E RID: 10638
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x0600298F RID: 10639
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06002990 RID: 10640
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x06002991 RID: 10641
		[DispId(170)]
		Pane Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700147F RID: 5247
		[DispId(0)]
		[IndexerName("_Default")]
		Pane this[[In] int Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
