using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200006E RID: 110
	[TypeLibType(4304)]
	[Guid("000C0326-0000-0000-C000-000000000046")]
	[ComImport]
	public interface BalloonCheckboxes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000492 RID: 1170
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000493 RID: 1171
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000494 RID: 1172
		[DispId(1610809344)]
		string Name { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000495 RID: 1173
		[DispId(1610809345)]
		object Parent { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000287 RID: 647
		[DispId(0)]
		object this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000497 RID: 1175
		// (set) Token: 0x06000498 RID: 1176
		[DispId(1610809347)]
		int Count { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000499 RID: 1177
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
