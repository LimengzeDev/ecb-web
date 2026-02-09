using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000151 RID: 337
	[TypeLibType(4288)]
	[Guid("0002099B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SynonymInfo
	{
		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06000E40 RID: 3648
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06000E41 RID: 3649
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06000E42 RID: 3650
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06000E43 RID: 3651
		[DispId(1)]
		string Word { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06000E44 RID: 3652
		[DispId(2)]
		bool Found { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06000E45 RID: 3653
		[DispId(3)]
		int MeaningCount { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06000E46 RID: 3654
		[DispId(4)]
		object MeaningList { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06000E47 RID: 3655
		[DispId(5)]
		object PartOfSpeechList { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06000E48 RID: 3656
		[DispId(7)]
		object SynonymList { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06000E49 RID: 3657
		[DispId(8)]
		object AntonymList { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06000E4A RID: 3658
		[DispId(9)]
		object RelatedExpressionList { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06000E4B RID: 3659
		[DispId(10)]
		object RelatedWordList { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
