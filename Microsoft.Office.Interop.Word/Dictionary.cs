using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000163 RID: 355
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("000209AD-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Dictionary
	{
		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600106C RID: 4204
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600106D RID: 4205
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x0600106E RID: 4206
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x0600106F RID: 4207
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001070 RID: 4208
		[DispId(1)]
		string Path { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001071 RID: 4209
		// (set) Token: 0x06001072 RID: 4210
		[DispId(2)]
		WdLanguageID LanguageID { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001073 RID: 4211
		[DispId(3)]
		bool ReadOnly { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06001074 RID: 4212
		[DispId(4)]
		WdDictionaryType Type { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06001075 RID: 4213
		// (set) Token: 0x06001076 RID: 4214
		[DispId(5)]
		bool LanguageSpecific { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001077 RID: 4215
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
