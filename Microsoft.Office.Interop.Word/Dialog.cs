using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000126 RID: 294
	[Guid("000209B8-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[DefaultMember("Type")]
	[ComImport]
	public interface Dialog
	{
		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06000B74 RID: 2932
		[DispId(32003)]
		Application Application { [DispId(32003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06000B75 RID: 2933
		[DispId(32004)]
		int Creator { [DispId(32004)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06000B76 RID: 2934
		[DispId(32005)]
		object Parent { [DispId(32005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06000B77 RID: 2935
		// (set) Token: 0x06000B78 RID: 2936
		[DispId(32002)]
		WdWordDialogTab DefaultTab { [DispId(32002)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32002)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06000B79 RID: 2937
		[DispId(0)]
		[IndexerName("Type")]
		WdWordDialog Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B7A RID: 2938
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TimeOut);

		// Token: 0x06000B7B RID: 2939
		[DispId(338)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Display([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object TimeOut);

		// Token: 0x06000B7C RID: 2940
		[DispId(32001)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x06000B7D RID: 2941
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06000B7E RID: 2942
		[DispId(32006)]
		string CommandName { [DispId(32006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
