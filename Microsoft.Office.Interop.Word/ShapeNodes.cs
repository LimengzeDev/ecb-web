using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000179 RID: 377
	[TypeLibType(4288)]
	[Guid("000209CE-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeNodes : IEnumerable
	{
		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06001322 RID: 4898
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06001323 RID: 4899
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06001324 RID: 4900
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06001325 RID: 4901
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001326 RID: 4902
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001327 RID: 4903
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] int Index);

		// Token: 0x17000A83 RID: 2691
		[DispId(0)]
		ShapeNode this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001329 RID: 4905
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetEditingType([In] int Index, [In] MsoEditingType EditingType);

		// Token: 0x0600132A RID: 4906
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPosition([In] int Index, [In] float X1, [In] float Y1);

		// Token: 0x0600132B RID: 4907
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSegmentType([In] int Index, [In] MsoSegmentType SegmentType);

		// Token: 0x0600132C RID: 4908
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([In] int Index, [In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);
	}
}
