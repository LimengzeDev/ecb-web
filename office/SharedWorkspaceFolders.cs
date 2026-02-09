using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000ED RID: 237
	[Guid("000C037E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceFolders : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060008B7 RID: 2231
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060008B8 RID: 2232
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008B9 RID: 2233
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700049E RID: 1182
		[DispId(0)]
		SharedWorkspaceFolder this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060008BB RID: 2235
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008BC RID: 2236
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SharedWorkspaceFolder Add([MarshalAs(UnmanagedType.BStr)] [In] string FolderName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ParentFolder);

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060008BD RID: 2237
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060008BE RID: 2238
		[DispId(4)]
		bool ItemCountExceeded { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
