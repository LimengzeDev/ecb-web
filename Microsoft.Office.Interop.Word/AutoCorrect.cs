using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000EE RID: 238
	[TypeLibType(4288)]
	[Guid("00020949-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AutoCorrect
	{
		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060007B6 RID: 1974
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060007B7 RID: 1975
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060007B8 RID: 1976
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060007B9 RID: 1977
		// (set) Token: 0x060007BA RID: 1978
		[DispId(1)]
		bool CorrectDays { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060007BB RID: 1979
		// (set) Token: 0x060007BC RID: 1980
		[DispId(2)]
		bool CorrectInitialCaps { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060007BD RID: 1981
		// (set) Token: 0x060007BE RID: 1982
		[DispId(3)]
		bool CorrectSentenceCaps { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060007BF RID: 1983
		// (set) Token: 0x060007C0 RID: 1984
		[DispId(4)]
		bool ReplaceText { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x060007C1 RID: 1985
		[DispId(6)]
		AutoCorrectEntries Entries { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060007C2 RID: 1986
		[DispId(7)]
		FirstLetterExceptions FirstLetterExceptions { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060007C3 RID: 1987
		// (set) Token: 0x060007C4 RID: 1988
		[DispId(8)]
		bool FirstLetterAutoAdd { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060007C5 RID: 1989
		[DispId(9)]
		TwoInitialCapsExceptions TwoInitialCapsExceptions { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060007C6 RID: 1990
		// (set) Token: 0x060007C7 RID: 1991
		[DispId(10)]
		bool TwoInitialCapsAutoAdd { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060007C8 RID: 1992
		// (set) Token: 0x060007C9 RID: 1993
		[DispId(11)]
		bool CorrectCapsLock { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060007CA RID: 1994
		// (set) Token: 0x060007CB RID: 1995
		[DispId(12)]
		bool CorrectHangulAndAlphabet { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060007CC RID: 1996
		[DispId(13)]
		HangulAndAlphabetExceptions HangulAndAlphabetExceptions { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060007CD RID: 1997
		// (set) Token: 0x060007CE RID: 1998
		[DispId(14)]
		bool HangulAndAlphabetAutoAdd { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060007CF RID: 1999
		// (set) Token: 0x060007D0 RID: 2000
		[DispId(15)]
		bool ReplaceTextFromSpellingChecker { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060007D1 RID: 2001
		// (set) Token: 0x060007D2 RID: 2002
		[DispId(16)]
		bool OtherCorrectionsAutoAdd { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060007D3 RID: 2003
		[DispId(17)]
		OtherCorrectionsExceptions OtherCorrectionsExceptions { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060007D4 RID: 2004
		// (set) Token: 0x060007D5 RID: 2005
		[DispId(18)]
		bool CorrectKeyboardSetting { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060007D6 RID: 2006
		// (set) Token: 0x060007D7 RID: 2007
		[DispId(19)]
		bool CorrectTableCells { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060007D8 RID: 2008
		// (set) Token: 0x060007D9 RID: 2009
		[DispId(20)]
		bool DisplayAutoCorrectOptions { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
