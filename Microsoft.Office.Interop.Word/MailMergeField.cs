using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000117 RID: 279
	[Guid("0002091E-0000-0000-C000-000000000046")]
	[DefaultMember("Type")]
	[TypeLibType(4288)]
	[ComImport]
	public interface MailMergeField
	{
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000A6D RID: 2669
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000A6E RID: 2670
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000A6F RID: 2671
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000A70 RID: 2672
		[DispId(0)]
		[IndexerName("Type")]
		WdFieldType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000A71 RID: 2673
		// (set) Token: 0x06000A72 RID: 2674
		[DispId(3)]
		bool Locked { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000A73 RID: 2675
		// (set) Token: 0x06000A74 RID: 2676
		[DispId(5)]
		Range Code { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000A75 RID: 2677
		[DispId(8)]
		MailMergeField Next { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000A76 RID: 2678
		[DispId(9)]
		MailMergeField Previous { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000A77 RID: 2679
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000A78 RID: 2680
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000A79 RID: 2681
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000A7A RID: 2682
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
