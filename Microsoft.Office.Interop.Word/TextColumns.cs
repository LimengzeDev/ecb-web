using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000129 RID: 297
	[TypeLibType(4288)]
	[Guid("00020973-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TextColumns : IEnumerable
	{
		// Token: 0x06000BD3 RID: 3027
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06000BD4 RID: 3028
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06000BD5 RID: 3029
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06000BD6 RID: 3030
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06000BD7 RID: 3031
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06000BD8 RID: 3032
		// (set) Token: 0x06000BD9 RID: 3033
		[DispId(100)]
		int EvenlySpaced { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06000BDA RID: 3034
		// (set) Token: 0x06000BDB RID: 3035
		[DispId(101)]
		int LineBetween { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06000BDC RID: 3036
		// (set) Token: 0x06000BDD RID: 3037
		[DispId(102)]
		float Width { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06000BDE RID: 3038
		// (set) Token: 0x06000BDF RID: 3039
		[DispId(103)]
		float Spacing { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700066F RID: 1647
		[DispId(0)]
		TextColumn this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000BE1 RID: 3041
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextColumn Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Spacing, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EvenlySpaced);

		// Token: 0x06000BE2 RID: 3042
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCount([In] int NumColumns);

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06000BE3 RID: 3043
		// (set) Token: 0x06000BE4 RID: 3044
		[DispId(104)]
		WdFlowDirection FlowDirection { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
