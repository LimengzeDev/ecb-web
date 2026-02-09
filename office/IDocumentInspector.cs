using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200010F RID: 271
	[Guid("000CD706-0000-0000-C000-000000000046")]
	[TypeLibType(256)]
	[InterfaceType(1)]
	[ComImport]
	public interface IDocumentInspector
	{
		// Token: 0x06000990 RID: 2448
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetInfo([MarshalAs(UnmanagedType.BStr)] out string Name, [MarshalAs(UnmanagedType.BStr)] out string Desc);

		// Token: 0x06000991 RID: 2449
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Inspect([MarshalAs(UnmanagedType.IDispatch)] [In] object Doc, out MsoDocInspectorStatus Status, [MarshalAs(UnmanagedType.BStr)] out string Result, [MarshalAs(UnmanagedType.BStr)] out string Action);

		// Token: 0x06000992 RID: 2450
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Fix([MarshalAs(UnmanagedType.IDispatch)] [In] object Doc, [In] int hwnd, out MsoDocInspectorStatus Status, [MarshalAs(UnmanagedType.BStr)] out string Result);
	}
}
