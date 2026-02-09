using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000263 RID: 611
	[Guid("656BBED7-E82D-4B0A-8F97-EC742BA11FFA")]
	[TypeLibType(4288)]
	[ComImport]
	public interface XMLNamespaces : IEnumerable
	{
		// Token: 0x06001BAB RID: 7083
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06001BAC RID: 7084
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06001BAD RID: 7085
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06001BAE RID: 7086
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06001BAF RID: 7087
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E31 RID: 3633
		[DispId(0)]
		XMLNamespace this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001BB1 RID: 7089
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		XMLNamespace Add([MarshalAs(UnmanagedType.BStr)] [In] string Path, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NamespaceURI, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Alias, [In] bool InstallForAllUsers = false);

		// Token: 0x06001BB2 RID: 7090
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InstallManifest([MarshalAs(UnmanagedType.BStr)] [In] string Path, [In] bool InstallForAllUsers = false);
	}
}
