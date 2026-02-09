using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E9 RID: 233
	[TypeLibType(4288)]
	[Guid("000C037A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SharedWorkspaceTasks : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000899 RID: 2201
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600089A RID: 2202
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000486 RID: 1158
		[DispId(0)]
		SharedWorkspaceTask this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x0600089C RID: 2204
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600089D RID: 2205
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SharedWorkspaceTask Add([MarshalAs(UnmanagedType.BStr)] [In] string Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Status, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Priority, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Assignee, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DueDate);

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x0600089E RID: 2206
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x0600089F RID: 2207
		[DispId(4)]
		bool ItemCountExceeded { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008A0 RID: 2208
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
