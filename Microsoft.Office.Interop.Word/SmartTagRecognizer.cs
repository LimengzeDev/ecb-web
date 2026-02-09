using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000250 RID: 592
	[DefaultMember("ProgID")]
	[Guid("15EBE471-0182-4CCE-98D0-B6614D1C32A1")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SmartTagRecognizer
	{
		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06001AF6 RID: 6902
		[DispId(1)]
		string FullName { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06001AF7 RID: 6903
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06001AF8 RID: 6904
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06001AF9 RID: 6905
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06001AFA RID: 6906
		// (set) Token: 0x06001AFB RID: 6907
		[DispId(1003)]
		bool Enabled { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06001AFC RID: 6908
		[DispId(0)]
		[IndexerName("ProgID")]
		string ProgID { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06001AFD RID: 6909
		[DispId(1004)]
		string Caption { [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
