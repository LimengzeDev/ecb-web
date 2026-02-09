using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000253 RID: 595
	[Guid("DB8E3072-E106-4453-8E7C-53056F1D30DC")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartTagTypes : IEnumerable
	{
		// Token: 0x06001B0C RID: 6924
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06001B0D RID: 6925
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06001B0E RID: 6926
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06001B0F RID: 6927
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06001B10 RID: 6928
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DB6 RID: 3510
		[DispId(0)]
		SmartTagType this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001B12 RID: 6930
		[DispId(1003)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadAll();
	}
}
