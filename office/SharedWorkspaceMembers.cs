using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E5 RID: 229
	[Guid("000C0382-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceMembers : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600087C RID: 2172
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600087D RID: 2173
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600087E RID: 2174
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000473 RID: 1139
		[DispId(0)]
		SharedWorkspaceMember this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000880 RID: 2176
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000881 RID: 2177
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SharedWorkspaceMember Add([MarshalAs(UnmanagedType.BStr)] [In] string Email, [MarshalAs(UnmanagedType.BStr)] [In] string DomainName, [MarshalAs(UnmanagedType.BStr)] [In] string DisplayName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Role);

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000882 RID: 2178
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000883 RID: 2179
		[DispId(4)]
		bool ItemCountExceeded { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
