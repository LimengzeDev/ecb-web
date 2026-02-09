using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200005F RID: 95
	[DefaultMember("Item")]
	[Guid("000C0319-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ShapeNodes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060002E6 RID: 742
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060002E7 RID: 743
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060002E8 RID: 744
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060002E9 RID: 745
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060002EA RID: 746
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeNode Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060002EB RID: 747
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060002EC RID: 748
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] int Index);

		// Token: 0x060002ED RID: 749
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([In] int Index, [In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);

		// Token: 0x060002EE RID: 750
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetEditingType([In] int Index, [In] MsoEditingType EditingType);

		// Token: 0x060002EF RID: 751
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPosition([In] int Index, [In] float X1, [In] float Y1);

		// Token: 0x060002F0 RID: 752
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSegmentType([In] int Index, [In] MsoSegmentType SegmentType);
	}
}
