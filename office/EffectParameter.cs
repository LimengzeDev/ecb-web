using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020001F3 RID: 499
	[DefaultMember("Name")]
	[Guid("000C03CF-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface EffectParameter : _IMsoDispObj
	{
		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06001163 RID: 4451
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06001164 RID: 4452
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06001165 RID: 4453
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06001166 RID: 4454
		// (set) Token: 0x06001167 RID: 4455
		[DispId(1)]
		object Value { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
