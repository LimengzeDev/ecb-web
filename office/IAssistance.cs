using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000172 RID: 370
	[TypeLibType(4288)]
	[Guid("4291224C-DEFE-485B-8E69-6CF8AA85CB76")]
	[ComImport]
	public interface IAssistance
	{
		// Token: 0x06000BD2 RID: 3026
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowHelp([MarshalAs(UnmanagedType.BStr)] [In] string HelpId = "", [MarshalAs(UnmanagedType.BStr)] [In] string Scope = "");

		// Token: 0x06000BD3 RID: 3027
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SearchHelp([MarshalAs(UnmanagedType.BStr)] [In] string Query, [MarshalAs(UnmanagedType.BStr)] [In] string Scope = "");

		// Token: 0x06000BD4 RID: 3028
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDefaultContext([MarshalAs(UnmanagedType.BStr)] [In] string HelpId);

		// Token: 0x06000BD5 RID: 3029
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearDefaultContext([MarshalAs(UnmanagedType.BStr)] [In] string HelpId);
	}
}
