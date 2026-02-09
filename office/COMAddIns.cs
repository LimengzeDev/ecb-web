using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000088 RID: 136
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000C0339-0000-0000-C000-000000000046")]
	[ComImport]
	public interface COMAddIns : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000573 RID: 1395
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000574 RID: 1396
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000575 RID: 1397
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		COMAddIn Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000576 RID: 1398
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000577 RID: 1399
		[DispId(-4)]
		[TypeLibFunc(1025)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000578 RID: 1400
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000579 RID: 1401
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600057A RID: 1402
		[TypeLibFunc(1088)]
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAppModal([In] bool varfModal);
	}
}
