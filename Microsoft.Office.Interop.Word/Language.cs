using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000C6 RID: 198
	[Guid("0002096D-0000-0000-C000-000000000046")]
	[DefaultMember("NameLocal")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Language
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600012B RID: 299
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600012C RID: 300
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600012D RID: 301
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600012E RID: 302
		[DispId(10)]
		WdLanguageID ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600012F RID: 303
		[DispId(0)]
		[IndexerName("NameLocal")]
		string NameLocal { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000130 RID: 304
		[DispId(12)]
		string Name { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000131 RID: 305
		[DispId(13)]
		Dictionary ActiveGrammarDictionary { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000132 RID: 306
		[DispId(14)]
		Dictionary ActiveHyphenationDictionary { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000133 RID: 307
		[DispId(15)]
		Dictionary ActiveSpellingDictionary { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000134 RID: 308
		[DispId(16)]
		Dictionary ActiveThesaurusDictionary { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000135 RID: 309
		// (set) Token: 0x06000136 RID: 310
		[DispId(17)]
		string DefaultWritingStyle { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000137 RID: 311
		[DispId(18)]
		object WritingStyleList { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000138 RID: 312
		// (set) Token: 0x06000139 RID: 313
		[DispId(19)]
		WdDictionaryType SpellingDictionaryType { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
