using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000166 RID: 358
	[TypeLibType(4288)]
	[Guid("000209B3-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Versions : IEnumerable
	{
		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06001083 RID: 4227
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06001084 RID: 4228
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06001085 RID: 4229
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001086 RID: 4230
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06001087 RID: 4231
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06001088 RID: 4232
		// (set) Token: 0x06001089 RID: 4233
		[DispId(3)]
		WdAutoVersions AutoVersion { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000917 RID: 2327
		[DispId(0)]
		Version this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600108B RID: 4235
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Comment);
	}
}
