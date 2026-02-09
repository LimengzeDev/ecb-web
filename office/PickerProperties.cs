using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001EC RID: 492
	[Guid("000C03E3-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PickerProperties : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06001136 RID: 4406
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06001137 RID: 4407
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000993 RID: 2451
		[DispId(0)]
		PickerProperty this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06001139 RID: 4409
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600113A RID: 4410
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PickerProperty Add([MarshalAs(UnmanagedType.BStr)] [In] string Id, [MarshalAs(UnmanagedType.BStr)] [In] string Value, [In] MsoPickerField Type);

		// Token: 0x0600113B RID: 4411
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.BStr)] [In] string Id);

		// Token: 0x0600113C RID: 4412
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
