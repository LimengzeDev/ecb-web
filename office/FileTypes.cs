using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000BF RID: 191
	[TypeLibType(4160)]
	[Guid("000C036C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FileTypes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x0600071B RID: 1819
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x0600071C RID: 1820
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E6 RID: 998
		[DispId(0)]
		MsoFileType this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600071E RID: 1822
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600071F RID: 1823
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([In] MsoFileType FileType);

		// Token: 0x06000720 RID: 1824
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([In] int Index);

		// Token: 0x06000721 RID: 1825
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
