using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000085 RID: 133
	[Guid("000C0334-0000-0000-C000-000000000046")]
	[TypeLibType(4176)]
	[ComImport]
	public interface PropertyTests : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000547 RID: 1351
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000548 RID: 1352
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F1 RID: 753
		[DispId(0)]
		PropertyTest this[[In] int Index]
		{
			[LCIDConversion(1)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600054A RID: 1354
		[DispId(4)]
		int Count { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600054B RID: 1355
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] MsoCondition Condition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SecondValue, [In] MsoConnector Connector = MsoConnector.msoConnectorAnd);

		// Token: 0x0600054C RID: 1356
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([In] int Index);

		// Token: 0x0600054D RID: 1357
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
