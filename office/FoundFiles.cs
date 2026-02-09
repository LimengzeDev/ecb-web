using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000083 RID: 131
	[TypeLibType(4176)]
	[Guid("000C0331-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FoundFiles : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x0600053B RID: 1339
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600053C RID: 1340
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002E6 RID: 742
		[DispId(0)]
		string this[[In] int Index]
		{
			[DispId(0)]
			[LCIDConversion(1)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600053E RID: 1342
		[DispId(4)]
		int Count { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600053F RID: 1343
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
