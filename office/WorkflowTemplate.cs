using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200010D RID: 269
	[TypeLibType(4288)]
	[Guid("000CD902-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WorkflowTemplate : _IMsoDispObj
	{
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000983 RID: 2435
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000984 RID: 2436
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000985 RID: 2437
		[DispId(1)]
		string Id { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000986 RID: 2438
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000987 RID: 2439
		[DispId(3)]
		string Description { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000988 RID: 2440
		[DispId(4)]
		string DocumentLibraryName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000989 RID: 2441
		[DispId(5)]
		string DocumentLibraryURL { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600098A RID: 2442
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show();
	}
}
