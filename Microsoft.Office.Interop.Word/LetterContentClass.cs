using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001DE RID: 478
	[ClassInterface(0)]
	[Guid("000209F1-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ComImport]
	public class LetterContentClass : _LetterContent, LetterContent
	{
		// Token: 0x0600186B RID: 6251
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LetterContentClass();

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x0600186C RID: 6252
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x0600186D RID: 6253
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x0600186E RID: 6254
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x0600186F RID: 6255
		[DispId(10)]
		public virtual extern LetterContent Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06001870 RID: 6256
		// (set) Token: 0x06001871 RID: 6257
		[DispId(101)]
		public virtual extern string DateFormat { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06001872 RID: 6258
		// (set) Token: 0x06001873 RID: 6259
		[DispId(102)]
		public virtual extern bool IncludeHeaderFooter { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06001874 RID: 6260
		// (set) Token: 0x06001875 RID: 6261
		[DispId(103)]
		public virtual extern string PageDesign { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06001876 RID: 6262
		// (set) Token: 0x06001877 RID: 6263
		[DispId(104)]
		public virtual extern WdLetterStyle LetterStyle { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06001878 RID: 6264
		// (set) Token: 0x06001879 RID: 6265
		[DispId(105)]
		public virtual extern bool Letterhead { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x0600187A RID: 6266
		// (set) Token: 0x0600187B RID: 6267
		[DispId(106)]
		public virtual extern WdLetterheadLocation LetterheadLocation { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x0600187C RID: 6268
		// (set) Token: 0x0600187D RID: 6269
		[DispId(107)]
		public virtual extern float LetterheadSize { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x0600187E RID: 6270
		// (set) Token: 0x0600187F RID: 6271
		[DispId(108)]
		public virtual extern string RecipientName { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06001880 RID: 6272
		// (set) Token: 0x06001881 RID: 6273
		[DispId(109)]
		public virtual extern string RecipientAddress { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06001882 RID: 6274
		// (set) Token: 0x06001883 RID: 6275
		[DispId(110)]
		public virtual extern string Salutation { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06001884 RID: 6276
		// (set) Token: 0x06001885 RID: 6277
		[DispId(111)]
		public virtual extern WdSalutationType SalutationType { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06001886 RID: 6278
		// (set) Token: 0x06001887 RID: 6279
		[DispId(112)]
		public virtual extern string RecipientReference { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06001888 RID: 6280
		// (set) Token: 0x06001889 RID: 6281
		[DispId(114)]
		public virtual extern string MailingInstructions { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x0600188A RID: 6282
		// (set) Token: 0x0600188B RID: 6283
		[DispId(115)]
		public virtual extern string AttentionLine { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x0600188C RID: 6284
		// (set) Token: 0x0600188D RID: 6285
		[DispId(116)]
		public virtual extern string Subject { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x0600188E RID: 6286
		// (set) Token: 0x0600188F RID: 6287
		[DispId(117)]
		public virtual extern int EnclosureNumber { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06001890 RID: 6288
		// (set) Token: 0x06001891 RID: 6289
		[DispId(118)]
		public virtual extern string CCList { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06001892 RID: 6290
		// (set) Token: 0x06001893 RID: 6291
		[DispId(119)]
		public virtual extern string ReturnAddress { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06001894 RID: 6292
		// (set) Token: 0x06001895 RID: 6293
		[DispId(120)]
		public virtual extern string SenderName { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06001896 RID: 6294
		// (set) Token: 0x06001897 RID: 6295
		[DispId(121)]
		public virtual extern string Closing { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06001898 RID: 6296
		// (set) Token: 0x06001899 RID: 6297
		[DispId(122)]
		public virtual extern string SenderCompany { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x0600189A RID: 6298
		// (set) Token: 0x0600189B RID: 6299
		[DispId(123)]
		public virtual extern string SenderJobTitle { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x0600189C RID: 6300
		// (set) Token: 0x0600189D RID: 6301
		[DispId(124)]
		public virtual extern string SenderInitials { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x0600189E RID: 6302
		// (set) Token: 0x0600189F RID: 6303
		[DispId(125)]
		public virtual extern bool InfoBlock { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x060018A0 RID: 6304
		// (set) Token: 0x060018A1 RID: 6305
		[DispId(126)]
		public virtual extern string RecipientCode { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060018A2 RID: 6306
		// (set) Token: 0x060018A3 RID: 6307
		[DispId(127)]
		public virtual extern WdSalutationGender RecipientGender { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060018A4 RID: 6308
		// (set) Token: 0x060018A5 RID: 6309
		[DispId(128)]
		public virtual extern string ReturnAddressShortForm { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060018A6 RID: 6310
		// (set) Token: 0x060018A7 RID: 6311
		[DispId(129)]
		public virtual extern string SenderCity { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060018A8 RID: 6312
		// (set) Token: 0x060018A9 RID: 6313
		[DispId(130)]
		public virtual extern string SenderCode { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060018AA RID: 6314
		// (set) Token: 0x060018AB RID: 6315
		[DispId(131)]
		public virtual extern WdSalutationGender SenderGender { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060018AC RID: 6316
		// (set) Token: 0x060018AD RID: 6317
		[DispId(132)]
		public virtual extern string SenderReference { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
