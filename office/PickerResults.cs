using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001EE RID: 494
	[Guid("000C03E5-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PickerResults : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x0600114D RID: 4429
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x0600114E RID: 4430
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009A1 RID: 2465
		[DispId(0)]
		PickerResult this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06001150 RID: 4432
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001151 RID: 4433
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PickerResult Add([MarshalAs(UnmanagedType.BStr)] [In] string Id, [MarshalAs(UnmanagedType.BStr)] [In] string DisplayName, [MarshalAs(UnmanagedType.BStr)] [In] string Type, [MarshalAs(UnmanagedType.BStr)] [In] string SIPId = "", [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ItemData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubItems);

		// Token: 0x06001152 RID: 4434
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
