using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000125 RID: 293
	[Guid("000CDB0F-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CustomXMLValidationErrors : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000A1D RID: 2589
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000A1E RID: 2590
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000A1F RID: 2591
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000A20 RID: 2592
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000594 RID: 1428
		[DispId(0)]
		CustomXMLValidationError this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000A22 RID: 2594
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode Node, [MarshalAs(UnmanagedType.BStr)] [In] string ErrorName, [MarshalAs(UnmanagedType.BStr)] [In] string ErrorText = "", [In] bool ClearedOnUpdate = true);

		// Token: 0x06000A23 RID: 2595
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
