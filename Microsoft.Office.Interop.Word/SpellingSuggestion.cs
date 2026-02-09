using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000160 RID: 352
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("000209AB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SpellingSuggestion
	{
		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001051 RID: 4177
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001052 RID: 4178
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06001053 RID: 4179
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001054 RID: 4180
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
