using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000004 RID: 4
	[TypeLibType(4160)]
	[Guid("0002E166-0000-0000-C000-000000000046")]
	[ComImport]
	public interface VBE : Application
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2
		[DispId(100)]
		string Version { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3
		[DispId(107)]
		VBProjects VBProjects { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4
		[DispId(108)]
		CommandBars CommandBars { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000005 RID: 5
		[DispId(109)]
		CodePanes CodePanes { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000006 RID: 6
		[DispId(110)]
		Windows Windows { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000007 RID: 7
		[DispId(111)]
		Events Events { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000008 RID: 8
		// (set) Token: 0x06000009 RID: 9
		[DispId(201)]
		VBProject ActiveVBProject { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000A RID: 10
		[DispId(202)]
		VBComponent SelectedVBComponent { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000B RID: 11
		[DispId(204)]
		Window MainWindow { [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600000C RID: 12
		[DispId(205)]
		Window ActiveWindow { [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600000D RID: 13
		// (set) Token: 0x0600000E RID: 14
		[DispId(206)]
		CodePane ActiveCodePane { [DispId(206)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(206)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600000F RID: 15
		[DispId(209)]
		Addins Addins { [DispId(209)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
