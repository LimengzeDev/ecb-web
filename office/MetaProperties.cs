using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000104 RID: 260
	[TypeLibType(4288)]
	[Guid("000C038E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MetaProperties : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x0600094A RID: 2378
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x0600094B RID: 2379
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000502 RID: 1282
		[DispId(0)]
		MetaProperty this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600094D RID: 2381
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MetaProperty GetItemByInternalName([MarshalAs(UnmanagedType.BStr)] [In] string InternalName);

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600094E RID: 2382
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600094F RID: 2383
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Validate();

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000950 RID: 2384
		[DispId(4)]
		string ValidationError { [DispId(4)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000951 RID: 2385
		[DispId(5)]
		object Parent { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000952 RID: 2386
		[DispId(6)]
		string SchemaXml { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000953 RID: 2387
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
