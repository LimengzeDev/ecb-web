using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001AB RID: 427
	[Guid("00024465-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISpellingOptions
	{
		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06001DD5 RID: 7637
		// (set) Token: 0x06001DD6 RID: 7638
		[DispId(2220)]
		int DictLang { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06001DD7 RID: 7639
		// (set) Token: 0x06001DD8 RID: 7640
		[DispId(2221)]
		string UserDict { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06001DD9 RID: 7641
		// (set) Token: 0x06001DDA RID: 7642
		[DispId(2222)]
		bool IgnoreCaps { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06001DDB RID: 7643
		// (set) Token: 0x06001DDC RID: 7644
		[DispId(2223)]
		bool SuggestMainOnly { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06001DDD RID: 7645
		// (set) Token: 0x06001DDE RID: 7646
		[DispId(2224)]
		bool IgnoreMixedDigits { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06001DDF RID: 7647
		// (set) Token: 0x06001DE0 RID: 7648
		[DispId(2225)]
		bool IgnoreFileNames { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06001DE1 RID: 7649
		// (set) Token: 0x06001DE2 RID: 7650
		[DispId(2226)]
		bool GermanPostReform { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06001DE3 RID: 7651
		// (set) Token: 0x06001DE4 RID: 7652
		[DispId(2227)]
		bool KoreanCombineAux { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06001DE5 RID: 7653
		// (set) Token: 0x06001DE6 RID: 7654
		[DispId(2228)]
		bool KoreanUseAutoChangeList { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06001DE7 RID: 7655
		// (set) Token: 0x06001DE8 RID: 7656
		[DispId(2229)]
		bool KoreanProcessCompound { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06001DE9 RID: 7657
		// (set) Token: 0x06001DEA RID: 7658
		[DispId(2230)]
		XlHebrewModes HebrewModes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06001DEB RID: 7659
		// (set) Token: 0x06001DEC RID: 7660
		[DispId(2231)]
		XlArabicModes ArabicModes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
