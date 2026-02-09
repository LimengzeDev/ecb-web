using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000007 RID: 7
	[DefaultMember("Item")]
	[Guid("000C0319-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ShapeNodes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600004D RID: 77
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600004E RID: 78
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600004F RID: 79
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000050 RID: 80
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000051 RID: 81
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeNode Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000052 RID: 82
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000053 RID: 83
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] int Index);

		// Token: 0x06000054 RID: 84
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([In] int Index, [In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);

		// Token: 0x06000055 RID: 85
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetEditingType([In] int Index, [In] MsoEditingType EditingType);

		// Token: 0x06000056 RID: 86
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPosition([In] int Index, [In] float X1, [In] float Y1);

		// Token: 0x06000057 RID: 87
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSegmentType([In] int Index, [In] MsoSegmentType SegmentType);
	}
}
