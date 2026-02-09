using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E1 RID: 225
	[TypeLibType(4304)]
	[Guid("000C0372-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoEServicesDialog
	{
		// Token: 0x06000855 RID: 2133
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([In] bool ApplyWebComponentChanges = false);

		// Token: 0x06000856 RID: 2134
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddTrustedDomain([MarshalAs(UnmanagedType.BStr)] [In] string Domain);

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000857 RID: 2135
		[DispId(1610743810)]
		string ApplicationName { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000858 RID: 2136
		[DispId(1610743811)]
		object Application { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000859 RID: 2137
		[DispId(1610743812)]
		object WebComponent { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600085A RID: 2138
		[DispId(1610743813)]
		object ClipArt { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
