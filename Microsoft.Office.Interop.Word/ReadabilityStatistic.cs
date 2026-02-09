using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000165 RID: 357
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("000209AF-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ReadabilityStatistic
	{
		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x0600107E RID: 4222
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x0600107F RID: 4223
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06001080 RID: 4224
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06001081 RID: 4225
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06001082 RID: 4226
		[DispId(1)]
		float Value { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
