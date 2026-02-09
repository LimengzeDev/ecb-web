using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001D3 RID: 467
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[DefaultMember("_Default")]
	[Guid("00020852-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Style
	{
		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06002160 RID: 8544
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06002161 RID: 8545
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06002162 RID: 8546
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06002163 RID: 8547
		// (set) Token: 0x06002164 RID: 8548
		[DispId(1063)]
		bool AddIndent { [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06002165 RID: 8549
		[DispId(553)]
		bool BuiltIn { [DispId(553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06002166 RID: 8550
		[DispId(435)]
		Borders Borders { [DispId(435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002167 RID: 8551
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06002168 RID: 8552
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06002169 RID: 8553
		// (set) Token: 0x0600216A RID: 8554
		[DispId(262)]
		bool FormulaHidden { [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(262)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x0600216B RID: 8555
		// (set) Token: 0x0600216C RID: 8556
		[DispId(136)]
		XlHAlign HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x0600216D RID: 8557
		// (set) Token: 0x0600216E RID: 8558
		[DispId(413)]
		bool IncludeAlignment { [DispId(413)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(413)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x0600216F RID: 8559
		// (set) Token: 0x06002170 RID: 8560
		[DispId(414)]
		bool IncludeBorder { [DispId(414)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(414)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06002171 RID: 8561
		// (set) Token: 0x06002172 RID: 8562
		[DispId(415)]
		bool IncludeFont { [DispId(415)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(415)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06002173 RID: 8563
		// (set) Token: 0x06002174 RID: 8564
		[DispId(416)]
		bool IncludeNumber { [DispId(416)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(416)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06002175 RID: 8565
		// (set) Token: 0x06002176 RID: 8566
		[DispId(417)]
		bool IncludePatterns { [DispId(417)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(417)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06002177 RID: 8567
		// (set) Token: 0x06002178 RID: 8568
		[DispId(418)]
		bool IncludeProtection { [DispId(418)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(418)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06002179 RID: 8569
		// (set) Token: 0x0600217A RID: 8570
		[DispId(201)]
		int IndentLevel { [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(201)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x0600217B RID: 8571
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x0600217C RID: 8572
		// (set) Token: 0x0600217D RID: 8573
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x0600217E RID: 8574
		// (set) Token: 0x0600217F RID: 8575
		[DispId(208)]
		object MergeCells { [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(208)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06002180 RID: 8576
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06002181 RID: 8577
		[DispId(937)]
		string NameLocal { [DispId(937)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06002182 RID: 8578
		// (set) Token: 0x06002183 RID: 8579
		[DispId(193)]
		string NumberFormat { [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(193)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06002184 RID: 8580
		// (set) Token: 0x06002185 RID: 8581
		[DispId(1097)]
		string NumberFormatLocal { [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1097)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06002186 RID: 8582
		// (set) Token: 0x06002187 RID: 8583
		[DispId(134)]
		XlOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06002188 RID: 8584
		// (set) Token: 0x06002189 RID: 8585
		[DispId(209)]
		bool ShrinkToFit { [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(209)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x0600218A RID: 8586
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x0600218B RID: 8587
		// (set) Token: 0x0600218C RID: 8588
		[DispId(137)]
		XlVAlign VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x0600218D RID: 8589
		// (set) Token: 0x0600218E RID: 8590
		[DispId(276)]
		bool WrapText { [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(276)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x0600218F RID: 8591
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06002190 RID: 8592
		// (set) Token: 0x06002191 RID: 8593
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
