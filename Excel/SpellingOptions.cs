using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200028E RID: 654
	[Guid("00024465-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface SpellingOptions
	{
		// Token: 0x17001BCB RID: 7115
		// (get) Token: 0x06003762 RID: 14178
		// (set) Token: 0x06003763 RID: 14179
		[DispId(2220)]
		int DictLang { [DispId(2220)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2220)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BCC RID: 7116
		// (get) Token: 0x06003764 RID: 14180
		// (set) Token: 0x06003765 RID: 14181
		[DispId(2221)]
		string UserDict { [DispId(2221)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2221)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001BCD RID: 7117
		// (get) Token: 0x06003766 RID: 14182
		// (set) Token: 0x06003767 RID: 14183
		[DispId(2222)]
		bool IgnoreCaps { [DispId(2222)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2222)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BCE RID: 7118
		// (get) Token: 0x06003768 RID: 14184
		// (set) Token: 0x06003769 RID: 14185
		[DispId(2223)]
		bool SuggestMainOnly { [DispId(2223)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2223)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BCF RID: 7119
		// (get) Token: 0x0600376A RID: 14186
		// (set) Token: 0x0600376B RID: 14187
		[DispId(2224)]
		bool IgnoreMixedDigits { [DispId(2224)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2224)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BD0 RID: 7120
		// (get) Token: 0x0600376C RID: 14188
		// (set) Token: 0x0600376D RID: 14189
		[DispId(2225)]
		bool IgnoreFileNames { [DispId(2225)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2225)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BD1 RID: 7121
		// (get) Token: 0x0600376E RID: 14190
		// (set) Token: 0x0600376F RID: 14191
		[DispId(2226)]
		bool GermanPostReform { [DispId(2226)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2226)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BD2 RID: 7122
		// (get) Token: 0x06003770 RID: 14192
		// (set) Token: 0x06003771 RID: 14193
		[DispId(2227)]
		bool KoreanCombineAux { [DispId(2227)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2227)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BD3 RID: 7123
		// (get) Token: 0x06003772 RID: 14194
		// (set) Token: 0x06003773 RID: 14195
		[DispId(2228)]
		bool KoreanUseAutoChangeList { [DispId(2228)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2228)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BD4 RID: 7124
		// (get) Token: 0x06003774 RID: 14196
		// (set) Token: 0x06003775 RID: 14197
		[DispId(2229)]
		bool KoreanProcessCompound { [DispId(2229)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2229)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BD5 RID: 7125
		// (get) Token: 0x06003776 RID: 14198
		// (set) Token: 0x06003777 RID: 14199
		[DispId(2230)]
		XlHebrewModes HebrewModes { [DispId(2230)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2230)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001BD6 RID: 7126
		// (get) Token: 0x06003778 RID: 14200
		// (set) Token: 0x06003779 RID: 14201
		[DispId(2231)]
		XlArabicModes ArabicModes { [DispId(2231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
