using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000208 RID: 520
	[Guid("000C1734-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface CategoryCollection
	{
		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x0600119E RID: 4510
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x0600119F RID: 4511
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060011A0 RID: 4512
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMsoCategory Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x060011A1 RID: 4513
		[DispId(148)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x060011A2 RID: 4514
		[DispId(149)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009D8 RID: 2520
		[DispId(0)]
		[IndexerName("_Default")]
		IMsoCategory this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
