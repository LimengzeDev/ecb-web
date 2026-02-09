using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000107 RID: 263
	[TypeLibType(4288)]
	[Guid("000C0390-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ServerPolicy : _IMsoDispObj
	{
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x0600095B RID: 2395
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x0600095C RID: 2396
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000510 RID: 1296
		[DispId(0)]
		PolicyItem this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600095E RID: 2398
		[DispId(1)]
		string Id { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600095F RID: 2399
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000960 RID: 2400
		[DispId(3)]
		string Description { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000961 RID: 2401
		[DispId(4)]
		string Statement { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000962 RID: 2402
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000963 RID: 2403
		[DispId(6)]
		bool BlockPreview { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000964 RID: 2404
		[DispId(7)]
		object Parent { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
