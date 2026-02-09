using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200008A RID: 138
	[Guid("000C0353-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface LanguageSettings : _IMsoDispObj
	{
		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600057B RID: 1403
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600057C RID: 1404
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600057D RID: 1405
		[DispId(1)]
		int LanguageID { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600057E RID: 1406
		[DispId(2)]
		bool LanguagePreferredForEditing { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600057F RID: 1407
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
