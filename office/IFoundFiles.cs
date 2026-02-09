using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200007B RID: 123
	[TypeLibType(4304)]
	[Guid("000C0338-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IFoundFiles : IEnumerable
	{
		// Token: 0x170002CC RID: 716
		[DispId(0)]
		string this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000509 RID: 1289
		[DispId(1610743809)]
		int Count { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600050A RID: 1290
		[DispId(-4)]
		[TypeLibFunc(1025)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
