using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022A RID: 554
	[DefaultMember("Name")]
	[Guid("5D311669-EA51-11D3-87CC-00105AA31A34")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MappedDataField
	{
		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06001A2C RID: 6700
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06001A2D RID: 6701
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06001A2E RID: 6702
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06001A2F RID: 6703
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06001A30 RID: 6704
		[DispId(2)]
		string DataFieldName { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06001A31 RID: 6705
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06001A32 RID: 6706
		[DispId(4)]
		string Value { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06001A33 RID: 6707
		// (set) Token: 0x06001A34 RID: 6708
		[DispId(5)]
		int DataFieldIndex { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
