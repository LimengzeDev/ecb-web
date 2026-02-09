using System;

namespace System.Windows.Forms.VisualStyles
{
	// Token: 0x02000446 RID: 1094
	public class VisualStyleElement
	{
		// Token: 0x06004CB8 RID: 19640 RVA: 0x0013AD4D File Offset: 0x00138F4D
		private VisualStyleElement(string className, int part, int state)
		{
			this.className = className;
			this.part = part;
			this.state = state;
		}

		// Token: 0x06004CB9 RID: 19641 RVA: 0x0013AD6A File Offset: 0x00138F6A
		public static VisualStyleElement CreateElement(string className, int part, int state)
		{
			return new VisualStyleElement(className, part, state);
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x06004CBA RID: 19642 RVA: 0x0013AD74 File Offset: 0x00138F74
		public string ClassName
		{
			get
			{
				return this.className;
			}
		}

		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x06004CBB RID: 19643 RVA: 0x0013AD7C File Offset: 0x00138F7C
		public int Part
		{
			get
			{
				return this.part;
			}
		}

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x06004CBC RID: 19644 RVA: 0x0013AD84 File Offset: 0x00138F84
		public int State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x04003166 RID: 12646
		internal static readonly int Count = 25;

		// Token: 0x04003167 RID: 12647
		private string className;

		// Token: 0x04003168 RID: 12648
		private int part;

		// Token: 0x04003169 RID: 12649
		private int state;

		// Token: 0x02000809 RID: 2057
		public static class Button
		{
			// Token: 0x0400424D RID: 16973
			private static readonly string className = "BUTTON";

			// Token: 0x020008A9 RID: 2217
			public static class PushButton
			{
				// Token: 0x17001892 RID: 6290
				// (get) Token: 0x06007118 RID: 28952 RVA: 0x0019D5BB File Offset: 0x0019B7BB
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Button.PushButton.normal == null)
						{
							VisualStyleElement.Button.PushButton.normal = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.PushButton.part, 1);
						}
						return VisualStyleElement.Button.PushButton.normal;
					}
				}

				// Token: 0x17001893 RID: 6291
				// (get) Token: 0x06007119 RID: 28953 RVA: 0x0019D5DE File Offset: 0x0019B7DE
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Button.PushButton.hot == null)
						{
							VisualStyleElement.Button.PushButton.hot = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.PushButton.part, 2);
						}
						return VisualStyleElement.Button.PushButton.hot;
					}
				}

				// Token: 0x17001894 RID: 6292
				// (get) Token: 0x0600711A RID: 28954 RVA: 0x0019D601 File Offset: 0x0019B801
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Button.PushButton.pressed == null)
						{
							VisualStyleElement.Button.PushButton.pressed = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.PushButton.part, 3);
						}
						return VisualStyleElement.Button.PushButton.pressed;
					}
				}

				// Token: 0x17001895 RID: 6293
				// (get) Token: 0x0600711B RID: 28955 RVA: 0x0019D624 File Offset: 0x0019B824
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Button.PushButton.disabled == null)
						{
							VisualStyleElement.Button.PushButton.disabled = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.PushButton.part, 4);
						}
						return VisualStyleElement.Button.PushButton.disabled;
					}
				}

				// Token: 0x17001896 RID: 6294
				// (get) Token: 0x0600711C RID: 28956 RVA: 0x0019D647 File Offset: 0x0019B847
				public static VisualStyleElement Default
				{
					get
					{
						if (VisualStyleElement.Button.PushButton._default == null)
						{
							VisualStyleElement.Button.PushButton._default = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.PushButton.part, 5);
						}
						return VisualStyleElement.Button.PushButton._default;
					}
				}

				// Token: 0x04004420 RID: 17440
				private static readonly int part = 1;

				// Token: 0x04004421 RID: 17441
				private static VisualStyleElement normal;

				// Token: 0x04004422 RID: 17442
				private static VisualStyleElement hot;

				// Token: 0x04004423 RID: 17443
				private static VisualStyleElement pressed;

				// Token: 0x04004424 RID: 17444
				private static VisualStyleElement disabled;

				// Token: 0x04004425 RID: 17445
				private static VisualStyleElement _default;
			}

			// Token: 0x020008AA RID: 2218
			public static class RadioButton
			{
				// Token: 0x17001897 RID: 6295
				// (get) Token: 0x0600711E RID: 28958 RVA: 0x0019D672 File Offset: 0x0019B872
				public static VisualStyleElement UncheckedNormal
				{
					get
					{
						if (VisualStyleElement.Button.RadioButton.uncheckednormal == null)
						{
							VisualStyleElement.Button.RadioButton.uncheckednormal = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.RadioButton.part, 1);
						}
						return VisualStyleElement.Button.RadioButton.uncheckednormal;
					}
				}

				// Token: 0x17001898 RID: 6296
				// (get) Token: 0x0600711F RID: 28959 RVA: 0x0019D695 File Offset: 0x0019B895
				public static VisualStyleElement UncheckedHot
				{
					get
					{
						if (VisualStyleElement.Button.RadioButton.uncheckedhot == null)
						{
							VisualStyleElement.Button.RadioButton.uncheckedhot = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.RadioButton.part, 2);
						}
						return VisualStyleElement.Button.RadioButton.uncheckedhot;
					}
				}

				// Token: 0x17001899 RID: 6297
				// (get) Token: 0x06007120 RID: 28960 RVA: 0x0019D6B8 File Offset: 0x0019B8B8
				public static VisualStyleElement UncheckedPressed
				{
					get
					{
						if (VisualStyleElement.Button.RadioButton.uncheckedpressed == null)
						{
							VisualStyleElement.Button.RadioButton.uncheckedpressed = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.RadioButton.part, 3);
						}
						return VisualStyleElement.Button.RadioButton.uncheckedpressed;
					}
				}

				// Token: 0x1700189A RID: 6298
				// (get) Token: 0x06007121 RID: 28961 RVA: 0x0019D6DB File Offset: 0x0019B8DB
				public static VisualStyleElement UncheckedDisabled
				{
					get
					{
						if (VisualStyleElement.Button.RadioButton.uncheckeddisabled == null)
						{
							VisualStyleElement.Button.RadioButton.uncheckeddisabled = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.RadioButton.part, 4);
						}
						return VisualStyleElement.Button.RadioButton.uncheckeddisabled;
					}
				}

				// Token: 0x1700189B RID: 6299
				// (get) Token: 0x06007122 RID: 28962 RVA: 0x0019D6FE File Offset: 0x0019B8FE
				public static VisualStyleElement CheckedNormal
				{
					get
					{
						if (VisualStyleElement.Button.RadioButton.checkednormal == null)
						{
							VisualStyleElement.Button.RadioButton.checkednormal = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.RadioButton.part, 5);
						}
						return VisualStyleElement.Button.RadioButton.checkednormal;
					}
				}

				// Token: 0x1700189C RID: 6300
				// (get) Token: 0x06007123 RID: 28963 RVA: 0x0019D721 File Offset: 0x0019B921
				public static VisualStyleElement CheckedHot
				{
					get
					{
						if (VisualStyleElement.Button.RadioButton.checkedhot == null)
						{
							VisualStyleElement.Button.RadioButton.checkedhot = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.RadioButton.part, 6);
						}
						return VisualStyleElement.Button.RadioButton.checkedhot;
					}
				}

				// Token: 0x1700189D RID: 6301
				// (get) Token: 0x06007124 RID: 28964 RVA: 0x0019D744 File Offset: 0x0019B944
				public static VisualStyleElement CheckedPressed
				{
					get
					{
						if (VisualStyleElement.Button.RadioButton.checkedpressed == null)
						{
							VisualStyleElement.Button.RadioButton.checkedpressed = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.RadioButton.part, 7);
						}
						return VisualStyleElement.Button.RadioButton.checkedpressed;
					}
				}

				// Token: 0x1700189E RID: 6302
				// (get) Token: 0x06007125 RID: 28965 RVA: 0x0019D767 File Offset: 0x0019B967
				public static VisualStyleElement CheckedDisabled
				{
					get
					{
						if (VisualStyleElement.Button.RadioButton.checkeddisabled == null)
						{
							VisualStyleElement.Button.RadioButton.checkeddisabled = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.RadioButton.part, 8);
						}
						return VisualStyleElement.Button.RadioButton.checkeddisabled;
					}
				}

				// Token: 0x04004426 RID: 17446
				private static readonly int part = 2;

				// Token: 0x04004427 RID: 17447
				internal static readonly int HighContrastDisabledPart = 8;

				// Token: 0x04004428 RID: 17448
				private static VisualStyleElement uncheckednormal;

				// Token: 0x04004429 RID: 17449
				private static VisualStyleElement uncheckedhot;

				// Token: 0x0400442A RID: 17450
				private static VisualStyleElement uncheckedpressed;

				// Token: 0x0400442B RID: 17451
				private static VisualStyleElement uncheckeddisabled;

				// Token: 0x0400442C RID: 17452
				private static VisualStyleElement checkednormal;

				// Token: 0x0400442D RID: 17453
				private static VisualStyleElement checkedhot;

				// Token: 0x0400442E RID: 17454
				private static VisualStyleElement checkedpressed;

				// Token: 0x0400442F RID: 17455
				private static VisualStyleElement checkeddisabled;
			}

			// Token: 0x020008AB RID: 2219
			public static class CheckBox
			{
				// Token: 0x1700189F RID: 6303
				// (get) Token: 0x06007127 RID: 28967 RVA: 0x0019D798 File Offset: 0x0019B998
				public static VisualStyleElement UncheckedNormal
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.uncheckednormal == null)
						{
							VisualStyleElement.Button.CheckBox.uncheckednormal = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 1);
						}
						return VisualStyleElement.Button.CheckBox.uncheckednormal;
					}
				}

				// Token: 0x170018A0 RID: 6304
				// (get) Token: 0x06007128 RID: 28968 RVA: 0x0019D7BB File Offset: 0x0019B9BB
				public static VisualStyleElement UncheckedHot
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.uncheckedhot == null)
						{
							VisualStyleElement.Button.CheckBox.uncheckedhot = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 2);
						}
						return VisualStyleElement.Button.CheckBox.uncheckedhot;
					}
				}

				// Token: 0x170018A1 RID: 6305
				// (get) Token: 0x06007129 RID: 28969 RVA: 0x0019D7DE File Offset: 0x0019B9DE
				public static VisualStyleElement UncheckedPressed
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.uncheckedpressed == null)
						{
							VisualStyleElement.Button.CheckBox.uncheckedpressed = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 3);
						}
						return VisualStyleElement.Button.CheckBox.uncheckedpressed;
					}
				}

				// Token: 0x170018A2 RID: 6306
				// (get) Token: 0x0600712A RID: 28970 RVA: 0x0019D801 File Offset: 0x0019BA01
				public static VisualStyleElement UncheckedDisabled
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.uncheckeddisabled == null)
						{
							VisualStyleElement.Button.CheckBox.uncheckeddisabled = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 4);
						}
						return VisualStyleElement.Button.CheckBox.uncheckeddisabled;
					}
				}

				// Token: 0x170018A3 RID: 6307
				// (get) Token: 0x0600712B RID: 28971 RVA: 0x0019D824 File Offset: 0x0019BA24
				public static VisualStyleElement CheckedNormal
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.checkednormal == null)
						{
							VisualStyleElement.Button.CheckBox.checkednormal = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 5);
						}
						return VisualStyleElement.Button.CheckBox.checkednormal;
					}
				}

				// Token: 0x170018A4 RID: 6308
				// (get) Token: 0x0600712C RID: 28972 RVA: 0x0019D847 File Offset: 0x0019BA47
				public static VisualStyleElement CheckedHot
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.checkedhot == null)
						{
							VisualStyleElement.Button.CheckBox.checkedhot = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 6);
						}
						return VisualStyleElement.Button.CheckBox.checkedhot;
					}
				}

				// Token: 0x170018A5 RID: 6309
				// (get) Token: 0x0600712D RID: 28973 RVA: 0x0019D86A File Offset: 0x0019BA6A
				public static VisualStyleElement CheckedPressed
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.checkedpressed == null)
						{
							VisualStyleElement.Button.CheckBox.checkedpressed = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 7);
						}
						return VisualStyleElement.Button.CheckBox.checkedpressed;
					}
				}

				// Token: 0x170018A6 RID: 6310
				// (get) Token: 0x0600712E RID: 28974 RVA: 0x0019D88D File Offset: 0x0019BA8D
				public static VisualStyleElement CheckedDisabled
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.checkeddisabled == null)
						{
							VisualStyleElement.Button.CheckBox.checkeddisabled = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 8);
						}
						return VisualStyleElement.Button.CheckBox.checkeddisabled;
					}
				}

				// Token: 0x170018A7 RID: 6311
				// (get) Token: 0x0600712F RID: 28975 RVA: 0x0019D8B0 File Offset: 0x0019BAB0
				public static VisualStyleElement MixedNormal
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.mixednormal == null)
						{
							VisualStyleElement.Button.CheckBox.mixednormal = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 9);
						}
						return VisualStyleElement.Button.CheckBox.mixednormal;
					}
				}

				// Token: 0x170018A8 RID: 6312
				// (get) Token: 0x06007130 RID: 28976 RVA: 0x0019D8D4 File Offset: 0x0019BAD4
				public static VisualStyleElement MixedHot
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.mixedhot == null)
						{
							VisualStyleElement.Button.CheckBox.mixedhot = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 10);
						}
						return VisualStyleElement.Button.CheckBox.mixedhot;
					}
				}

				// Token: 0x170018A9 RID: 6313
				// (get) Token: 0x06007131 RID: 28977 RVA: 0x0019D8F8 File Offset: 0x0019BAF8
				public static VisualStyleElement MixedPressed
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.mixedpressed == null)
						{
							VisualStyleElement.Button.CheckBox.mixedpressed = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 11);
						}
						return VisualStyleElement.Button.CheckBox.mixedpressed;
					}
				}

				// Token: 0x170018AA RID: 6314
				// (get) Token: 0x06007132 RID: 28978 RVA: 0x0019D91C File Offset: 0x0019BB1C
				public static VisualStyleElement MixedDisabled
				{
					get
					{
						if (VisualStyleElement.Button.CheckBox.mixeddisabled == null)
						{
							VisualStyleElement.Button.CheckBox.mixeddisabled = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.CheckBox.part, 12);
						}
						return VisualStyleElement.Button.CheckBox.mixeddisabled;
					}
				}

				// Token: 0x04004430 RID: 17456
				private static readonly int part = 3;

				// Token: 0x04004431 RID: 17457
				internal static readonly int HighContrastDisabledPart = 9;

				// Token: 0x04004432 RID: 17458
				private static VisualStyleElement uncheckednormal;

				// Token: 0x04004433 RID: 17459
				private static VisualStyleElement uncheckedhot;

				// Token: 0x04004434 RID: 17460
				private static VisualStyleElement uncheckedpressed;

				// Token: 0x04004435 RID: 17461
				private static VisualStyleElement uncheckeddisabled;

				// Token: 0x04004436 RID: 17462
				private static VisualStyleElement checkednormal;

				// Token: 0x04004437 RID: 17463
				private static VisualStyleElement checkedhot;

				// Token: 0x04004438 RID: 17464
				private static VisualStyleElement checkedpressed;

				// Token: 0x04004439 RID: 17465
				private static VisualStyleElement checkeddisabled;

				// Token: 0x0400443A RID: 17466
				private static VisualStyleElement mixednormal;

				// Token: 0x0400443B RID: 17467
				private static VisualStyleElement mixedhot;

				// Token: 0x0400443C RID: 17468
				private static VisualStyleElement mixedpressed;

				// Token: 0x0400443D RID: 17469
				private static VisualStyleElement mixeddisabled;
			}

			// Token: 0x020008AC RID: 2220
			public static class GroupBox
			{
				// Token: 0x170018AB RID: 6315
				// (get) Token: 0x06007134 RID: 28980 RVA: 0x0019D94F File Offset: 0x0019BB4F
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Button.GroupBox.normal == null)
						{
							VisualStyleElement.Button.GroupBox.normal = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.GroupBox.part, 1);
						}
						return VisualStyleElement.Button.GroupBox.normal;
					}
				}

				// Token: 0x170018AC RID: 6316
				// (get) Token: 0x06007135 RID: 28981 RVA: 0x0019D972 File Offset: 0x0019BB72
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Button.GroupBox.disabled == null)
						{
							VisualStyleElement.Button.GroupBox.disabled = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.GroupBox.part, 2);
						}
						return VisualStyleElement.Button.GroupBox.disabled;
					}
				}

				// Token: 0x0400443E RID: 17470
				private static readonly int part = 4;

				// Token: 0x0400443F RID: 17471
				internal static readonly int HighContrastDisabledPart = 10;

				// Token: 0x04004440 RID: 17472
				private static VisualStyleElement normal;

				// Token: 0x04004441 RID: 17473
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008AD RID: 2221
			public static class UserButton
			{
				// Token: 0x170018AD RID: 6317
				// (get) Token: 0x06007137 RID: 28983 RVA: 0x0019D9A4 File Offset: 0x0019BBA4
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Button.UserButton.normal == null)
						{
							VisualStyleElement.Button.UserButton.normal = new VisualStyleElement(VisualStyleElement.Button.className, VisualStyleElement.Button.UserButton.part, 0);
						}
						return VisualStyleElement.Button.UserButton.normal;
					}
				}

				// Token: 0x04004442 RID: 17474
				private static readonly int part = 5;

				// Token: 0x04004443 RID: 17475
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x0200080A RID: 2058
		public static class ComboBox
		{
			// Token: 0x0400424E RID: 16974
			private static readonly string className = "COMBOBOX";

			// Token: 0x020008AE RID: 2222
			public static class DropDownButton
			{
				// Token: 0x170018AE RID: 6318
				// (get) Token: 0x06007139 RID: 28985 RVA: 0x0019D9CF File Offset: 0x0019BBCF
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ComboBox.DropDownButton.normal == null)
						{
							VisualStyleElement.ComboBox.DropDownButton.normal = new VisualStyleElement(VisualStyleElement.ComboBox.className, VisualStyleElement.ComboBox.DropDownButton.part, 1);
						}
						return VisualStyleElement.ComboBox.DropDownButton.normal;
					}
				}

				// Token: 0x170018AF RID: 6319
				// (get) Token: 0x0600713A RID: 28986 RVA: 0x0019D9F2 File Offset: 0x0019BBF2
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ComboBox.DropDownButton.hot == null)
						{
							VisualStyleElement.ComboBox.DropDownButton.hot = new VisualStyleElement(VisualStyleElement.ComboBox.className, VisualStyleElement.ComboBox.DropDownButton.part, 2);
						}
						return VisualStyleElement.ComboBox.DropDownButton.hot;
					}
				}

				// Token: 0x170018B0 RID: 6320
				// (get) Token: 0x0600713B RID: 28987 RVA: 0x0019DA15 File Offset: 0x0019BC15
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ComboBox.DropDownButton.pressed == null)
						{
							VisualStyleElement.ComboBox.DropDownButton.pressed = new VisualStyleElement(VisualStyleElement.ComboBox.className, VisualStyleElement.ComboBox.DropDownButton.part, 3);
						}
						return VisualStyleElement.ComboBox.DropDownButton.pressed;
					}
				}

				// Token: 0x170018B1 RID: 6321
				// (get) Token: 0x0600713C RID: 28988 RVA: 0x0019DA38 File Offset: 0x0019BC38
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ComboBox.DropDownButton.disabled == null)
						{
							VisualStyleElement.ComboBox.DropDownButton.disabled = new VisualStyleElement(VisualStyleElement.ComboBox.className, VisualStyleElement.ComboBox.DropDownButton.part, 4);
						}
						return VisualStyleElement.ComboBox.DropDownButton.disabled;
					}
				}

				// Token: 0x04004444 RID: 17476
				private static readonly int part = 1;

				// Token: 0x04004445 RID: 17477
				private static VisualStyleElement normal;

				// Token: 0x04004446 RID: 17478
				private static VisualStyleElement hot;

				// Token: 0x04004447 RID: 17479
				private static VisualStyleElement pressed;

				// Token: 0x04004448 RID: 17480
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008AF RID: 2223
			internal static class Border
			{
				// Token: 0x170018B2 RID: 6322
				// (get) Token: 0x0600713E RID: 28990 RVA: 0x0019DA63 File Offset: 0x0019BC63
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ComboBox.Border.normal == null)
						{
							VisualStyleElement.ComboBox.Border.normal = new VisualStyleElement(VisualStyleElement.ComboBox.className, 4, 3);
						}
						return VisualStyleElement.ComboBox.Border.normal;
					}
				}

				// Token: 0x04004449 RID: 17481
				private const int part = 4;

				// Token: 0x0400444A RID: 17482
				private static VisualStyleElement normal;
			}

			// Token: 0x020008B0 RID: 2224
			internal static class ReadOnlyButton
			{
				// Token: 0x170018B3 RID: 6323
				// (get) Token: 0x0600713F RID: 28991 RVA: 0x0019DA82 File Offset: 0x0019BC82
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ComboBox.ReadOnlyButton.normal == null)
						{
							VisualStyleElement.ComboBox.ReadOnlyButton.normal = new VisualStyleElement(VisualStyleElement.ComboBox.className, 5, 2);
						}
						return VisualStyleElement.ComboBox.ReadOnlyButton.normal;
					}
				}

				// Token: 0x0400444B RID: 17483
				private const int part = 5;

				// Token: 0x0400444C RID: 17484
				private static VisualStyleElement normal;
			}

			// Token: 0x020008B1 RID: 2225
			internal static class DropDownButtonRight
			{
				// Token: 0x170018B4 RID: 6324
				// (get) Token: 0x06007140 RID: 28992 RVA: 0x0019DAA1 File Offset: 0x0019BCA1
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ComboBox.DropDownButtonRight.normal == null)
						{
							VisualStyleElement.ComboBox.DropDownButtonRight.normal = new VisualStyleElement(VisualStyleElement.ComboBox.className, 6, 1);
						}
						return VisualStyleElement.ComboBox.DropDownButtonRight.normal;
					}
				}

				// Token: 0x0400444D RID: 17485
				private const int part = 6;

				// Token: 0x0400444E RID: 17486
				private static VisualStyleElement normal;
			}

			// Token: 0x020008B2 RID: 2226
			internal static class DropDownButtonLeft
			{
				// Token: 0x170018B5 RID: 6325
				// (get) Token: 0x06007141 RID: 28993 RVA: 0x0019DAC0 File Offset: 0x0019BCC0
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ComboBox.DropDownButtonLeft.normal == null)
						{
							VisualStyleElement.ComboBox.DropDownButtonLeft.normal = new VisualStyleElement(VisualStyleElement.ComboBox.className, 7, 2);
						}
						return VisualStyleElement.ComboBox.DropDownButtonLeft.normal;
					}
				}

				// Token: 0x0400444F RID: 17487
				private const int part = 7;

				// Token: 0x04004450 RID: 17488
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x0200080B RID: 2059
		public static class Page
		{
			// Token: 0x0400424F RID: 16975
			private static readonly string className = "PAGE";

			// Token: 0x020008B3 RID: 2227
			public static class Up
			{
				// Token: 0x170018B6 RID: 6326
				// (get) Token: 0x06007142 RID: 28994 RVA: 0x0019DADF File Offset: 0x0019BCDF
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Page.Up.normal == null)
						{
							VisualStyleElement.Page.Up.normal = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.Up.part, 1);
						}
						return VisualStyleElement.Page.Up.normal;
					}
				}

				// Token: 0x170018B7 RID: 6327
				// (get) Token: 0x06007143 RID: 28995 RVA: 0x0019DB02 File Offset: 0x0019BD02
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Page.Up.hot == null)
						{
							VisualStyleElement.Page.Up.hot = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.Up.part, 2);
						}
						return VisualStyleElement.Page.Up.hot;
					}
				}

				// Token: 0x170018B8 RID: 6328
				// (get) Token: 0x06007144 RID: 28996 RVA: 0x0019DB25 File Offset: 0x0019BD25
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Page.Up.pressed == null)
						{
							VisualStyleElement.Page.Up.pressed = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.Up.part, 3);
						}
						return VisualStyleElement.Page.Up.pressed;
					}
				}

				// Token: 0x170018B9 RID: 6329
				// (get) Token: 0x06007145 RID: 28997 RVA: 0x0019DB48 File Offset: 0x0019BD48
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Page.Up.disabled == null)
						{
							VisualStyleElement.Page.Up.disabled = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.Up.part, 4);
						}
						return VisualStyleElement.Page.Up.disabled;
					}
				}

				// Token: 0x04004451 RID: 17489
				private static readonly int part = 1;

				// Token: 0x04004452 RID: 17490
				private static VisualStyleElement normal;

				// Token: 0x04004453 RID: 17491
				private static VisualStyleElement hot;

				// Token: 0x04004454 RID: 17492
				private static VisualStyleElement pressed;

				// Token: 0x04004455 RID: 17493
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008B4 RID: 2228
			public static class Down
			{
				// Token: 0x170018BA RID: 6330
				// (get) Token: 0x06007147 RID: 28999 RVA: 0x0019DB73 File Offset: 0x0019BD73
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Page.Down.normal == null)
						{
							VisualStyleElement.Page.Down.normal = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.Down.part, 1);
						}
						return VisualStyleElement.Page.Down.normal;
					}
				}

				// Token: 0x170018BB RID: 6331
				// (get) Token: 0x06007148 RID: 29000 RVA: 0x0019DB96 File Offset: 0x0019BD96
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Page.Down.hot == null)
						{
							VisualStyleElement.Page.Down.hot = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.Down.part, 2);
						}
						return VisualStyleElement.Page.Down.hot;
					}
				}

				// Token: 0x170018BC RID: 6332
				// (get) Token: 0x06007149 RID: 29001 RVA: 0x0019DBB9 File Offset: 0x0019BDB9
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Page.Down.pressed == null)
						{
							VisualStyleElement.Page.Down.pressed = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.Down.part, 3);
						}
						return VisualStyleElement.Page.Down.pressed;
					}
				}

				// Token: 0x170018BD RID: 6333
				// (get) Token: 0x0600714A RID: 29002 RVA: 0x0019DBDC File Offset: 0x0019BDDC
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Page.Down.disabled == null)
						{
							VisualStyleElement.Page.Down.disabled = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.Down.part, 4);
						}
						return VisualStyleElement.Page.Down.disabled;
					}
				}

				// Token: 0x04004456 RID: 17494
				private static readonly int part = 2;

				// Token: 0x04004457 RID: 17495
				private static VisualStyleElement normal;

				// Token: 0x04004458 RID: 17496
				private static VisualStyleElement hot;

				// Token: 0x04004459 RID: 17497
				private static VisualStyleElement pressed;

				// Token: 0x0400445A RID: 17498
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008B5 RID: 2229
			public static class UpHorizontal
			{
				// Token: 0x170018BE RID: 6334
				// (get) Token: 0x0600714C RID: 29004 RVA: 0x0019DC07 File Offset: 0x0019BE07
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Page.UpHorizontal.normal == null)
						{
							VisualStyleElement.Page.UpHorizontal.normal = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.UpHorizontal.part, 1);
						}
						return VisualStyleElement.Page.UpHorizontal.normal;
					}
				}

				// Token: 0x170018BF RID: 6335
				// (get) Token: 0x0600714D RID: 29005 RVA: 0x0019DC2A File Offset: 0x0019BE2A
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Page.UpHorizontal.hot == null)
						{
							VisualStyleElement.Page.UpHorizontal.hot = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.UpHorizontal.part, 2);
						}
						return VisualStyleElement.Page.UpHorizontal.hot;
					}
				}

				// Token: 0x170018C0 RID: 6336
				// (get) Token: 0x0600714E RID: 29006 RVA: 0x0019DC4D File Offset: 0x0019BE4D
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Page.UpHorizontal.pressed == null)
						{
							VisualStyleElement.Page.UpHorizontal.pressed = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.UpHorizontal.part, 3);
						}
						return VisualStyleElement.Page.UpHorizontal.pressed;
					}
				}

				// Token: 0x170018C1 RID: 6337
				// (get) Token: 0x0600714F RID: 29007 RVA: 0x0019DC70 File Offset: 0x0019BE70
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Page.UpHorizontal.disabled == null)
						{
							VisualStyleElement.Page.UpHorizontal.disabled = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.UpHorizontal.part, 4);
						}
						return VisualStyleElement.Page.UpHorizontal.disabled;
					}
				}

				// Token: 0x0400445B RID: 17499
				private static readonly int part = 3;

				// Token: 0x0400445C RID: 17500
				private static VisualStyleElement normal;

				// Token: 0x0400445D RID: 17501
				private static VisualStyleElement hot;

				// Token: 0x0400445E RID: 17502
				private static VisualStyleElement pressed;

				// Token: 0x0400445F RID: 17503
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008B6 RID: 2230
			public static class DownHorizontal
			{
				// Token: 0x170018C2 RID: 6338
				// (get) Token: 0x06007151 RID: 29009 RVA: 0x0019DC9B File Offset: 0x0019BE9B
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Page.DownHorizontal.normal == null)
						{
							VisualStyleElement.Page.DownHorizontal.normal = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.DownHorizontal.part, 1);
						}
						return VisualStyleElement.Page.DownHorizontal.normal;
					}
				}

				// Token: 0x170018C3 RID: 6339
				// (get) Token: 0x06007152 RID: 29010 RVA: 0x0019DCBE File Offset: 0x0019BEBE
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Page.DownHorizontal.hot == null)
						{
							VisualStyleElement.Page.DownHorizontal.hot = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.DownHorizontal.part, 2);
						}
						return VisualStyleElement.Page.DownHorizontal.hot;
					}
				}

				// Token: 0x170018C4 RID: 6340
				// (get) Token: 0x06007153 RID: 29011 RVA: 0x0019DCE1 File Offset: 0x0019BEE1
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Page.DownHorizontal.pressed == null)
						{
							VisualStyleElement.Page.DownHorizontal.pressed = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.DownHorizontal.part, 3);
						}
						return VisualStyleElement.Page.DownHorizontal.pressed;
					}
				}

				// Token: 0x170018C5 RID: 6341
				// (get) Token: 0x06007154 RID: 29012 RVA: 0x0019DD04 File Offset: 0x0019BF04
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Page.DownHorizontal.disabled == null)
						{
							VisualStyleElement.Page.DownHorizontal.disabled = new VisualStyleElement(VisualStyleElement.Page.className, VisualStyleElement.Page.DownHorizontal.part, 4);
						}
						return VisualStyleElement.Page.DownHorizontal.disabled;
					}
				}

				// Token: 0x04004460 RID: 17504
				private static readonly int part = 4;

				// Token: 0x04004461 RID: 17505
				private static VisualStyleElement normal;

				// Token: 0x04004462 RID: 17506
				private static VisualStyleElement hot;

				// Token: 0x04004463 RID: 17507
				private static VisualStyleElement pressed;

				// Token: 0x04004464 RID: 17508
				private static VisualStyleElement disabled;
			}
		}

		// Token: 0x0200080C RID: 2060
		public static class Spin
		{
			// Token: 0x04004250 RID: 16976
			private static readonly string className = "SPIN";

			// Token: 0x020008B7 RID: 2231
			public static class Up
			{
				// Token: 0x170018C6 RID: 6342
				// (get) Token: 0x06007156 RID: 29014 RVA: 0x0019DD2F File Offset: 0x0019BF2F
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Spin.Up.normal == null)
						{
							VisualStyleElement.Spin.Up.normal = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.Up.part, 1);
						}
						return VisualStyleElement.Spin.Up.normal;
					}
				}

				// Token: 0x170018C7 RID: 6343
				// (get) Token: 0x06007157 RID: 29015 RVA: 0x0019DD52 File Offset: 0x0019BF52
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Spin.Up.hot == null)
						{
							VisualStyleElement.Spin.Up.hot = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.Up.part, 2);
						}
						return VisualStyleElement.Spin.Up.hot;
					}
				}

				// Token: 0x170018C8 RID: 6344
				// (get) Token: 0x06007158 RID: 29016 RVA: 0x0019DD75 File Offset: 0x0019BF75
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Spin.Up.pressed == null)
						{
							VisualStyleElement.Spin.Up.pressed = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.Up.part, 3);
						}
						return VisualStyleElement.Spin.Up.pressed;
					}
				}

				// Token: 0x170018C9 RID: 6345
				// (get) Token: 0x06007159 RID: 29017 RVA: 0x0019DD98 File Offset: 0x0019BF98
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Spin.Up.disabled == null)
						{
							VisualStyleElement.Spin.Up.disabled = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.Up.part, 4);
						}
						return VisualStyleElement.Spin.Up.disabled;
					}
				}

				// Token: 0x04004465 RID: 17509
				private static readonly int part = 1;

				// Token: 0x04004466 RID: 17510
				private static VisualStyleElement normal;

				// Token: 0x04004467 RID: 17511
				private static VisualStyleElement hot;

				// Token: 0x04004468 RID: 17512
				private static VisualStyleElement pressed;

				// Token: 0x04004469 RID: 17513
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008B8 RID: 2232
			public static class Down
			{
				// Token: 0x170018CA RID: 6346
				// (get) Token: 0x0600715B RID: 29019 RVA: 0x0019DDC3 File Offset: 0x0019BFC3
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Spin.Down.normal == null)
						{
							VisualStyleElement.Spin.Down.normal = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.Down.part, 1);
						}
						return VisualStyleElement.Spin.Down.normal;
					}
				}

				// Token: 0x170018CB RID: 6347
				// (get) Token: 0x0600715C RID: 29020 RVA: 0x0019DDE6 File Offset: 0x0019BFE6
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Spin.Down.hot == null)
						{
							VisualStyleElement.Spin.Down.hot = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.Down.part, 2);
						}
						return VisualStyleElement.Spin.Down.hot;
					}
				}

				// Token: 0x170018CC RID: 6348
				// (get) Token: 0x0600715D RID: 29021 RVA: 0x0019DE09 File Offset: 0x0019C009
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Spin.Down.pressed == null)
						{
							VisualStyleElement.Spin.Down.pressed = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.Down.part, 3);
						}
						return VisualStyleElement.Spin.Down.pressed;
					}
				}

				// Token: 0x170018CD RID: 6349
				// (get) Token: 0x0600715E RID: 29022 RVA: 0x0019DE2C File Offset: 0x0019C02C
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Spin.Down.disabled == null)
						{
							VisualStyleElement.Spin.Down.disabled = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.Down.part, 4);
						}
						return VisualStyleElement.Spin.Down.disabled;
					}
				}

				// Token: 0x0400446A RID: 17514
				private static readonly int part = 2;

				// Token: 0x0400446B RID: 17515
				private static VisualStyleElement normal;

				// Token: 0x0400446C RID: 17516
				private static VisualStyleElement hot;

				// Token: 0x0400446D RID: 17517
				private static VisualStyleElement pressed;

				// Token: 0x0400446E RID: 17518
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008B9 RID: 2233
			public static class UpHorizontal
			{
				// Token: 0x170018CE RID: 6350
				// (get) Token: 0x06007160 RID: 29024 RVA: 0x0019DE57 File Offset: 0x0019C057
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Spin.UpHorizontal.normal == null)
						{
							VisualStyleElement.Spin.UpHorizontal.normal = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.UpHorizontal.part, 1);
						}
						return VisualStyleElement.Spin.UpHorizontal.normal;
					}
				}

				// Token: 0x170018CF RID: 6351
				// (get) Token: 0x06007161 RID: 29025 RVA: 0x0019DE7A File Offset: 0x0019C07A
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Spin.UpHorizontal.hot == null)
						{
							VisualStyleElement.Spin.UpHorizontal.hot = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.UpHorizontal.part, 2);
						}
						return VisualStyleElement.Spin.UpHorizontal.hot;
					}
				}

				// Token: 0x170018D0 RID: 6352
				// (get) Token: 0x06007162 RID: 29026 RVA: 0x0019DE9D File Offset: 0x0019C09D
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Spin.UpHorizontal.pressed == null)
						{
							VisualStyleElement.Spin.UpHorizontal.pressed = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.UpHorizontal.part, 3);
						}
						return VisualStyleElement.Spin.UpHorizontal.pressed;
					}
				}

				// Token: 0x170018D1 RID: 6353
				// (get) Token: 0x06007163 RID: 29027 RVA: 0x0019DEC0 File Offset: 0x0019C0C0
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Spin.UpHorizontal.disabled == null)
						{
							VisualStyleElement.Spin.UpHorizontal.disabled = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.UpHorizontal.part, 4);
						}
						return VisualStyleElement.Spin.UpHorizontal.disabled;
					}
				}

				// Token: 0x0400446F RID: 17519
				private static readonly int part = 3;

				// Token: 0x04004470 RID: 17520
				private static VisualStyleElement normal;

				// Token: 0x04004471 RID: 17521
				private static VisualStyleElement hot;

				// Token: 0x04004472 RID: 17522
				private static VisualStyleElement pressed;

				// Token: 0x04004473 RID: 17523
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008BA RID: 2234
			public static class DownHorizontal
			{
				// Token: 0x170018D2 RID: 6354
				// (get) Token: 0x06007165 RID: 29029 RVA: 0x0019DEEB File Offset: 0x0019C0EB
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Spin.DownHorizontal.normal == null)
						{
							VisualStyleElement.Spin.DownHorizontal.normal = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.DownHorizontal.part, 1);
						}
						return VisualStyleElement.Spin.DownHorizontal.normal;
					}
				}

				// Token: 0x170018D3 RID: 6355
				// (get) Token: 0x06007166 RID: 29030 RVA: 0x0019DF0E File Offset: 0x0019C10E
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Spin.DownHorizontal.hot == null)
						{
							VisualStyleElement.Spin.DownHorizontal.hot = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.DownHorizontal.part, 2);
						}
						return VisualStyleElement.Spin.DownHorizontal.hot;
					}
				}

				// Token: 0x170018D4 RID: 6356
				// (get) Token: 0x06007167 RID: 29031 RVA: 0x0019DF31 File Offset: 0x0019C131
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Spin.DownHorizontal.pressed == null)
						{
							VisualStyleElement.Spin.DownHorizontal.pressed = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.DownHorizontal.part, 3);
						}
						return VisualStyleElement.Spin.DownHorizontal.pressed;
					}
				}

				// Token: 0x170018D5 RID: 6357
				// (get) Token: 0x06007168 RID: 29032 RVA: 0x0019DF54 File Offset: 0x0019C154
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Spin.DownHorizontal.disabled == null)
						{
							VisualStyleElement.Spin.DownHorizontal.disabled = new VisualStyleElement(VisualStyleElement.Spin.className, VisualStyleElement.Spin.DownHorizontal.part, 4);
						}
						return VisualStyleElement.Spin.DownHorizontal.disabled;
					}
				}

				// Token: 0x04004474 RID: 17524
				private static readonly int part = 4;

				// Token: 0x04004475 RID: 17525
				private static VisualStyleElement normal;

				// Token: 0x04004476 RID: 17526
				private static VisualStyleElement hot;

				// Token: 0x04004477 RID: 17527
				private static VisualStyleElement pressed;

				// Token: 0x04004478 RID: 17528
				private static VisualStyleElement disabled;
			}
		}

		// Token: 0x0200080D RID: 2061
		public static class ScrollBar
		{
			// Token: 0x04004251 RID: 16977
			private static readonly string className = "SCROLLBAR";

			// Token: 0x020008BB RID: 2235
			public static class ArrowButton
			{
				// Token: 0x170018D6 RID: 6358
				// (get) Token: 0x0600716A RID: 29034 RVA: 0x0019DF7F File Offset: 0x0019C17F
				public static VisualStyleElement UpNormal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.upnormal == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.upnormal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 1);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.upnormal;
					}
				}

				// Token: 0x170018D7 RID: 6359
				// (get) Token: 0x0600716B RID: 29035 RVA: 0x0019DFA2 File Offset: 0x0019C1A2
				public static VisualStyleElement UpHot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.uphot == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.uphot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 2);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.uphot;
					}
				}

				// Token: 0x170018D8 RID: 6360
				// (get) Token: 0x0600716C RID: 29036 RVA: 0x0019DFC5 File Offset: 0x0019C1C5
				public static VisualStyleElement UpPressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.uppressed == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.uppressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 3);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.uppressed;
					}
				}

				// Token: 0x170018D9 RID: 6361
				// (get) Token: 0x0600716D RID: 29037 RVA: 0x0019DFE8 File Offset: 0x0019C1E8
				public static VisualStyleElement UpDisabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.updisabled == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.updisabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 4);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.updisabled;
					}
				}

				// Token: 0x170018DA RID: 6362
				// (get) Token: 0x0600716E RID: 29038 RVA: 0x0019E00B File Offset: 0x0019C20B
				public static VisualStyleElement DownNormal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.downnormal == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.downnormal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 5);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.downnormal;
					}
				}

				// Token: 0x170018DB RID: 6363
				// (get) Token: 0x0600716F RID: 29039 RVA: 0x0019E02E File Offset: 0x0019C22E
				public static VisualStyleElement DownHot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.downhot == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.downhot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 6);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.downhot;
					}
				}

				// Token: 0x170018DC RID: 6364
				// (get) Token: 0x06007170 RID: 29040 RVA: 0x0019E051 File Offset: 0x0019C251
				public static VisualStyleElement DownPressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.downpressed == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.downpressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 7);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.downpressed;
					}
				}

				// Token: 0x170018DD RID: 6365
				// (get) Token: 0x06007171 RID: 29041 RVA: 0x0019E074 File Offset: 0x0019C274
				public static VisualStyleElement DownDisabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.downdisabled == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.downdisabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 8);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.downdisabled;
					}
				}

				// Token: 0x170018DE RID: 6366
				// (get) Token: 0x06007172 RID: 29042 RVA: 0x0019E097 File Offset: 0x0019C297
				public static VisualStyleElement LeftNormal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.leftnormal == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.leftnormal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 9);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.leftnormal;
					}
				}

				// Token: 0x170018DF RID: 6367
				// (get) Token: 0x06007173 RID: 29043 RVA: 0x0019E0BB File Offset: 0x0019C2BB
				public static VisualStyleElement LeftHot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.lefthot == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.lefthot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 10);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.lefthot;
					}
				}

				// Token: 0x170018E0 RID: 6368
				// (get) Token: 0x06007174 RID: 29044 RVA: 0x0019E0DF File Offset: 0x0019C2DF
				public static VisualStyleElement LeftPressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.leftpressed == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.leftpressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 11);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.leftpressed;
					}
				}

				// Token: 0x170018E1 RID: 6369
				// (get) Token: 0x06007175 RID: 29045 RVA: 0x0019E103 File Offset: 0x0019C303
				public static VisualStyleElement LeftDisabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.leftdisabled == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.leftdisabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 12);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.leftdisabled;
					}
				}

				// Token: 0x170018E2 RID: 6370
				// (get) Token: 0x06007176 RID: 29046 RVA: 0x0019E127 File Offset: 0x0019C327
				public static VisualStyleElement RightNormal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.rightnormal == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.rightnormal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 13);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.rightnormal;
					}
				}

				// Token: 0x170018E3 RID: 6371
				// (get) Token: 0x06007177 RID: 29047 RVA: 0x0019E14B File Offset: 0x0019C34B
				public static VisualStyleElement RightHot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.righthot == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.righthot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 14);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.righthot;
					}
				}

				// Token: 0x170018E4 RID: 6372
				// (get) Token: 0x06007178 RID: 29048 RVA: 0x0019E16F File Offset: 0x0019C36F
				public static VisualStyleElement RightPressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.rightpressed == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.rightpressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 15);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.rightpressed;
					}
				}

				// Token: 0x170018E5 RID: 6373
				// (get) Token: 0x06007179 RID: 29049 RVA: 0x0019E193 File Offset: 0x0019C393
				public static VisualStyleElement RightDisabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ArrowButton.rightdisabled == null)
						{
							VisualStyleElement.ScrollBar.ArrowButton.rightdisabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ArrowButton.part, 16);
						}
						return VisualStyleElement.ScrollBar.ArrowButton.rightdisabled;
					}
				}

				// Token: 0x04004479 RID: 17529
				private static readonly int part = 1;

				// Token: 0x0400447A RID: 17530
				private static VisualStyleElement upnormal;

				// Token: 0x0400447B RID: 17531
				private static VisualStyleElement uphot;

				// Token: 0x0400447C RID: 17532
				private static VisualStyleElement uppressed;

				// Token: 0x0400447D RID: 17533
				private static VisualStyleElement updisabled;

				// Token: 0x0400447E RID: 17534
				private static VisualStyleElement downnormal;

				// Token: 0x0400447F RID: 17535
				private static VisualStyleElement downhot;

				// Token: 0x04004480 RID: 17536
				private static VisualStyleElement downpressed;

				// Token: 0x04004481 RID: 17537
				private static VisualStyleElement downdisabled;

				// Token: 0x04004482 RID: 17538
				private static VisualStyleElement leftnormal;

				// Token: 0x04004483 RID: 17539
				private static VisualStyleElement lefthot;

				// Token: 0x04004484 RID: 17540
				private static VisualStyleElement leftpressed;

				// Token: 0x04004485 RID: 17541
				private static VisualStyleElement leftdisabled;

				// Token: 0x04004486 RID: 17542
				private static VisualStyleElement rightnormal;

				// Token: 0x04004487 RID: 17543
				private static VisualStyleElement righthot;

				// Token: 0x04004488 RID: 17544
				private static VisualStyleElement rightpressed;

				// Token: 0x04004489 RID: 17545
				private static VisualStyleElement rightdisabled;
			}

			// Token: 0x020008BC RID: 2236
			public static class ThumbButtonHorizontal
			{
				// Token: 0x170018E6 RID: 6374
				// (get) Token: 0x0600717B RID: 29051 RVA: 0x0019E1BF File Offset: 0x0019C3BF
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ThumbButtonHorizontal.normal == null)
						{
							VisualStyleElement.ScrollBar.ThumbButtonHorizontal.normal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ThumbButtonHorizontal.part, 1);
						}
						return VisualStyleElement.ScrollBar.ThumbButtonHorizontal.normal;
					}
				}

				// Token: 0x170018E7 RID: 6375
				// (get) Token: 0x0600717C RID: 29052 RVA: 0x0019E1E2 File Offset: 0x0019C3E2
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ThumbButtonHorizontal.hot == null)
						{
							VisualStyleElement.ScrollBar.ThumbButtonHorizontal.hot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ThumbButtonHorizontal.part, 2);
						}
						return VisualStyleElement.ScrollBar.ThumbButtonHorizontal.hot;
					}
				}

				// Token: 0x170018E8 RID: 6376
				// (get) Token: 0x0600717D RID: 29053 RVA: 0x0019E205 File Offset: 0x0019C405
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ThumbButtonHorizontal.pressed == null)
						{
							VisualStyleElement.ScrollBar.ThumbButtonHorizontal.pressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ThumbButtonHorizontal.part, 3);
						}
						return VisualStyleElement.ScrollBar.ThumbButtonHorizontal.pressed;
					}
				}

				// Token: 0x170018E9 RID: 6377
				// (get) Token: 0x0600717E RID: 29054 RVA: 0x0019E228 File Offset: 0x0019C428
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ThumbButtonHorizontal.disabled == null)
						{
							VisualStyleElement.ScrollBar.ThumbButtonHorizontal.disabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ThumbButtonHorizontal.part, 4);
						}
						return VisualStyleElement.ScrollBar.ThumbButtonHorizontal.disabled;
					}
				}

				// Token: 0x0400448A RID: 17546
				private static readonly int part = 2;

				// Token: 0x0400448B RID: 17547
				private static VisualStyleElement normal;

				// Token: 0x0400448C RID: 17548
				private static VisualStyleElement hot;

				// Token: 0x0400448D RID: 17549
				private static VisualStyleElement pressed;

				// Token: 0x0400448E RID: 17550
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008BD RID: 2237
			public static class ThumbButtonVertical
			{
				// Token: 0x170018EA RID: 6378
				// (get) Token: 0x06007180 RID: 29056 RVA: 0x0019E253 File Offset: 0x0019C453
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ThumbButtonVertical.normal == null)
						{
							VisualStyleElement.ScrollBar.ThumbButtonVertical.normal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ThumbButtonVertical.part, 1);
						}
						return VisualStyleElement.ScrollBar.ThumbButtonVertical.normal;
					}
				}

				// Token: 0x170018EB RID: 6379
				// (get) Token: 0x06007181 RID: 29057 RVA: 0x0019E276 File Offset: 0x0019C476
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ThumbButtonVertical.hot == null)
						{
							VisualStyleElement.ScrollBar.ThumbButtonVertical.hot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ThumbButtonVertical.part, 2);
						}
						return VisualStyleElement.ScrollBar.ThumbButtonVertical.hot;
					}
				}

				// Token: 0x170018EC RID: 6380
				// (get) Token: 0x06007182 RID: 29058 RVA: 0x0019E299 File Offset: 0x0019C499
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ThumbButtonVertical.pressed == null)
						{
							VisualStyleElement.ScrollBar.ThumbButtonVertical.pressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ThumbButtonVertical.part, 3);
						}
						return VisualStyleElement.ScrollBar.ThumbButtonVertical.pressed;
					}
				}

				// Token: 0x170018ED RID: 6381
				// (get) Token: 0x06007183 RID: 29059 RVA: 0x0019E2BC File Offset: 0x0019C4BC
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.ThumbButtonVertical.disabled == null)
						{
							VisualStyleElement.ScrollBar.ThumbButtonVertical.disabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.ThumbButtonVertical.part, 4);
						}
						return VisualStyleElement.ScrollBar.ThumbButtonVertical.disabled;
					}
				}

				// Token: 0x0400448F RID: 17551
				private static readonly int part = 3;

				// Token: 0x04004490 RID: 17552
				private static VisualStyleElement normal;

				// Token: 0x04004491 RID: 17553
				private static VisualStyleElement hot;

				// Token: 0x04004492 RID: 17554
				private static VisualStyleElement pressed;

				// Token: 0x04004493 RID: 17555
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008BE RID: 2238
			public static class RightTrackHorizontal
			{
				// Token: 0x170018EE RID: 6382
				// (get) Token: 0x06007185 RID: 29061 RVA: 0x0019E2E7 File Offset: 0x0019C4E7
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.RightTrackHorizontal.normal == null)
						{
							VisualStyleElement.ScrollBar.RightTrackHorizontal.normal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.RightTrackHorizontal.part, 1);
						}
						return VisualStyleElement.ScrollBar.RightTrackHorizontal.normal;
					}
				}

				// Token: 0x170018EF RID: 6383
				// (get) Token: 0x06007186 RID: 29062 RVA: 0x0019E30A File Offset: 0x0019C50A
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.RightTrackHorizontal.hot == null)
						{
							VisualStyleElement.ScrollBar.RightTrackHorizontal.hot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.RightTrackHorizontal.part, 2);
						}
						return VisualStyleElement.ScrollBar.RightTrackHorizontal.hot;
					}
				}

				// Token: 0x170018F0 RID: 6384
				// (get) Token: 0x06007187 RID: 29063 RVA: 0x0019E32D File Offset: 0x0019C52D
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.RightTrackHorizontal.pressed == null)
						{
							VisualStyleElement.ScrollBar.RightTrackHorizontal.pressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.RightTrackHorizontal.part, 3);
						}
						return VisualStyleElement.ScrollBar.RightTrackHorizontal.pressed;
					}
				}

				// Token: 0x170018F1 RID: 6385
				// (get) Token: 0x06007188 RID: 29064 RVA: 0x0019E350 File Offset: 0x0019C550
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.RightTrackHorizontal.disabled == null)
						{
							VisualStyleElement.ScrollBar.RightTrackHorizontal.disabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.RightTrackHorizontal.part, 4);
						}
						return VisualStyleElement.ScrollBar.RightTrackHorizontal.disabled;
					}
				}

				// Token: 0x04004494 RID: 17556
				private static readonly int part = 4;

				// Token: 0x04004495 RID: 17557
				private static VisualStyleElement normal;

				// Token: 0x04004496 RID: 17558
				private static VisualStyleElement hot;

				// Token: 0x04004497 RID: 17559
				private static VisualStyleElement pressed;

				// Token: 0x04004498 RID: 17560
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008BF RID: 2239
			public static class LeftTrackHorizontal
			{
				// Token: 0x170018F2 RID: 6386
				// (get) Token: 0x0600718A RID: 29066 RVA: 0x0019E37B File Offset: 0x0019C57B
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.LeftTrackHorizontal.normal == null)
						{
							VisualStyleElement.ScrollBar.LeftTrackHorizontal.normal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.LeftTrackHorizontal.part, 1);
						}
						return VisualStyleElement.ScrollBar.LeftTrackHorizontal.normal;
					}
				}

				// Token: 0x170018F3 RID: 6387
				// (get) Token: 0x0600718B RID: 29067 RVA: 0x0019E39E File Offset: 0x0019C59E
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.LeftTrackHorizontal.hot == null)
						{
							VisualStyleElement.ScrollBar.LeftTrackHorizontal.hot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.LeftTrackHorizontal.part, 2);
						}
						return VisualStyleElement.ScrollBar.LeftTrackHorizontal.hot;
					}
				}

				// Token: 0x170018F4 RID: 6388
				// (get) Token: 0x0600718C RID: 29068 RVA: 0x0019E3C1 File Offset: 0x0019C5C1
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.LeftTrackHorizontal.pressed == null)
						{
							VisualStyleElement.ScrollBar.LeftTrackHorizontal.pressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.LeftTrackHorizontal.part, 3);
						}
						return VisualStyleElement.ScrollBar.LeftTrackHorizontal.pressed;
					}
				}

				// Token: 0x170018F5 RID: 6389
				// (get) Token: 0x0600718D RID: 29069 RVA: 0x0019E3E4 File Offset: 0x0019C5E4
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.LeftTrackHorizontal.disabled == null)
						{
							VisualStyleElement.ScrollBar.LeftTrackHorizontal.disabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.LeftTrackHorizontal.part, 4);
						}
						return VisualStyleElement.ScrollBar.LeftTrackHorizontal.disabled;
					}
				}

				// Token: 0x04004499 RID: 17561
				private static readonly int part = 5;

				// Token: 0x0400449A RID: 17562
				private static VisualStyleElement normal;

				// Token: 0x0400449B RID: 17563
				private static VisualStyleElement hot;

				// Token: 0x0400449C RID: 17564
				private static VisualStyleElement pressed;

				// Token: 0x0400449D RID: 17565
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008C0 RID: 2240
			public static class LowerTrackVertical
			{
				// Token: 0x170018F6 RID: 6390
				// (get) Token: 0x0600718F RID: 29071 RVA: 0x0019E40F File Offset: 0x0019C60F
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.LowerTrackVertical.normal == null)
						{
							VisualStyleElement.ScrollBar.LowerTrackVertical.normal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.LowerTrackVertical.part, 1);
						}
						return VisualStyleElement.ScrollBar.LowerTrackVertical.normal;
					}
				}

				// Token: 0x170018F7 RID: 6391
				// (get) Token: 0x06007190 RID: 29072 RVA: 0x0019E432 File Offset: 0x0019C632
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.LowerTrackVertical.hot == null)
						{
							VisualStyleElement.ScrollBar.LowerTrackVertical.hot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.LowerTrackVertical.part, 2);
						}
						return VisualStyleElement.ScrollBar.LowerTrackVertical.hot;
					}
				}

				// Token: 0x170018F8 RID: 6392
				// (get) Token: 0x06007191 RID: 29073 RVA: 0x0019E455 File Offset: 0x0019C655
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.LowerTrackVertical.pressed == null)
						{
							VisualStyleElement.ScrollBar.LowerTrackVertical.pressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.LowerTrackVertical.part, 3);
						}
						return VisualStyleElement.ScrollBar.LowerTrackVertical.pressed;
					}
				}

				// Token: 0x170018F9 RID: 6393
				// (get) Token: 0x06007192 RID: 29074 RVA: 0x0019E478 File Offset: 0x0019C678
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.LowerTrackVertical.disabled == null)
						{
							VisualStyleElement.ScrollBar.LowerTrackVertical.disabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.LowerTrackVertical.part, 4);
						}
						return VisualStyleElement.ScrollBar.LowerTrackVertical.disabled;
					}
				}

				// Token: 0x0400449E RID: 17566
				private static readonly int part = 6;

				// Token: 0x0400449F RID: 17567
				private static VisualStyleElement normal;

				// Token: 0x040044A0 RID: 17568
				private static VisualStyleElement hot;

				// Token: 0x040044A1 RID: 17569
				private static VisualStyleElement pressed;

				// Token: 0x040044A2 RID: 17570
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008C1 RID: 2241
			public static class UpperTrackVertical
			{
				// Token: 0x170018FA RID: 6394
				// (get) Token: 0x06007194 RID: 29076 RVA: 0x0019E4A3 File Offset: 0x0019C6A3
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.UpperTrackVertical.normal == null)
						{
							VisualStyleElement.ScrollBar.UpperTrackVertical.normal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.UpperTrackVertical.part, 1);
						}
						return VisualStyleElement.ScrollBar.UpperTrackVertical.normal;
					}
				}

				// Token: 0x170018FB RID: 6395
				// (get) Token: 0x06007195 RID: 29077 RVA: 0x0019E4C6 File Offset: 0x0019C6C6
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ScrollBar.UpperTrackVertical.hot == null)
						{
							VisualStyleElement.ScrollBar.UpperTrackVertical.hot = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.UpperTrackVertical.part, 2);
						}
						return VisualStyleElement.ScrollBar.UpperTrackVertical.hot;
					}
				}

				// Token: 0x170018FC RID: 6396
				// (get) Token: 0x06007196 RID: 29078 RVA: 0x0019E4E9 File Offset: 0x0019C6E9
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ScrollBar.UpperTrackVertical.pressed == null)
						{
							VisualStyleElement.ScrollBar.UpperTrackVertical.pressed = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.UpperTrackVertical.part, 3);
						}
						return VisualStyleElement.ScrollBar.UpperTrackVertical.pressed;
					}
				}

				// Token: 0x170018FD RID: 6397
				// (get) Token: 0x06007197 RID: 29079 RVA: 0x0019E50C File Offset: 0x0019C70C
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ScrollBar.UpperTrackVertical.disabled == null)
						{
							VisualStyleElement.ScrollBar.UpperTrackVertical.disabled = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.UpperTrackVertical.part, 4);
						}
						return VisualStyleElement.ScrollBar.UpperTrackVertical.disabled;
					}
				}

				// Token: 0x040044A3 RID: 17571
				private static readonly int part = 7;

				// Token: 0x040044A4 RID: 17572
				private static VisualStyleElement normal;

				// Token: 0x040044A5 RID: 17573
				private static VisualStyleElement hot;

				// Token: 0x040044A6 RID: 17574
				private static VisualStyleElement pressed;

				// Token: 0x040044A7 RID: 17575
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008C2 RID: 2242
			public static class GripperHorizontal
			{
				// Token: 0x170018FE RID: 6398
				// (get) Token: 0x06007199 RID: 29081 RVA: 0x0019E537 File Offset: 0x0019C737
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.GripperHorizontal.normal == null)
						{
							VisualStyleElement.ScrollBar.GripperHorizontal.normal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.GripperHorizontal.part, 0);
						}
						return VisualStyleElement.ScrollBar.GripperHorizontal.normal;
					}
				}

				// Token: 0x040044A8 RID: 17576
				private static readonly int part = 8;

				// Token: 0x040044A9 RID: 17577
				private static VisualStyleElement normal;
			}

			// Token: 0x020008C3 RID: 2243
			public static class GripperVertical
			{
				// Token: 0x170018FF RID: 6399
				// (get) Token: 0x0600719B RID: 29083 RVA: 0x0019E562 File Offset: 0x0019C762
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ScrollBar.GripperVertical.normal == null)
						{
							VisualStyleElement.ScrollBar.GripperVertical.normal = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.GripperVertical.part, 0);
						}
						return VisualStyleElement.ScrollBar.GripperVertical.normal;
					}
				}

				// Token: 0x040044AA RID: 17578
				private static readonly int part = 9;

				// Token: 0x040044AB RID: 17579
				private static VisualStyleElement normal;
			}

			// Token: 0x020008C4 RID: 2244
			public static class SizeBox
			{
				// Token: 0x17001900 RID: 6400
				// (get) Token: 0x0600719D RID: 29085 RVA: 0x0019E58E File Offset: 0x0019C78E
				public static VisualStyleElement RightAlign
				{
					get
					{
						if (VisualStyleElement.ScrollBar.SizeBox.rightalign == null)
						{
							VisualStyleElement.ScrollBar.SizeBox.rightalign = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.SizeBox.part, 1);
						}
						return VisualStyleElement.ScrollBar.SizeBox.rightalign;
					}
				}

				// Token: 0x17001901 RID: 6401
				// (get) Token: 0x0600719E RID: 29086 RVA: 0x0019E5B1 File Offset: 0x0019C7B1
				public static VisualStyleElement LeftAlign
				{
					get
					{
						if (VisualStyleElement.ScrollBar.SizeBox.leftalign == null)
						{
							VisualStyleElement.ScrollBar.SizeBox.leftalign = new VisualStyleElement(VisualStyleElement.ScrollBar.className, VisualStyleElement.ScrollBar.SizeBox.part, 2);
						}
						return VisualStyleElement.ScrollBar.SizeBox.leftalign;
					}
				}

				// Token: 0x040044AC RID: 17580
				private static readonly int part = 10;

				// Token: 0x040044AD RID: 17581
				private static VisualStyleElement rightalign;

				// Token: 0x040044AE RID: 17582
				private static VisualStyleElement leftalign;
			}
		}

		// Token: 0x0200080E RID: 2062
		public static class Tab
		{
			// Token: 0x04004252 RID: 16978
			private static readonly string className = "TAB";

			// Token: 0x020008C5 RID: 2245
			public static class TabItem
			{
				// Token: 0x17001902 RID: 6402
				// (get) Token: 0x060071A0 RID: 29088 RVA: 0x0019E5DD File Offset: 0x0019C7DD
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.TabItem.normal == null)
						{
							VisualStyleElement.Tab.TabItem.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItem.part, 1);
						}
						return VisualStyleElement.Tab.TabItem.normal;
					}
				}

				// Token: 0x17001903 RID: 6403
				// (get) Token: 0x060071A1 RID: 29089 RVA: 0x0019E600 File Offset: 0x0019C800
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Tab.TabItem.hot == null)
						{
							VisualStyleElement.Tab.TabItem.hot = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItem.part, 2);
						}
						return VisualStyleElement.Tab.TabItem.hot;
					}
				}

				// Token: 0x17001904 RID: 6404
				// (get) Token: 0x060071A2 RID: 29090 RVA: 0x0019E623 File Offset: 0x0019C823
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Tab.TabItem.pressed == null)
						{
							VisualStyleElement.Tab.TabItem.pressed = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItem.part, 3);
						}
						return VisualStyleElement.Tab.TabItem.pressed;
					}
				}

				// Token: 0x17001905 RID: 6405
				// (get) Token: 0x060071A3 RID: 29091 RVA: 0x0019E646 File Offset: 0x0019C846
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Tab.TabItem.disabled == null)
						{
							VisualStyleElement.Tab.TabItem.disabled = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItem.part, 4);
						}
						return VisualStyleElement.Tab.TabItem.disabled;
					}
				}

				// Token: 0x040044AF RID: 17583
				private static readonly int part = 1;

				// Token: 0x040044B0 RID: 17584
				private static VisualStyleElement normal;

				// Token: 0x040044B1 RID: 17585
				private static VisualStyleElement hot;

				// Token: 0x040044B2 RID: 17586
				private static VisualStyleElement pressed;

				// Token: 0x040044B3 RID: 17587
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008C6 RID: 2246
			public static class TabItemLeftEdge
			{
				// Token: 0x17001906 RID: 6406
				// (get) Token: 0x060071A5 RID: 29093 RVA: 0x0019E671 File Offset: 0x0019C871
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.TabItemLeftEdge.normal == null)
						{
							VisualStyleElement.Tab.TabItemLeftEdge.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItemLeftEdge.part, 1);
						}
						return VisualStyleElement.Tab.TabItemLeftEdge.normal;
					}
				}

				// Token: 0x17001907 RID: 6407
				// (get) Token: 0x060071A6 RID: 29094 RVA: 0x0019E694 File Offset: 0x0019C894
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Tab.TabItemLeftEdge.hot == null)
						{
							VisualStyleElement.Tab.TabItemLeftEdge.hot = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItemLeftEdge.part, 2);
						}
						return VisualStyleElement.Tab.TabItemLeftEdge.hot;
					}
				}

				// Token: 0x17001908 RID: 6408
				// (get) Token: 0x060071A7 RID: 29095 RVA: 0x0019E6B7 File Offset: 0x0019C8B7
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Tab.TabItemLeftEdge.pressed == null)
						{
							VisualStyleElement.Tab.TabItemLeftEdge.pressed = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItemLeftEdge.part, 3);
						}
						return VisualStyleElement.Tab.TabItemLeftEdge.pressed;
					}
				}

				// Token: 0x17001909 RID: 6409
				// (get) Token: 0x060071A8 RID: 29096 RVA: 0x0019E6DA File Offset: 0x0019C8DA
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Tab.TabItemLeftEdge.disabled == null)
						{
							VisualStyleElement.Tab.TabItemLeftEdge.disabled = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItemLeftEdge.part, 4);
						}
						return VisualStyleElement.Tab.TabItemLeftEdge.disabled;
					}
				}

				// Token: 0x040044B4 RID: 17588
				private static readonly int part = 2;

				// Token: 0x040044B5 RID: 17589
				private static VisualStyleElement normal;

				// Token: 0x040044B6 RID: 17590
				private static VisualStyleElement hot;

				// Token: 0x040044B7 RID: 17591
				private static VisualStyleElement pressed;

				// Token: 0x040044B8 RID: 17592
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008C7 RID: 2247
			public static class TabItemRightEdge
			{
				// Token: 0x1700190A RID: 6410
				// (get) Token: 0x060071AA RID: 29098 RVA: 0x0019E705 File Offset: 0x0019C905
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.TabItemRightEdge.normal == null)
						{
							VisualStyleElement.Tab.TabItemRightEdge.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItemRightEdge.part, 1);
						}
						return VisualStyleElement.Tab.TabItemRightEdge.normal;
					}
				}

				// Token: 0x1700190B RID: 6411
				// (get) Token: 0x060071AB RID: 29099 RVA: 0x0019E728 File Offset: 0x0019C928
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Tab.TabItemRightEdge.hot == null)
						{
							VisualStyleElement.Tab.TabItemRightEdge.hot = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItemRightEdge.part, 2);
						}
						return VisualStyleElement.Tab.TabItemRightEdge.hot;
					}
				}

				// Token: 0x1700190C RID: 6412
				// (get) Token: 0x060071AC RID: 29100 RVA: 0x0019E74B File Offset: 0x0019C94B
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Tab.TabItemRightEdge.pressed == null)
						{
							VisualStyleElement.Tab.TabItemRightEdge.pressed = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItemRightEdge.part, 3);
						}
						return VisualStyleElement.Tab.TabItemRightEdge.pressed;
					}
				}

				// Token: 0x1700190D RID: 6413
				// (get) Token: 0x060071AD RID: 29101 RVA: 0x0019E76E File Offset: 0x0019C96E
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Tab.TabItemRightEdge.disabled == null)
						{
							VisualStyleElement.Tab.TabItemRightEdge.disabled = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItemRightEdge.part, 4);
						}
						return VisualStyleElement.Tab.TabItemRightEdge.disabled;
					}
				}

				// Token: 0x040044B9 RID: 17593
				private static readonly int part = 3;

				// Token: 0x040044BA RID: 17594
				private static VisualStyleElement normal;

				// Token: 0x040044BB RID: 17595
				private static VisualStyleElement hot;

				// Token: 0x040044BC RID: 17596
				private static VisualStyleElement pressed;

				// Token: 0x040044BD RID: 17597
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008C8 RID: 2248
			public static class TabItemBothEdges
			{
				// Token: 0x1700190E RID: 6414
				// (get) Token: 0x060071AF RID: 29103 RVA: 0x0019E799 File Offset: 0x0019C999
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.TabItemBothEdges.normal == null)
						{
							VisualStyleElement.Tab.TabItemBothEdges.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TabItemBothEdges.part, 0);
						}
						return VisualStyleElement.Tab.TabItemBothEdges.normal;
					}
				}

				// Token: 0x040044BE RID: 17598
				private static readonly int part = 4;

				// Token: 0x040044BF RID: 17599
				private static VisualStyleElement normal;
			}

			// Token: 0x020008C9 RID: 2249
			public static class TopTabItem
			{
				// Token: 0x1700190F RID: 6415
				// (get) Token: 0x060071B1 RID: 29105 RVA: 0x0019E7C4 File Offset: 0x0019C9C4
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItem.normal == null)
						{
							VisualStyleElement.Tab.TopTabItem.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItem.part, 1);
						}
						return VisualStyleElement.Tab.TopTabItem.normal;
					}
				}

				// Token: 0x17001910 RID: 6416
				// (get) Token: 0x060071B2 RID: 29106 RVA: 0x0019E7E7 File Offset: 0x0019C9E7
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItem.hot == null)
						{
							VisualStyleElement.Tab.TopTabItem.hot = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItem.part, 2);
						}
						return VisualStyleElement.Tab.TopTabItem.hot;
					}
				}

				// Token: 0x17001911 RID: 6417
				// (get) Token: 0x060071B3 RID: 29107 RVA: 0x0019E80A File Offset: 0x0019CA0A
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItem.pressed == null)
						{
							VisualStyleElement.Tab.TopTabItem.pressed = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItem.part, 3);
						}
						return VisualStyleElement.Tab.TopTabItem.pressed;
					}
				}

				// Token: 0x17001912 RID: 6418
				// (get) Token: 0x060071B4 RID: 29108 RVA: 0x0019E82D File Offset: 0x0019CA2D
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItem.disabled == null)
						{
							VisualStyleElement.Tab.TopTabItem.disabled = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItem.part, 4);
						}
						return VisualStyleElement.Tab.TopTabItem.disabled;
					}
				}

				// Token: 0x040044C0 RID: 17600
				private static readonly int part = 5;

				// Token: 0x040044C1 RID: 17601
				private static VisualStyleElement normal;

				// Token: 0x040044C2 RID: 17602
				private static VisualStyleElement hot;

				// Token: 0x040044C3 RID: 17603
				private static VisualStyleElement pressed;

				// Token: 0x040044C4 RID: 17604
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008CA RID: 2250
			public static class TopTabItemLeftEdge
			{
				// Token: 0x17001913 RID: 6419
				// (get) Token: 0x060071B6 RID: 29110 RVA: 0x0019E858 File Offset: 0x0019CA58
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItemLeftEdge.normal == null)
						{
							VisualStyleElement.Tab.TopTabItemLeftEdge.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItemLeftEdge.part, 1);
						}
						return VisualStyleElement.Tab.TopTabItemLeftEdge.normal;
					}
				}

				// Token: 0x17001914 RID: 6420
				// (get) Token: 0x060071B7 RID: 29111 RVA: 0x0019E87B File Offset: 0x0019CA7B
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItemLeftEdge.hot == null)
						{
							VisualStyleElement.Tab.TopTabItemLeftEdge.hot = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItemLeftEdge.part, 2);
						}
						return VisualStyleElement.Tab.TopTabItemLeftEdge.hot;
					}
				}

				// Token: 0x17001915 RID: 6421
				// (get) Token: 0x060071B8 RID: 29112 RVA: 0x0019E89E File Offset: 0x0019CA9E
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItemLeftEdge.pressed == null)
						{
							VisualStyleElement.Tab.TopTabItemLeftEdge.pressed = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItemLeftEdge.part, 3);
						}
						return VisualStyleElement.Tab.TopTabItemLeftEdge.pressed;
					}
				}

				// Token: 0x17001916 RID: 6422
				// (get) Token: 0x060071B9 RID: 29113 RVA: 0x0019E8C1 File Offset: 0x0019CAC1
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItemLeftEdge.disabled == null)
						{
							VisualStyleElement.Tab.TopTabItemLeftEdge.disabled = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItemLeftEdge.part, 4);
						}
						return VisualStyleElement.Tab.TopTabItemLeftEdge.disabled;
					}
				}

				// Token: 0x040044C5 RID: 17605
				private static readonly int part = 6;

				// Token: 0x040044C6 RID: 17606
				private static VisualStyleElement normal;

				// Token: 0x040044C7 RID: 17607
				private static VisualStyleElement hot;

				// Token: 0x040044C8 RID: 17608
				private static VisualStyleElement pressed;

				// Token: 0x040044C9 RID: 17609
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008CB RID: 2251
			public static class TopTabItemRightEdge
			{
				// Token: 0x17001917 RID: 6423
				// (get) Token: 0x060071BB RID: 29115 RVA: 0x0019E8EC File Offset: 0x0019CAEC
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItemRightEdge.normal == null)
						{
							VisualStyleElement.Tab.TopTabItemRightEdge.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItemRightEdge.part, 1);
						}
						return VisualStyleElement.Tab.TopTabItemRightEdge.normal;
					}
				}

				// Token: 0x17001918 RID: 6424
				// (get) Token: 0x060071BC RID: 29116 RVA: 0x0019E90F File Offset: 0x0019CB0F
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItemRightEdge.hot == null)
						{
							VisualStyleElement.Tab.TopTabItemRightEdge.hot = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItemRightEdge.part, 2);
						}
						return VisualStyleElement.Tab.TopTabItemRightEdge.hot;
					}
				}

				// Token: 0x17001919 RID: 6425
				// (get) Token: 0x060071BD RID: 29117 RVA: 0x0019E932 File Offset: 0x0019CB32
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItemRightEdge.pressed == null)
						{
							VisualStyleElement.Tab.TopTabItemRightEdge.pressed = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItemRightEdge.part, 3);
						}
						return VisualStyleElement.Tab.TopTabItemRightEdge.pressed;
					}
				}

				// Token: 0x1700191A RID: 6426
				// (get) Token: 0x060071BE RID: 29118 RVA: 0x0019E955 File Offset: 0x0019CB55
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItemRightEdge.disabled == null)
						{
							VisualStyleElement.Tab.TopTabItemRightEdge.disabled = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItemRightEdge.part, 4);
						}
						return VisualStyleElement.Tab.TopTabItemRightEdge.disabled;
					}
				}

				// Token: 0x040044CA RID: 17610
				private static readonly int part = 7;

				// Token: 0x040044CB RID: 17611
				private static VisualStyleElement normal;

				// Token: 0x040044CC RID: 17612
				private static VisualStyleElement hot;

				// Token: 0x040044CD RID: 17613
				private static VisualStyleElement pressed;

				// Token: 0x040044CE RID: 17614
				private static VisualStyleElement disabled;
			}

			// Token: 0x020008CC RID: 2252
			public static class TopTabItemBothEdges
			{
				// Token: 0x1700191B RID: 6427
				// (get) Token: 0x060071C0 RID: 29120 RVA: 0x0019E980 File Offset: 0x0019CB80
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.TopTabItemBothEdges.normal == null)
						{
							VisualStyleElement.Tab.TopTabItemBothEdges.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.TopTabItemBothEdges.part, 0);
						}
						return VisualStyleElement.Tab.TopTabItemBothEdges.normal;
					}
				}

				// Token: 0x040044CF RID: 17615
				private static readonly int part = 8;

				// Token: 0x040044D0 RID: 17616
				private static VisualStyleElement normal;
			}

			// Token: 0x020008CD RID: 2253
			public static class Pane
			{
				// Token: 0x1700191C RID: 6428
				// (get) Token: 0x060071C2 RID: 29122 RVA: 0x0019E9AB File Offset: 0x0019CBAB
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.Pane.normal == null)
						{
							VisualStyleElement.Tab.Pane.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.Pane.part, 0);
						}
						return VisualStyleElement.Tab.Pane.normal;
					}
				}

				// Token: 0x040044D1 RID: 17617
				private static readonly int part = 9;

				// Token: 0x040044D2 RID: 17618
				private static VisualStyleElement normal;
			}

			// Token: 0x020008CE RID: 2254
			public static class Body
			{
				// Token: 0x1700191D RID: 6429
				// (get) Token: 0x060071C4 RID: 29124 RVA: 0x0019E9D7 File Offset: 0x0019CBD7
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Tab.Body.normal == null)
						{
							VisualStyleElement.Tab.Body.normal = new VisualStyleElement(VisualStyleElement.Tab.className, VisualStyleElement.Tab.Body.part, 0);
						}
						return VisualStyleElement.Tab.Body.normal;
					}
				}

				// Token: 0x040044D3 RID: 17619
				private static readonly int part = 10;

				// Token: 0x040044D4 RID: 17620
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x0200080F RID: 2063
		public static class ExplorerBar
		{
			// Token: 0x04004253 RID: 16979
			private static readonly string className = "EXPLORERBAR";

			// Token: 0x020008CF RID: 2255
			public static class HeaderBackground
			{
				// Token: 0x1700191E RID: 6430
				// (get) Token: 0x060071C6 RID: 29126 RVA: 0x0019EA03 File Offset: 0x0019CC03
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderBackground.normal == null)
						{
							VisualStyleElement.ExplorerBar.HeaderBackground.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderBackground.part, 0);
						}
						return VisualStyleElement.ExplorerBar.HeaderBackground.normal;
					}
				}

				// Token: 0x040044D5 RID: 17621
				private static readonly int part = 1;

				// Token: 0x040044D6 RID: 17622
				private static VisualStyleElement normal;
			}

			// Token: 0x020008D0 RID: 2256
			public static class HeaderClose
			{
				// Token: 0x1700191F RID: 6431
				// (get) Token: 0x060071C8 RID: 29128 RVA: 0x0019EA2E File Offset: 0x0019CC2E
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderClose.normal == null)
						{
							VisualStyleElement.ExplorerBar.HeaderClose.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderClose.part, 1);
						}
						return VisualStyleElement.ExplorerBar.HeaderClose.normal;
					}
				}

				// Token: 0x17001920 RID: 6432
				// (get) Token: 0x060071C9 RID: 29129 RVA: 0x0019EA51 File Offset: 0x0019CC51
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderClose.hot == null)
						{
							VisualStyleElement.ExplorerBar.HeaderClose.hot = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderClose.part, 2);
						}
						return VisualStyleElement.ExplorerBar.HeaderClose.hot;
					}
				}

				// Token: 0x17001921 RID: 6433
				// (get) Token: 0x060071CA RID: 29130 RVA: 0x0019EA74 File Offset: 0x0019CC74
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderClose.pressed == null)
						{
							VisualStyleElement.ExplorerBar.HeaderClose.pressed = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderClose.part, 3);
						}
						return VisualStyleElement.ExplorerBar.HeaderClose.pressed;
					}
				}

				// Token: 0x040044D7 RID: 17623
				private static readonly int part = 2;

				// Token: 0x040044D8 RID: 17624
				private static VisualStyleElement normal;

				// Token: 0x040044D9 RID: 17625
				private static VisualStyleElement hot;

				// Token: 0x040044DA RID: 17626
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008D1 RID: 2257
			public static class HeaderPin
			{
				// Token: 0x17001922 RID: 6434
				// (get) Token: 0x060071CC RID: 29132 RVA: 0x0019EA9F File Offset: 0x0019CC9F
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderPin.normal == null)
						{
							VisualStyleElement.ExplorerBar.HeaderPin.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderPin.part, 1);
						}
						return VisualStyleElement.ExplorerBar.HeaderPin.normal;
					}
				}

				// Token: 0x17001923 RID: 6435
				// (get) Token: 0x060071CD RID: 29133 RVA: 0x0019EAC2 File Offset: 0x0019CCC2
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderPin.hot == null)
						{
							VisualStyleElement.ExplorerBar.HeaderPin.hot = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderPin.part, 2);
						}
						return VisualStyleElement.ExplorerBar.HeaderPin.hot;
					}
				}

				// Token: 0x17001924 RID: 6436
				// (get) Token: 0x060071CE RID: 29134 RVA: 0x0019EAE5 File Offset: 0x0019CCE5
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderPin.pressed == null)
						{
							VisualStyleElement.ExplorerBar.HeaderPin.pressed = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderPin.part, 3);
						}
						return VisualStyleElement.ExplorerBar.HeaderPin.pressed;
					}
				}

				// Token: 0x17001925 RID: 6437
				// (get) Token: 0x060071CF RID: 29135 RVA: 0x0019EB08 File Offset: 0x0019CD08
				public static VisualStyleElement SelectedNormal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderPin.selectednormal == null)
						{
							VisualStyleElement.ExplorerBar.HeaderPin.selectednormal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderPin.part, 4);
						}
						return VisualStyleElement.ExplorerBar.HeaderPin.selectednormal;
					}
				}

				// Token: 0x17001926 RID: 6438
				// (get) Token: 0x060071D0 RID: 29136 RVA: 0x0019EB2B File Offset: 0x0019CD2B
				public static VisualStyleElement SelectedHot
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderPin.selectedhot == null)
						{
							VisualStyleElement.ExplorerBar.HeaderPin.selectedhot = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderPin.part, 5);
						}
						return VisualStyleElement.ExplorerBar.HeaderPin.selectedhot;
					}
				}

				// Token: 0x17001927 RID: 6439
				// (get) Token: 0x060071D1 RID: 29137 RVA: 0x0019EB4E File Offset: 0x0019CD4E
				public static VisualStyleElement SelectedPressed
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.HeaderPin.selectedpressed == null)
						{
							VisualStyleElement.ExplorerBar.HeaderPin.selectedpressed = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.HeaderPin.part, 6);
						}
						return VisualStyleElement.ExplorerBar.HeaderPin.selectedpressed;
					}
				}

				// Token: 0x040044DB RID: 17627
				private static readonly int part = 3;

				// Token: 0x040044DC RID: 17628
				private static VisualStyleElement normal;

				// Token: 0x040044DD RID: 17629
				private static VisualStyleElement hot;

				// Token: 0x040044DE RID: 17630
				private static VisualStyleElement pressed;

				// Token: 0x040044DF RID: 17631
				private static VisualStyleElement selectednormal;

				// Token: 0x040044E0 RID: 17632
				private static VisualStyleElement selectedhot;

				// Token: 0x040044E1 RID: 17633
				private static VisualStyleElement selectedpressed;
			}

			// Token: 0x020008D2 RID: 2258
			public static class IEBarMenu
			{
				// Token: 0x17001928 RID: 6440
				// (get) Token: 0x060071D3 RID: 29139 RVA: 0x0019EB79 File Offset: 0x0019CD79
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.IEBarMenu.normal == null)
						{
							VisualStyleElement.ExplorerBar.IEBarMenu.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.IEBarMenu.part, 1);
						}
						return VisualStyleElement.ExplorerBar.IEBarMenu.normal;
					}
				}

				// Token: 0x17001929 RID: 6441
				// (get) Token: 0x060071D4 RID: 29140 RVA: 0x0019EB9C File Offset: 0x0019CD9C
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.IEBarMenu.hot == null)
						{
							VisualStyleElement.ExplorerBar.IEBarMenu.hot = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.IEBarMenu.part, 2);
						}
						return VisualStyleElement.ExplorerBar.IEBarMenu.hot;
					}
				}

				// Token: 0x1700192A RID: 6442
				// (get) Token: 0x060071D5 RID: 29141 RVA: 0x0019EBBF File Offset: 0x0019CDBF
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.IEBarMenu.pressed == null)
						{
							VisualStyleElement.ExplorerBar.IEBarMenu.pressed = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.IEBarMenu.part, 3);
						}
						return VisualStyleElement.ExplorerBar.IEBarMenu.pressed;
					}
				}

				// Token: 0x040044E2 RID: 17634
				private static readonly int part = 4;

				// Token: 0x040044E3 RID: 17635
				private static VisualStyleElement normal;

				// Token: 0x040044E4 RID: 17636
				private static VisualStyleElement hot;

				// Token: 0x040044E5 RID: 17637
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008D3 RID: 2259
			public static class NormalGroupBackground
			{
				// Token: 0x1700192B RID: 6443
				// (get) Token: 0x060071D7 RID: 29143 RVA: 0x0019EBEA File Offset: 0x0019CDEA
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.NormalGroupBackground.normal == null)
						{
							VisualStyleElement.ExplorerBar.NormalGroupBackground.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.NormalGroupBackground.part, 0);
						}
						return VisualStyleElement.ExplorerBar.NormalGroupBackground.normal;
					}
				}

				// Token: 0x040044E6 RID: 17638
				private static readonly int part = 5;

				// Token: 0x040044E7 RID: 17639
				private static VisualStyleElement normal;
			}

			// Token: 0x020008D4 RID: 2260
			public static class NormalGroupCollapse
			{
				// Token: 0x1700192C RID: 6444
				// (get) Token: 0x060071D9 RID: 29145 RVA: 0x0019EC15 File Offset: 0x0019CE15
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.NormalGroupCollapse.normal == null)
						{
							VisualStyleElement.ExplorerBar.NormalGroupCollapse.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.NormalGroupCollapse.part, 1);
						}
						return VisualStyleElement.ExplorerBar.NormalGroupCollapse.normal;
					}
				}

				// Token: 0x1700192D RID: 6445
				// (get) Token: 0x060071DA RID: 29146 RVA: 0x0019EC38 File Offset: 0x0019CE38
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.NormalGroupCollapse.hot == null)
						{
							VisualStyleElement.ExplorerBar.NormalGroupCollapse.hot = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.NormalGroupCollapse.part, 2);
						}
						return VisualStyleElement.ExplorerBar.NormalGroupCollapse.hot;
					}
				}

				// Token: 0x1700192E RID: 6446
				// (get) Token: 0x060071DB RID: 29147 RVA: 0x0019EC5B File Offset: 0x0019CE5B
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.NormalGroupCollapse.pressed == null)
						{
							VisualStyleElement.ExplorerBar.NormalGroupCollapse.pressed = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.NormalGroupCollapse.part, 3);
						}
						return VisualStyleElement.ExplorerBar.NormalGroupCollapse.pressed;
					}
				}

				// Token: 0x040044E8 RID: 17640
				private static readonly int part = 6;

				// Token: 0x040044E9 RID: 17641
				private static VisualStyleElement normal;

				// Token: 0x040044EA RID: 17642
				private static VisualStyleElement hot;

				// Token: 0x040044EB RID: 17643
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008D5 RID: 2261
			public static class NormalGroupExpand
			{
				// Token: 0x1700192F RID: 6447
				// (get) Token: 0x060071DD RID: 29149 RVA: 0x0019EC86 File Offset: 0x0019CE86
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.NormalGroupExpand.normal == null)
						{
							VisualStyleElement.ExplorerBar.NormalGroupExpand.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.NormalGroupExpand.part, 1);
						}
						return VisualStyleElement.ExplorerBar.NormalGroupExpand.normal;
					}
				}

				// Token: 0x17001930 RID: 6448
				// (get) Token: 0x060071DE RID: 29150 RVA: 0x0019ECA9 File Offset: 0x0019CEA9
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.NormalGroupExpand.hot == null)
						{
							VisualStyleElement.ExplorerBar.NormalGroupExpand.hot = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.NormalGroupExpand.part, 2);
						}
						return VisualStyleElement.ExplorerBar.NormalGroupExpand.hot;
					}
				}

				// Token: 0x17001931 RID: 6449
				// (get) Token: 0x060071DF RID: 29151 RVA: 0x0019ECCC File Offset: 0x0019CECC
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.NormalGroupExpand.pressed == null)
						{
							VisualStyleElement.ExplorerBar.NormalGroupExpand.pressed = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.NormalGroupExpand.part, 3);
						}
						return VisualStyleElement.ExplorerBar.NormalGroupExpand.pressed;
					}
				}

				// Token: 0x040044EC RID: 17644
				private static readonly int part = 7;

				// Token: 0x040044ED RID: 17645
				private static VisualStyleElement normal;

				// Token: 0x040044EE RID: 17646
				private static VisualStyleElement hot;

				// Token: 0x040044EF RID: 17647
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008D6 RID: 2262
			public static class NormalGroupHead
			{
				// Token: 0x17001932 RID: 6450
				// (get) Token: 0x060071E1 RID: 29153 RVA: 0x0019ECF7 File Offset: 0x0019CEF7
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.NormalGroupHead.normal == null)
						{
							VisualStyleElement.ExplorerBar.NormalGroupHead.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.NormalGroupHead.part, 0);
						}
						return VisualStyleElement.ExplorerBar.NormalGroupHead.normal;
					}
				}

				// Token: 0x040044F0 RID: 17648
				private static readonly int part = 8;

				// Token: 0x040044F1 RID: 17649
				private static VisualStyleElement normal;
			}

			// Token: 0x020008D7 RID: 2263
			public static class SpecialGroupBackground
			{
				// Token: 0x17001933 RID: 6451
				// (get) Token: 0x060071E3 RID: 29155 RVA: 0x0019ED22 File Offset: 0x0019CF22
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.SpecialGroupBackground.normal == null)
						{
							VisualStyleElement.ExplorerBar.SpecialGroupBackground.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.SpecialGroupBackground.part, 0);
						}
						return VisualStyleElement.ExplorerBar.SpecialGroupBackground.normal;
					}
				}

				// Token: 0x040044F2 RID: 17650
				private static readonly int part = 9;

				// Token: 0x040044F3 RID: 17651
				private static VisualStyleElement normal;
			}

			// Token: 0x020008D8 RID: 2264
			public static class SpecialGroupCollapse
			{
				// Token: 0x17001934 RID: 6452
				// (get) Token: 0x060071E5 RID: 29157 RVA: 0x0019ED4E File Offset: 0x0019CF4E
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.SpecialGroupCollapse.normal == null)
						{
							VisualStyleElement.ExplorerBar.SpecialGroupCollapse.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.SpecialGroupCollapse.part, 1);
						}
						return VisualStyleElement.ExplorerBar.SpecialGroupCollapse.normal;
					}
				}

				// Token: 0x17001935 RID: 6453
				// (get) Token: 0x060071E6 RID: 29158 RVA: 0x0019ED71 File Offset: 0x0019CF71
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.SpecialGroupCollapse.hot == null)
						{
							VisualStyleElement.ExplorerBar.SpecialGroupCollapse.hot = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.SpecialGroupCollapse.part, 2);
						}
						return VisualStyleElement.ExplorerBar.SpecialGroupCollapse.hot;
					}
				}

				// Token: 0x17001936 RID: 6454
				// (get) Token: 0x060071E7 RID: 29159 RVA: 0x0019ED94 File Offset: 0x0019CF94
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.SpecialGroupCollapse.pressed == null)
						{
							VisualStyleElement.ExplorerBar.SpecialGroupCollapse.pressed = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.SpecialGroupCollapse.part, 3);
						}
						return VisualStyleElement.ExplorerBar.SpecialGroupCollapse.pressed;
					}
				}

				// Token: 0x040044F4 RID: 17652
				private static readonly int part = 10;

				// Token: 0x040044F5 RID: 17653
				private static VisualStyleElement normal;

				// Token: 0x040044F6 RID: 17654
				private static VisualStyleElement hot;

				// Token: 0x040044F7 RID: 17655
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008D9 RID: 2265
			public static class SpecialGroupExpand
			{
				// Token: 0x17001937 RID: 6455
				// (get) Token: 0x060071E9 RID: 29161 RVA: 0x0019EDC0 File Offset: 0x0019CFC0
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.SpecialGroupExpand.normal == null)
						{
							VisualStyleElement.ExplorerBar.SpecialGroupExpand.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.SpecialGroupExpand.part, 1);
						}
						return VisualStyleElement.ExplorerBar.SpecialGroupExpand.normal;
					}
				}

				// Token: 0x17001938 RID: 6456
				// (get) Token: 0x060071EA RID: 29162 RVA: 0x0019EDE3 File Offset: 0x0019CFE3
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.SpecialGroupExpand.hot == null)
						{
							VisualStyleElement.ExplorerBar.SpecialGroupExpand.hot = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.SpecialGroupExpand.part, 2);
						}
						return VisualStyleElement.ExplorerBar.SpecialGroupExpand.hot;
					}
				}

				// Token: 0x17001939 RID: 6457
				// (get) Token: 0x060071EB RID: 29163 RVA: 0x0019EE06 File Offset: 0x0019D006
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.SpecialGroupExpand.pressed == null)
						{
							VisualStyleElement.ExplorerBar.SpecialGroupExpand.pressed = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.SpecialGroupExpand.part, 3);
						}
						return VisualStyleElement.ExplorerBar.SpecialGroupExpand.pressed;
					}
				}

				// Token: 0x040044F8 RID: 17656
				private static readonly int part = 11;

				// Token: 0x040044F9 RID: 17657
				private static VisualStyleElement normal;

				// Token: 0x040044FA RID: 17658
				private static VisualStyleElement hot;

				// Token: 0x040044FB RID: 17659
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008DA RID: 2266
			public static class SpecialGroupHead
			{
				// Token: 0x1700193A RID: 6458
				// (get) Token: 0x060071ED RID: 29165 RVA: 0x0019EE32 File Offset: 0x0019D032
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ExplorerBar.SpecialGroupHead.normal == null)
						{
							VisualStyleElement.ExplorerBar.SpecialGroupHead.normal = new VisualStyleElement(VisualStyleElement.ExplorerBar.className, VisualStyleElement.ExplorerBar.SpecialGroupHead.part, 0);
						}
						return VisualStyleElement.ExplorerBar.SpecialGroupHead.normal;
					}
				}

				// Token: 0x040044FC RID: 17660
				private static readonly int part = 12;

				// Token: 0x040044FD RID: 17661
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000810 RID: 2064
		public static class Header
		{
			// Token: 0x04004254 RID: 16980
			private static readonly string className = "HEADER";

			// Token: 0x020008DB RID: 2267
			public static class Item
			{
				// Token: 0x1700193B RID: 6459
				// (get) Token: 0x060071EF RID: 29167 RVA: 0x0019EE5E File Offset: 0x0019D05E
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Header.Item.normal == null)
						{
							VisualStyleElement.Header.Item.normal = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.Item.part, 1);
						}
						return VisualStyleElement.Header.Item.normal;
					}
				}

				// Token: 0x1700193C RID: 6460
				// (get) Token: 0x060071F0 RID: 29168 RVA: 0x0019EE81 File Offset: 0x0019D081
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Header.Item.hot == null)
						{
							VisualStyleElement.Header.Item.hot = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.Item.part, 2);
						}
						return VisualStyleElement.Header.Item.hot;
					}
				}

				// Token: 0x1700193D RID: 6461
				// (get) Token: 0x060071F1 RID: 29169 RVA: 0x0019EEA4 File Offset: 0x0019D0A4
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Header.Item.pressed == null)
						{
							VisualStyleElement.Header.Item.pressed = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.Item.part, 3);
						}
						return VisualStyleElement.Header.Item.pressed;
					}
				}

				// Token: 0x040044FE RID: 17662
				private static readonly int part = 1;

				// Token: 0x040044FF RID: 17663
				private static VisualStyleElement normal;

				// Token: 0x04004500 RID: 17664
				private static VisualStyleElement hot;

				// Token: 0x04004501 RID: 17665
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008DC RID: 2268
			public static class ItemLeft
			{
				// Token: 0x1700193E RID: 6462
				// (get) Token: 0x060071F3 RID: 29171 RVA: 0x0019EECF File Offset: 0x0019D0CF
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Header.ItemLeft.normal == null)
						{
							VisualStyleElement.Header.ItemLeft.normal = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.ItemLeft.part, 1);
						}
						return VisualStyleElement.Header.ItemLeft.normal;
					}
				}

				// Token: 0x1700193F RID: 6463
				// (get) Token: 0x060071F4 RID: 29172 RVA: 0x0019EEF2 File Offset: 0x0019D0F2
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Header.ItemLeft.hot == null)
						{
							VisualStyleElement.Header.ItemLeft.hot = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.ItemLeft.part, 2);
						}
						return VisualStyleElement.Header.ItemLeft.hot;
					}
				}

				// Token: 0x17001940 RID: 6464
				// (get) Token: 0x060071F5 RID: 29173 RVA: 0x0019EF15 File Offset: 0x0019D115
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Header.ItemLeft.pressed == null)
						{
							VisualStyleElement.Header.ItemLeft.pressed = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.ItemLeft.part, 3);
						}
						return VisualStyleElement.Header.ItemLeft.pressed;
					}
				}

				// Token: 0x04004502 RID: 17666
				private static readonly int part = 2;

				// Token: 0x04004503 RID: 17667
				private static VisualStyleElement normal;

				// Token: 0x04004504 RID: 17668
				private static VisualStyleElement hot;

				// Token: 0x04004505 RID: 17669
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008DD RID: 2269
			public static class ItemRight
			{
				// Token: 0x17001941 RID: 6465
				// (get) Token: 0x060071F7 RID: 29175 RVA: 0x0019EF40 File Offset: 0x0019D140
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Header.ItemRight.normal == null)
						{
							VisualStyleElement.Header.ItemRight.normal = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.ItemRight.part, 1);
						}
						return VisualStyleElement.Header.ItemRight.normal;
					}
				}

				// Token: 0x17001942 RID: 6466
				// (get) Token: 0x060071F8 RID: 29176 RVA: 0x0019EF63 File Offset: 0x0019D163
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Header.ItemRight.hot == null)
						{
							VisualStyleElement.Header.ItemRight.hot = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.ItemRight.part, 2);
						}
						return VisualStyleElement.Header.ItemRight.hot;
					}
				}

				// Token: 0x17001943 RID: 6467
				// (get) Token: 0x060071F9 RID: 29177 RVA: 0x0019EF86 File Offset: 0x0019D186
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Header.ItemRight.pressed == null)
						{
							VisualStyleElement.Header.ItemRight.pressed = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.ItemRight.part, 3);
						}
						return VisualStyleElement.Header.ItemRight.pressed;
					}
				}

				// Token: 0x04004506 RID: 17670
				private static readonly int part = 3;

				// Token: 0x04004507 RID: 17671
				private static VisualStyleElement normal;

				// Token: 0x04004508 RID: 17672
				private static VisualStyleElement hot;

				// Token: 0x04004509 RID: 17673
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008DE RID: 2270
			public static class SortArrow
			{
				// Token: 0x17001944 RID: 6468
				// (get) Token: 0x060071FB RID: 29179 RVA: 0x0019EFB1 File Offset: 0x0019D1B1
				public static VisualStyleElement SortedUp
				{
					get
					{
						if (VisualStyleElement.Header.SortArrow.sortedup == null)
						{
							VisualStyleElement.Header.SortArrow.sortedup = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.SortArrow.part, 1);
						}
						return VisualStyleElement.Header.SortArrow.sortedup;
					}
				}

				// Token: 0x17001945 RID: 6469
				// (get) Token: 0x060071FC RID: 29180 RVA: 0x0019EFD4 File Offset: 0x0019D1D4
				public static VisualStyleElement SortedDown
				{
					get
					{
						if (VisualStyleElement.Header.SortArrow.sorteddown == null)
						{
							VisualStyleElement.Header.SortArrow.sorteddown = new VisualStyleElement(VisualStyleElement.Header.className, VisualStyleElement.Header.SortArrow.part, 2);
						}
						return VisualStyleElement.Header.SortArrow.sorteddown;
					}
				}

				// Token: 0x0400450A RID: 17674
				private static readonly int part = 4;

				// Token: 0x0400450B RID: 17675
				private static VisualStyleElement sortedup;

				// Token: 0x0400450C RID: 17676
				private static VisualStyleElement sorteddown;
			}
		}

		// Token: 0x02000811 RID: 2065
		public static class ListView
		{
			// Token: 0x04004255 RID: 16981
			private static readonly string className = "LISTVIEW";

			// Token: 0x020008DF RID: 2271
			public static class Item
			{
				// Token: 0x17001946 RID: 6470
				// (get) Token: 0x060071FE RID: 29182 RVA: 0x0019EFFF File Offset: 0x0019D1FF
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ListView.Item.normal == null)
						{
							VisualStyleElement.ListView.Item.normal = new VisualStyleElement(VisualStyleElement.ListView.className, VisualStyleElement.ListView.Item.part, 1);
						}
						return VisualStyleElement.ListView.Item.normal;
					}
				}

				// Token: 0x17001947 RID: 6471
				// (get) Token: 0x060071FF RID: 29183 RVA: 0x0019F022 File Offset: 0x0019D222
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ListView.Item.hot == null)
						{
							VisualStyleElement.ListView.Item.hot = new VisualStyleElement(VisualStyleElement.ListView.className, VisualStyleElement.ListView.Item.part, 2);
						}
						return VisualStyleElement.ListView.Item.hot;
					}
				}

				// Token: 0x17001948 RID: 6472
				// (get) Token: 0x06007200 RID: 29184 RVA: 0x0019F045 File Offset: 0x0019D245
				public static VisualStyleElement Selected
				{
					get
					{
						if (VisualStyleElement.ListView.Item.selected == null)
						{
							VisualStyleElement.ListView.Item.selected = new VisualStyleElement(VisualStyleElement.ListView.className, VisualStyleElement.ListView.Item.part, 3);
						}
						return VisualStyleElement.ListView.Item.selected;
					}
				}

				// Token: 0x17001949 RID: 6473
				// (get) Token: 0x06007201 RID: 29185 RVA: 0x0019F068 File Offset: 0x0019D268
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ListView.Item.disabled == null)
						{
							VisualStyleElement.ListView.Item.disabled = new VisualStyleElement(VisualStyleElement.ListView.className, VisualStyleElement.ListView.Item.part, 4);
						}
						return VisualStyleElement.ListView.Item.disabled;
					}
				}

				// Token: 0x1700194A RID: 6474
				// (get) Token: 0x06007202 RID: 29186 RVA: 0x0019F08B File Offset: 0x0019D28B
				public static VisualStyleElement SelectedNotFocus
				{
					get
					{
						if (VisualStyleElement.ListView.Item.selectednotfocus == null)
						{
							VisualStyleElement.ListView.Item.selectednotfocus = new VisualStyleElement(VisualStyleElement.ListView.className, VisualStyleElement.ListView.Item.part, 5);
						}
						return VisualStyleElement.ListView.Item.selectednotfocus;
					}
				}

				// Token: 0x0400450D RID: 17677
				private static readonly int part = 1;

				// Token: 0x0400450E RID: 17678
				private static VisualStyleElement normal;

				// Token: 0x0400450F RID: 17679
				private static VisualStyleElement hot;

				// Token: 0x04004510 RID: 17680
				private static VisualStyleElement selected;

				// Token: 0x04004511 RID: 17681
				private static VisualStyleElement disabled;

				// Token: 0x04004512 RID: 17682
				private static VisualStyleElement selectednotfocus;
			}

			// Token: 0x020008E0 RID: 2272
			public static class Group
			{
				// Token: 0x1700194B RID: 6475
				// (get) Token: 0x06007204 RID: 29188 RVA: 0x0019F0B6 File Offset: 0x0019D2B6
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ListView.Group.normal == null)
						{
							VisualStyleElement.ListView.Group.normal = new VisualStyleElement(VisualStyleElement.ListView.className, VisualStyleElement.ListView.Group.part, 0);
						}
						return VisualStyleElement.ListView.Group.normal;
					}
				}

				// Token: 0x04004513 RID: 17683
				private static readonly int part = 2;

				// Token: 0x04004514 RID: 17684
				private static VisualStyleElement normal;
			}

			// Token: 0x020008E1 RID: 2273
			public static class Detail
			{
				// Token: 0x1700194C RID: 6476
				// (get) Token: 0x06007206 RID: 29190 RVA: 0x0019F0E1 File Offset: 0x0019D2E1
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ListView.Detail.normal == null)
						{
							VisualStyleElement.ListView.Detail.normal = new VisualStyleElement(VisualStyleElement.ListView.className, VisualStyleElement.ListView.Detail.part, 0);
						}
						return VisualStyleElement.ListView.Detail.normal;
					}
				}

				// Token: 0x04004515 RID: 17685
				private static readonly int part = 3;

				// Token: 0x04004516 RID: 17686
				private static VisualStyleElement normal;
			}

			// Token: 0x020008E2 RID: 2274
			public static class SortedDetail
			{
				// Token: 0x1700194D RID: 6477
				// (get) Token: 0x06007208 RID: 29192 RVA: 0x0019F10C File Offset: 0x0019D30C
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ListView.SortedDetail.normal == null)
						{
							VisualStyleElement.ListView.SortedDetail.normal = new VisualStyleElement(VisualStyleElement.ListView.className, VisualStyleElement.ListView.SortedDetail.part, 0);
						}
						return VisualStyleElement.ListView.SortedDetail.normal;
					}
				}

				// Token: 0x04004517 RID: 17687
				private static readonly int part = 4;

				// Token: 0x04004518 RID: 17688
				private static VisualStyleElement normal;
			}

			// Token: 0x020008E3 RID: 2275
			public static class EmptyText
			{
				// Token: 0x1700194E RID: 6478
				// (get) Token: 0x0600720A RID: 29194 RVA: 0x0019F137 File Offset: 0x0019D337
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ListView.EmptyText.normal == null)
						{
							VisualStyleElement.ListView.EmptyText.normal = new VisualStyleElement(VisualStyleElement.ListView.className, VisualStyleElement.ListView.EmptyText.part, 0);
						}
						return VisualStyleElement.ListView.EmptyText.normal;
					}
				}

				// Token: 0x04004519 RID: 17689
				private static readonly int part = 5;

				// Token: 0x0400451A RID: 17690
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000812 RID: 2066
		public static class MenuBand
		{
			// Token: 0x04004256 RID: 16982
			private static readonly string className = "MENUBAND";

			// Token: 0x020008E4 RID: 2276
			public static class NewApplicationButton
			{
				// Token: 0x1700194F RID: 6479
				// (get) Token: 0x0600720C RID: 29196 RVA: 0x0019F162 File Offset: 0x0019D362
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.MenuBand.NewApplicationButton.normal == null)
						{
							VisualStyleElement.MenuBand.NewApplicationButton.normal = new VisualStyleElement(VisualStyleElement.MenuBand.className, VisualStyleElement.MenuBand.NewApplicationButton.part, 1);
						}
						return VisualStyleElement.MenuBand.NewApplicationButton.normal;
					}
				}

				// Token: 0x17001950 RID: 6480
				// (get) Token: 0x0600720D RID: 29197 RVA: 0x0019F185 File Offset: 0x0019D385
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.MenuBand.NewApplicationButton.hot == null)
						{
							VisualStyleElement.MenuBand.NewApplicationButton.hot = new VisualStyleElement(VisualStyleElement.MenuBand.className, VisualStyleElement.MenuBand.NewApplicationButton.part, 2);
						}
						return VisualStyleElement.MenuBand.NewApplicationButton.hot;
					}
				}

				// Token: 0x17001951 RID: 6481
				// (get) Token: 0x0600720E RID: 29198 RVA: 0x0019F1A8 File Offset: 0x0019D3A8
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.MenuBand.NewApplicationButton.pressed == null)
						{
							VisualStyleElement.MenuBand.NewApplicationButton.pressed = new VisualStyleElement(VisualStyleElement.MenuBand.className, VisualStyleElement.MenuBand.NewApplicationButton.part, 3);
						}
						return VisualStyleElement.MenuBand.NewApplicationButton.pressed;
					}
				}

				// Token: 0x17001952 RID: 6482
				// (get) Token: 0x0600720F RID: 29199 RVA: 0x0019F1CB File Offset: 0x0019D3CB
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.MenuBand.NewApplicationButton.disabled == null)
						{
							VisualStyleElement.MenuBand.NewApplicationButton.disabled = new VisualStyleElement(VisualStyleElement.MenuBand.className, VisualStyleElement.MenuBand.NewApplicationButton.part, 4);
						}
						return VisualStyleElement.MenuBand.NewApplicationButton.disabled;
					}
				}

				// Token: 0x17001953 RID: 6483
				// (get) Token: 0x06007210 RID: 29200 RVA: 0x0019F1EE File Offset: 0x0019D3EE
				public static VisualStyleElement Checked
				{
					get
					{
						if (VisualStyleElement.MenuBand.NewApplicationButton._checked == null)
						{
							VisualStyleElement.MenuBand.NewApplicationButton._checked = new VisualStyleElement(VisualStyleElement.MenuBand.className, VisualStyleElement.MenuBand.NewApplicationButton.part, 5);
						}
						return VisualStyleElement.MenuBand.NewApplicationButton._checked;
					}
				}

				// Token: 0x17001954 RID: 6484
				// (get) Token: 0x06007211 RID: 29201 RVA: 0x0019F211 File Offset: 0x0019D411
				public static VisualStyleElement HotChecked
				{
					get
					{
						if (VisualStyleElement.MenuBand.NewApplicationButton.hotchecked == null)
						{
							VisualStyleElement.MenuBand.NewApplicationButton.hotchecked = new VisualStyleElement(VisualStyleElement.MenuBand.className, VisualStyleElement.MenuBand.NewApplicationButton.part, 6);
						}
						return VisualStyleElement.MenuBand.NewApplicationButton.hotchecked;
					}
				}

				// Token: 0x0400451B RID: 17691
				private static readonly int part = 1;

				// Token: 0x0400451C RID: 17692
				private static VisualStyleElement normal;

				// Token: 0x0400451D RID: 17693
				private static VisualStyleElement hot;

				// Token: 0x0400451E RID: 17694
				private static VisualStyleElement pressed;

				// Token: 0x0400451F RID: 17695
				private static VisualStyleElement disabled;

				// Token: 0x04004520 RID: 17696
				private static VisualStyleElement _checked;

				// Token: 0x04004521 RID: 17697
				private static VisualStyleElement hotchecked;
			}

			// Token: 0x020008E5 RID: 2277
			public static class Separator
			{
				// Token: 0x17001955 RID: 6485
				// (get) Token: 0x06007213 RID: 29203 RVA: 0x0019F23C File Offset: 0x0019D43C
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.MenuBand.Separator.normal == null)
						{
							VisualStyleElement.MenuBand.Separator.normal = new VisualStyleElement(VisualStyleElement.MenuBand.className, VisualStyleElement.MenuBand.Separator.part, 0);
						}
						return VisualStyleElement.MenuBand.Separator.normal;
					}
				}

				// Token: 0x04004522 RID: 17698
				private static readonly int part = 2;

				// Token: 0x04004523 RID: 17699
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000813 RID: 2067
		public static class Menu
		{
			// Token: 0x04004257 RID: 16983
			private static readonly string className = "MENU";

			// Token: 0x020008E6 RID: 2278
			public static class Item
			{
				// Token: 0x17001956 RID: 6486
				// (get) Token: 0x06007215 RID: 29205 RVA: 0x0019F267 File Offset: 0x0019D467
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Menu.Item.normal == null)
						{
							VisualStyleElement.Menu.Item.normal = new VisualStyleElement(VisualStyleElement.Menu.className, VisualStyleElement.Menu.Item.part, 1);
						}
						return VisualStyleElement.Menu.Item.normal;
					}
				}

				// Token: 0x17001957 RID: 6487
				// (get) Token: 0x06007216 RID: 29206 RVA: 0x0019F28A File Offset: 0x0019D48A
				public static VisualStyleElement Selected
				{
					get
					{
						if (VisualStyleElement.Menu.Item.selected == null)
						{
							VisualStyleElement.Menu.Item.selected = new VisualStyleElement(VisualStyleElement.Menu.className, VisualStyleElement.Menu.Item.part, 2);
						}
						return VisualStyleElement.Menu.Item.selected;
					}
				}

				// Token: 0x17001958 RID: 6488
				// (get) Token: 0x06007217 RID: 29207 RVA: 0x0019F2AD File Offset: 0x0019D4AD
				public static VisualStyleElement Demoted
				{
					get
					{
						if (VisualStyleElement.Menu.Item.demoted == null)
						{
							VisualStyleElement.Menu.Item.demoted = new VisualStyleElement(VisualStyleElement.Menu.className, VisualStyleElement.Menu.Item.part, 3);
						}
						return VisualStyleElement.Menu.Item.demoted;
					}
				}

				// Token: 0x04004524 RID: 17700
				private static readonly int part = 1;

				// Token: 0x04004525 RID: 17701
				private static VisualStyleElement normal;

				// Token: 0x04004526 RID: 17702
				private static VisualStyleElement selected;

				// Token: 0x04004527 RID: 17703
				private static VisualStyleElement demoted;
			}

			// Token: 0x020008E7 RID: 2279
			public static class DropDown
			{
				// Token: 0x17001959 RID: 6489
				// (get) Token: 0x06007219 RID: 29209 RVA: 0x0019F2D8 File Offset: 0x0019D4D8
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Menu.DropDown.normal == null)
						{
							VisualStyleElement.Menu.DropDown.normal = new VisualStyleElement(VisualStyleElement.Menu.className, VisualStyleElement.Menu.DropDown.part, 0);
						}
						return VisualStyleElement.Menu.DropDown.normal;
					}
				}

				// Token: 0x04004528 RID: 17704
				private static readonly int part = 2;

				// Token: 0x04004529 RID: 17705
				private static VisualStyleElement normal;
			}

			// Token: 0x020008E8 RID: 2280
			public static class BarItem
			{
				// Token: 0x1700195A RID: 6490
				// (get) Token: 0x0600721B RID: 29211 RVA: 0x0019F303 File Offset: 0x0019D503
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Menu.BarItem.normal == null)
						{
							VisualStyleElement.Menu.BarItem.normal = new VisualStyleElement(VisualStyleElement.Menu.className, VisualStyleElement.Menu.BarItem.part, 0);
						}
						return VisualStyleElement.Menu.BarItem.normal;
					}
				}

				// Token: 0x0400452A RID: 17706
				private static readonly int part = 3;

				// Token: 0x0400452B RID: 17707
				private static VisualStyleElement normal;
			}

			// Token: 0x020008E9 RID: 2281
			public static class BarDropDown
			{
				// Token: 0x1700195B RID: 6491
				// (get) Token: 0x0600721D RID: 29213 RVA: 0x0019F32E File Offset: 0x0019D52E
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Menu.BarDropDown.normal == null)
						{
							VisualStyleElement.Menu.BarDropDown.normal = new VisualStyleElement(VisualStyleElement.Menu.className, VisualStyleElement.Menu.BarDropDown.part, 0);
						}
						return VisualStyleElement.Menu.BarDropDown.normal;
					}
				}

				// Token: 0x0400452C RID: 17708
				private static readonly int part = 4;

				// Token: 0x0400452D RID: 17709
				private static VisualStyleElement normal;
			}

			// Token: 0x020008EA RID: 2282
			public static class Chevron
			{
				// Token: 0x1700195C RID: 6492
				// (get) Token: 0x0600721F RID: 29215 RVA: 0x0019F359 File Offset: 0x0019D559
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Menu.Chevron.normal == null)
						{
							VisualStyleElement.Menu.Chevron.normal = new VisualStyleElement(VisualStyleElement.Menu.className, VisualStyleElement.Menu.Chevron.part, 0);
						}
						return VisualStyleElement.Menu.Chevron.normal;
					}
				}

				// Token: 0x0400452E RID: 17710
				private static readonly int part = 5;

				// Token: 0x0400452F RID: 17711
				private static VisualStyleElement normal;
			}

			// Token: 0x020008EB RID: 2283
			public static class Separator
			{
				// Token: 0x1700195D RID: 6493
				// (get) Token: 0x06007221 RID: 29217 RVA: 0x0019F384 File Offset: 0x0019D584
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Menu.Separator.normal == null)
						{
							VisualStyleElement.Menu.Separator.normal = new VisualStyleElement(VisualStyleElement.Menu.className, VisualStyleElement.Menu.Separator.part, 0);
						}
						return VisualStyleElement.Menu.Separator.normal;
					}
				}

				// Token: 0x04004530 RID: 17712
				private static readonly int part = 6;

				// Token: 0x04004531 RID: 17713
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000814 RID: 2068
		public static class ProgressBar
		{
			// Token: 0x04004258 RID: 16984
			private static readonly string className = "PROGRESS";

			// Token: 0x020008EC RID: 2284
			public static class Bar
			{
				// Token: 0x1700195E RID: 6494
				// (get) Token: 0x06007223 RID: 29219 RVA: 0x0019F3AF File Offset: 0x0019D5AF
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ProgressBar.Bar.normal == null)
						{
							VisualStyleElement.ProgressBar.Bar.normal = new VisualStyleElement(VisualStyleElement.ProgressBar.className, VisualStyleElement.ProgressBar.Bar.part, 0);
						}
						return VisualStyleElement.ProgressBar.Bar.normal;
					}
				}

				// Token: 0x04004532 RID: 17714
				private static readonly int part = 1;

				// Token: 0x04004533 RID: 17715
				private static VisualStyleElement normal;
			}

			// Token: 0x020008ED RID: 2285
			public static class BarVertical
			{
				// Token: 0x1700195F RID: 6495
				// (get) Token: 0x06007225 RID: 29221 RVA: 0x0019F3DA File Offset: 0x0019D5DA
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ProgressBar.BarVertical.normal == null)
						{
							VisualStyleElement.ProgressBar.BarVertical.normal = new VisualStyleElement(VisualStyleElement.ProgressBar.className, VisualStyleElement.ProgressBar.BarVertical.part, 0);
						}
						return VisualStyleElement.ProgressBar.BarVertical.normal;
					}
				}

				// Token: 0x04004534 RID: 17716
				private static readonly int part = 2;

				// Token: 0x04004535 RID: 17717
				private static VisualStyleElement normal;
			}

			// Token: 0x020008EE RID: 2286
			public static class Chunk
			{
				// Token: 0x17001960 RID: 6496
				// (get) Token: 0x06007227 RID: 29223 RVA: 0x0019F405 File Offset: 0x0019D605
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ProgressBar.Chunk.normal == null)
						{
							VisualStyleElement.ProgressBar.Chunk.normal = new VisualStyleElement(VisualStyleElement.ProgressBar.className, VisualStyleElement.ProgressBar.Chunk.part, 0);
						}
						return VisualStyleElement.ProgressBar.Chunk.normal;
					}
				}

				// Token: 0x04004536 RID: 17718
				private static readonly int part = 3;

				// Token: 0x04004537 RID: 17719
				private static VisualStyleElement normal;
			}

			// Token: 0x020008EF RID: 2287
			public static class ChunkVertical
			{
				// Token: 0x17001961 RID: 6497
				// (get) Token: 0x06007229 RID: 29225 RVA: 0x0019F430 File Offset: 0x0019D630
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ProgressBar.ChunkVertical.normal == null)
						{
							VisualStyleElement.ProgressBar.ChunkVertical.normal = new VisualStyleElement(VisualStyleElement.ProgressBar.className, VisualStyleElement.ProgressBar.ChunkVertical.part, 0);
						}
						return VisualStyleElement.ProgressBar.ChunkVertical.normal;
					}
				}

				// Token: 0x04004538 RID: 17720
				private static readonly int part = 4;

				// Token: 0x04004539 RID: 17721
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000815 RID: 2069
		public static class Rebar
		{
			// Token: 0x04004259 RID: 16985
			private static readonly string className = "REBAR";

			// Token: 0x020008F0 RID: 2288
			public static class Gripper
			{
				// Token: 0x17001962 RID: 6498
				// (get) Token: 0x0600722B RID: 29227 RVA: 0x0019F45B File Offset: 0x0019D65B
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Rebar.Gripper.normal == null)
						{
							VisualStyleElement.Rebar.Gripper.normal = new VisualStyleElement(VisualStyleElement.Rebar.className, VisualStyleElement.Rebar.Gripper.part, 0);
						}
						return VisualStyleElement.Rebar.Gripper.normal;
					}
				}

				// Token: 0x0400453A RID: 17722
				private static readonly int part = 1;

				// Token: 0x0400453B RID: 17723
				private static VisualStyleElement normal;
			}

			// Token: 0x020008F1 RID: 2289
			public static class GripperVertical
			{
				// Token: 0x17001963 RID: 6499
				// (get) Token: 0x0600722D RID: 29229 RVA: 0x0019F486 File Offset: 0x0019D686
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Rebar.GripperVertical.normal == null)
						{
							VisualStyleElement.Rebar.GripperVertical.normal = new VisualStyleElement(VisualStyleElement.Rebar.className, VisualStyleElement.Rebar.GripperVertical.part, 0);
						}
						return VisualStyleElement.Rebar.GripperVertical.normal;
					}
				}

				// Token: 0x0400453C RID: 17724
				private static readonly int part = 2;

				// Token: 0x0400453D RID: 17725
				private static VisualStyleElement normal;
			}

			// Token: 0x020008F2 RID: 2290
			public static class Band
			{
				// Token: 0x17001964 RID: 6500
				// (get) Token: 0x0600722F RID: 29231 RVA: 0x0019F4B1 File Offset: 0x0019D6B1
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Rebar.Band.normal == null)
						{
							VisualStyleElement.Rebar.Band.normal = new VisualStyleElement(VisualStyleElement.Rebar.className, VisualStyleElement.Rebar.Band.part, 0);
						}
						return VisualStyleElement.Rebar.Band.normal;
					}
				}

				// Token: 0x0400453E RID: 17726
				private static readonly int part = 3;

				// Token: 0x0400453F RID: 17727
				private static VisualStyleElement normal;
			}

			// Token: 0x020008F3 RID: 2291
			public static class Chevron
			{
				// Token: 0x17001965 RID: 6501
				// (get) Token: 0x06007231 RID: 29233 RVA: 0x0019F4DC File Offset: 0x0019D6DC
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Rebar.Chevron.normal == null)
						{
							VisualStyleElement.Rebar.Chevron.normal = new VisualStyleElement(VisualStyleElement.Rebar.className, VisualStyleElement.Rebar.Chevron.part, 1);
						}
						return VisualStyleElement.Rebar.Chevron.normal;
					}
				}

				// Token: 0x17001966 RID: 6502
				// (get) Token: 0x06007232 RID: 29234 RVA: 0x0019F4FF File Offset: 0x0019D6FF
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Rebar.Chevron.hot == null)
						{
							VisualStyleElement.Rebar.Chevron.hot = new VisualStyleElement(VisualStyleElement.Rebar.className, VisualStyleElement.Rebar.Chevron.part, 2);
						}
						return VisualStyleElement.Rebar.Chevron.hot;
					}
				}

				// Token: 0x17001967 RID: 6503
				// (get) Token: 0x06007233 RID: 29235 RVA: 0x0019F522 File Offset: 0x0019D722
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Rebar.Chevron.pressed == null)
						{
							VisualStyleElement.Rebar.Chevron.pressed = new VisualStyleElement(VisualStyleElement.Rebar.className, VisualStyleElement.Rebar.Chevron.part, 3);
						}
						return VisualStyleElement.Rebar.Chevron.pressed;
					}
				}

				// Token: 0x04004540 RID: 17728
				private static readonly int part = 4;

				// Token: 0x04004541 RID: 17729
				private static VisualStyleElement normal;

				// Token: 0x04004542 RID: 17730
				private static VisualStyleElement hot;

				// Token: 0x04004543 RID: 17731
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008F4 RID: 2292
			public static class ChevronVertical
			{
				// Token: 0x17001968 RID: 6504
				// (get) Token: 0x06007235 RID: 29237 RVA: 0x0019F54D File Offset: 0x0019D74D
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Rebar.ChevronVertical.normal == null)
						{
							VisualStyleElement.Rebar.ChevronVertical.normal = new VisualStyleElement(VisualStyleElement.Rebar.className, VisualStyleElement.Rebar.ChevronVertical.part, 1);
						}
						return VisualStyleElement.Rebar.ChevronVertical.normal;
					}
				}

				// Token: 0x17001969 RID: 6505
				// (get) Token: 0x06007236 RID: 29238 RVA: 0x0019F570 File Offset: 0x0019D770
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Rebar.ChevronVertical.hot == null)
						{
							VisualStyleElement.Rebar.ChevronVertical.hot = new VisualStyleElement(VisualStyleElement.Rebar.className, VisualStyleElement.Rebar.ChevronVertical.part, 2);
						}
						return VisualStyleElement.Rebar.ChevronVertical.hot;
					}
				}

				// Token: 0x1700196A RID: 6506
				// (get) Token: 0x06007237 RID: 29239 RVA: 0x0019F593 File Offset: 0x0019D793
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Rebar.ChevronVertical.pressed == null)
						{
							VisualStyleElement.Rebar.ChevronVertical.pressed = new VisualStyleElement(VisualStyleElement.Rebar.className, VisualStyleElement.Rebar.ChevronVertical.part, 3);
						}
						return VisualStyleElement.Rebar.ChevronVertical.pressed;
					}
				}

				// Token: 0x04004544 RID: 17732
				private static readonly int part = 5;

				// Token: 0x04004545 RID: 17733
				private static VisualStyleElement normal;

				// Token: 0x04004546 RID: 17734
				private static VisualStyleElement hot;

				// Token: 0x04004547 RID: 17735
				private static VisualStyleElement pressed;
			}
		}

		// Token: 0x02000816 RID: 2070
		public static class StartPanel
		{
			// Token: 0x0400425A RID: 16986
			private static readonly string className = "STARTPANEL";

			// Token: 0x020008F5 RID: 2293
			public static class UserPane
			{
				// Token: 0x1700196B RID: 6507
				// (get) Token: 0x06007239 RID: 29241 RVA: 0x0019F5BE File Offset: 0x0019D7BE
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.UserPane.normal == null)
						{
							VisualStyleElement.StartPanel.UserPane.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.UserPane.part, 0);
						}
						return VisualStyleElement.StartPanel.UserPane.normal;
					}
				}

				// Token: 0x04004548 RID: 17736
				private static readonly int part = 1;

				// Token: 0x04004549 RID: 17737
				private static VisualStyleElement normal;
			}

			// Token: 0x020008F6 RID: 2294
			public static class MorePrograms
			{
				// Token: 0x1700196C RID: 6508
				// (get) Token: 0x0600723B RID: 29243 RVA: 0x0019F5E9 File Offset: 0x0019D7E9
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.MorePrograms.normal == null)
						{
							VisualStyleElement.StartPanel.MorePrograms.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.MorePrograms.part, 0);
						}
						return VisualStyleElement.StartPanel.MorePrograms.normal;
					}
				}

				// Token: 0x0400454A RID: 17738
				private static readonly int part = 2;

				// Token: 0x0400454B RID: 17739
				private static VisualStyleElement normal;
			}

			// Token: 0x020008F7 RID: 2295
			public static class MoreProgramsArrow
			{
				// Token: 0x1700196D RID: 6509
				// (get) Token: 0x0600723D RID: 29245 RVA: 0x0019F614 File Offset: 0x0019D814
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.MoreProgramsArrow.normal == null)
						{
							VisualStyleElement.StartPanel.MoreProgramsArrow.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.MoreProgramsArrow.part, 1);
						}
						return VisualStyleElement.StartPanel.MoreProgramsArrow.normal;
					}
				}

				// Token: 0x1700196E RID: 6510
				// (get) Token: 0x0600723E RID: 29246 RVA: 0x0019F637 File Offset: 0x0019D837
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.StartPanel.MoreProgramsArrow.hot == null)
						{
							VisualStyleElement.StartPanel.MoreProgramsArrow.hot = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.MoreProgramsArrow.part, 2);
						}
						return VisualStyleElement.StartPanel.MoreProgramsArrow.hot;
					}
				}

				// Token: 0x1700196F RID: 6511
				// (get) Token: 0x0600723F RID: 29247 RVA: 0x0019F65A File Offset: 0x0019D85A
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.StartPanel.MoreProgramsArrow.pressed == null)
						{
							VisualStyleElement.StartPanel.MoreProgramsArrow.pressed = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.MoreProgramsArrow.part, 3);
						}
						return VisualStyleElement.StartPanel.MoreProgramsArrow.pressed;
					}
				}

				// Token: 0x0400454C RID: 17740
				private static readonly int part = 3;

				// Token: 0x0400454D RID: 17741
				private static VisualStyleElement normal;

				// Token: 0x0400454E RID: 17742
				private static VisualStyleElement hot;

				// Token: 0x0400454F RID: 17743
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008F8 RID: 2296
			public static class ProgList
			{
				// Token: 0x17001970 RID: 6512
				// (get) Token: 0x06007241 RID: 29249 RVA: 0x0019F685 File Offset: 0x0019D885
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.ProgList.normal == null)
						{
							VisualStyleElement.StartPanel.ProgList.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.ProgList.part, 0);
						}
						return VisualStyleElement.StartPanel.ProgList.normal;
					}
				}

				// Token: 0x04004550 RID: 17744
				private static readonly int part = 4;

				// Token: 0x04004551 RID: 17745
				private static VisualStyleElement normal;
			}

			// Token: 0x020008F9 RID: 2297
			public static class ProgListSeparator
			{
				// Token: 0x17001971 RID: 6513
				// (get) Token: 0x06007243 RID: 29251 RVA: 0x0019F6B0 File Offset: 0x0019D8B0
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.ProgListSeparator.normal == null)
						{
							VisualStyleElement.StartPanel.ProgListSeparator.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.ProgListSeparator.part, 0);
						}
						return VisualStyleElement.StartPanel.ProgListSeparator.normal;
					}
				}

				// Token: 0x04004552 RID: 17746
				private static readonly int part = 5;

				// Token: 0x04004553 RID: 17747
				private static VisualStyleElement normal;
			}

			// Token: 0x020008FA RID: 2298
			public static class PlaceList
			{
				// Token: 0x17001972 RID: 6514
				// (get) Token: 0x06007245 RID: 29253 RVA: 0x0019F6DB File Offset: 0x0019D8DB
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.PlaceList.normal == null)
						{
							VisualStyleElement.StartPanel.PlaceList.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.PlaceList.part, 0);
						}
						return VisualStyleElement.StartPanel.PlaceList.normal;
					}
				}

				// Token: 0x04004554 RID: 17748
				private static readonly int part = 6;

				// Token: 0x04004555 RID: 17749
				private static VisualStyleElement normal;
			}

			// Token: 0x020008FB RID: 2299
			public static class PlaceListSeparator
			{
				// Token: 0x17001973 RID: 6515
				// (get) Token: 0x06007247 RID: 29255 RVA: 0x0019F706 File Offset: 0x0019D906
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.PlaceListSeparator.normal == null)
						{
							VisualStyleElement.StartPanel.PlaceListSeparator.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.PlaceListSeparator.part, 0);
						}
						return VisualStyleElement.StartPanel.PlaceListSeparator.normal;
					}
				}

				// Token: 0x04004556 RID: 17750
				private static readonly int part = 7;

				// Token: 0x04004557 RID: 17751
				private static VisualStyleElement normal;
			}

			// Token: 0x020008FC RID: 2300
			public static class LogOff
			{
				// Token: 0x17001974 RID: 6516
				// (get) Token: 0x06007249 RID: 29257 RVA: 0x0019F731 File Offset: 0x0019D931
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.LogOff.normal == null)
						{
							VisualStyleElement.StartPanel.LogOff.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.LogOff.part, 0);
						}
						return VisualStyleElement.StartPanel.LogOff.normal;
					}
				}

				// Token: 0x04004558 RID: 17752
				private static readonly int part = 8;

				// Token: 0x04004559 RID: 17753
				private static VisualStyleElement normal;
			}

			// Token: 0x020008FD RID: 2301
			public static class LogOffButtons
			{
				// Token: 0x17001975 RID: 6517
				// (get) Token: 0x0600724B RID: 29259 RVA: 0x0019F75C File Offset: 0x0019D95C
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.LogOffButtons.normal == null)
						{
							VisualStyleElement.StartPanel.LogOffButtons.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.LogOffButtons.part, 1);
						}
						return VisualStyleElement.StartPanel.LogOffButtons.normal;
					}
				}

				// Token: 0x17001976 RID: 6518
				// (get) Token: 0x0600724C RID: 29260 RVA: 0x0019F77F File Offset: 0x0019D97F
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.StartPanel.LogOffButtons.hot == null)
						{
							VisualStyleElement.StartPanel.LogOffButtons.hot = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.LogOffButtons.part, 2);
						}
						return VisualStyleElement.StartPanel.LogOffButtons.hot;
					}
				}

				// Token: 0x17001977 RID: 6519
				// (get) Token: 0x0600724D RID: 29261 RVA: 0x0019F7A2 File Offset: 0x0019D9A2
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.StartPanel.LogOffButtons.pressed == null)
						{
							VisualStyleElement.StartPanel.LogOffButtons.pressed = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.LogOffButtons.part, 3);
						}
						return VisualStyleElement.StartPanel.LogOffButtons.pressed;
					}
				}

				// Token: 0x0400455A RID: 17754
				private static readonly int part = 9;

				// Token: 0x0400455B RID: 17755
				private static VisualStyleElement normal;

				// Token: 0x0400455C RID: 17756
				private static VisualStyleElement hot;

				// Token: 0x0400455D RID: 17757
				private static VisualStyleElement pressed;
			}

			// Token: 0x020008FE RID: 2302
			public static class UserPicture
			{
				// Token: 0x17001978 RID: 6520
				// (get) Token: 0x0600724F RID: 29263 RVA: 0x0019F7CE File Offset: 0x0019D9CE
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.UserPicture.normal == null)
						{
							VisualStyleElement.StartPanel.UserPicture.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.UserPicture.part, 0);
						}
						return VisualStyleElement.StartPanel.UserPicture.normal;
					}
				}

				// Token: 0x0400455E RID: 17758
				private static readonly int part = 10;

				// Token: 0x0400455F RID: 17759
				private static VisualStyleElement normal;
			}

			// Token: 0x020008FF RID: 2303
			public static class Preview
			{
				// Token: 0x17001979 RID: 6521
				// (get) Token: 0x06007251 RID: 29265 RVA: 0x0019F7FA File Offset: 0x0019D9FA
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.StartPanel.Preview.normal == null)
						{
							VisualStyleElement.StartPanel.Preview.normal = new VisualStyleElement(VisualStyleElement.StartPanel.className, VisualStyleElement.StartPanel.Preview.part, 0);
						}
						return VisualStyleElement.StartPanel.Preview.normal;
					}
				}

				// Token: 0x04004560 RID: 17760
				private static readonly int part = 11;

				// Token: 0x04004561 RID: 17761
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000817 RID: 2071
		public static class Status
		{
			// Token: 0x0400425B RID: 16987
			private static readonly string className = "STATUS";

			// Token: 0x02000900 RID: 2304
			public static class Bar
			{
				// Token: 0x1700197A RID: 6522
				// (get) Token: 0x06007253 RID: 29267 RVA: 0x0019F826 File Offset: 0x0019DA26
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Status.Bar.normal == null)
						{
							VisualStyleElement.Status.Bar.normal = new VisualStyleElement(VisualStyleElement.Status.className, VisualStyleElement.Status.Bar.part, 0);
						}
						return VisualStyleElement.Status.Bar.normal;
					}
				}

				// Token: 0x04004562 RID: 17762
				private static readonly int part;

				// Token: 0x04004563 RID: 17763
				private static VisualStyleElement normal;
			}

			// Token: 0x02000901 RID: 2305
			public static class Pane
			{
				// Token: 0x1700197B RID: 6523
				// (get) Token: 0x06007254 RID: 29268 RVA: 0x0019F849 File Offset: 0x0019DA49
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Status.Pane.normal == null)
						{
							VisualStyleElement.Status.Pane.normal = new VisualStyleElement(VisualStyleElement.Status.className, VisualStyleElement.Status.Pane.part, 0);
						}
						return VisualStyleElement.Status.Pane.normal;
					}
				}

				// Token: 0x04004564 RID: 17764
				private static readonly int part = 1;

				// Token: 0x04004565 RID: 17765
				private static VisualStyleElement normal;
			}

			// Token: 0x02000902 RID: 2306
			public static class GripperPane
			{
				// Token: 0x1700197C RID: 6524
				// (get) Token: 0x06007256 RID: 29270 RVA: 0x0019F874 File Offset: 0x0019DA74
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Status.GripperPane.normal == null)
						{
							VisualStyleElement.Status.GripperPane.normal = new VisualStyleElement(VisualStyleElement.Status.className, VisualStyleElement.Status.GripperPane.part, 0);
						}
						return VisualStyleElement.Status.GripperPane.normal;
					}
				}

				// Token: 0x04004566 RID: 17766
				private static readonly int part = 2;

				// Token: 0x04004567 RID: 17767
				private static VisualStyleElement normal;
			}

			// Token: 0x02000903 RID: 2307
			public static class Gripper
			{
				// Token: 0x1700197D RID: 6525
				// (get) Token: 0x06007258 RID: 29272 RVA: 0x0019F89F File Offset: 0x0019DA9F
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Status.Gripper.normal == null)
						{
							VisualStyleElement.Status.Gripper.normal = new VisualStyleElement(VisualStyleElement.Status.className, VisualStyleElement.Status.Gripper.part, 0);
						}
						return VisualStyleElement.Status.Gripper.normal;
					}
				}

				// Token: 0x04004568 RID: 17768
				private static readonly int part = 3;

				// Token: 0x04004569 RID: 17769
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000818 RID: 2072
		public static class TaskBand
		{
			// Token: 0x0400425C RID: 16988
			private static readonly string className = "TASKBAND";

			// Token: 0x02000904 RID: 2308
			public static class GroupCount
			{
				// Token: 0x1700197E RID: 6526
				// (get) Token: 0x0600725A RID: 29274 RVA: 0x0019F8CA File Offset: 0x0019DACA
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TaskBand.GroupCount.normal == null)
						{
							VisualStyleElement.TaskBand.GroupCount.normal = new VisualStyleElement(VisualStyleElement.TaskBand.className, VisualStyleElement.TaskBand.GroupCount.part, 0);
						}
						return VisualStyleElement.TaskBand.GroupCount.normal;
					}
				}

				// Token: 0x0400456A RID: 17770
				private static readonly int part = 1;

				// Token: 0x0400456B RID: 17771
				private static VisualStyleElement normal;
			}

			// Token: 0x02000905 RID: 2309
			public static class FlashButton
			{
				// Token: 0x1700197F RID: 6527
				// (get) Token: 0x0600725C RID: 29276 RVA: 0x0019F8F5 File Offset: 0x0019DAF5
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TaskBand.FlashButton.normal == null)
						{
							VisualStyleElement.TaskBand.FlashButton.normal = new VisualStyleElement(VisualStyleElement.TaskBand.className, VisualStyleElement.TaskBand.FlashButton.part, 0);
						}
						return VisualStyleElement.TaskBand.FlashButton.normal;
					}
				}

				// Token: 0x0400456C RID: 17772
				private static readonly int part = 2;

				// Token: 0x0400456D RID: 17773
				private static VisualStyleElement normal;
			}

			// Token: 0x02000906 RID: 2310
			public static class FlashButtonGroupMenu
			{
				// Token: 0x17001980 RID: 6528
				// (get) Token: 0x0600725E RID: 29278 RVA: 0x0019F920 File Offset: 0x0019DB20
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TaskBand.FlashButtonGroupMenu.normal == null)
						{
							VisualStyleElement.TaskBand.FlashButtonGroupMenu.normal = new VisualStyleElement(VisualStyleElement.TaskBand.className, VisualStyleElement.TaskBand.FlashButtonGroupMenu.part, 0);
						}
						return VisualStyleElement.TaskBand.FlashButtonGroupMenu.normal;
					}
				}

				// Token: 0x0400456E RID: 17774
				private static readonly int part = 3;

				// Token: 0x0400456F RID: 17775
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000819 RID: 2073
		public static class TaskbarClock
		{
			// Token: 0x0400425D RID: 16989
			private static readonly string className = "CLOCK";

			// Token: 0x02000907 RID: 2311
			public static class Time
			{
				// Token: 0x17001981 RID: 6529
				// (get) Token: 0x06007260 RID: 29280 RVA: 0x0019F94B File Offset: 0x0019DB4B
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TaskbarClock.Time.normal == null)
						{
							VisualStyleElement.TaskbarClock.Time.normal = new VisualStyleElement(VisualStyleElement.TaskbarClock.className, VisualStyleElement.TaskbarClock.Time.part, 1);
						}
						return VisualStyleElement.TaskbarClock.Time.normal;
					}
				}

				// Token: 0x04004570 RID: 17776
				private static readonly int part = 1;

				// Token: 0x04004571 RID: 17777
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x0200081A RID: 2074
		public static class Taskbar
		{
			// Token: 0x0400425E RID: 16990
			private static readonly string className = "TASKBAR";

			// Token: 0x02000908 RID: 2312
			public static class BackgroundBottom
			{
				// Token: 0x17001982 RID: 6530
				// (get) Token: 0x06007262 RID: 29282 RVA: 0x0019F976 File Offset: 0x0019DB76
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Taskbar.BackgroundBottom.normal == null)
						{
							VisualStyleElement.Taskbar.BackgroundBottom.normal = new VisualStyleElement(VisualStyleElement.Taskbar.className, VisualStyleElement.Taskbar.BackgroundBottom.part, 0);
						}
						return VisualStyleElement.Taskbar.BackgroundBottom.normal;
					}
				}

				// Token: 0x04004572 RID: 17778
				private static readonly int part = 1;

				// Token: 0x04004573 RID: 17779
				private static VisualStyleElement normal;
			}

			// Token: 0x02000909 RID: 2313
			public static class BackgroundRight
			{
				// Token: 0x17001983 RID: 6531
				// (get) Token: 0x06007264 RID: 29284 RVA: 0x0019F9A1 File Offset: 0x0019DBA1
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Taskbar.BackgroundRight.normal == null)
						{
							VisualStyleElement.Taskbar.BackgroundRight.normal = new VisualStyleElement(VisualStyleElement.Taskbar.className, VisualStyleElement.Taskbar.BackgroundRight.part, 0);
						}
						return VisualStyleElement.Taskbar.BackgroundRight.normal;
					}
				}

				// Token: 0x04004574 RID: 17780
				private static readonly int part = 2;

				// Token: 0x04004575 RID: 17781
				private static VisualStyleElement normal;
			}

			// Token: 0x0200090A RID: 2314
			public static class BackgroundTop
			{
				// Token: 0x17001984 RID: 6532
				// (get) Token: 0x06007266 RID: 29286 RVA: 0x0019F9CC File Offset: 0x0019DBCC
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Taskbar.BackgroundTop.normal == null)
						{
							VisualStyleElement.Taskbar.BackgroundTop.normal = new VisualStyleElement(VisualStyleElement.Taskbar.className, VisualStyleElement.Taskbar.BackgroundTop.part, 0);
						}
						return VisualStyleElement.Taskbar.BackgroundTop.normal;
					}
				}

				// Token: 0x04004576 RID: 17782
				private static readonly int part = 3;

				// Token: 0x04004577 RID: 17783
				private static VisualStyleElement normal;
			}

			// Token: 0x0200090B RID: 2315
			public static class BackgroundLeft
			{
				// Token: 0x17001985 RID: 6533
				// (get) Token: 0x06007268 RID: 29288 RVA: 0x0019F9F7 File Offset: 0x0019DBF7
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Taskbar.BackgroundLeft.normal == null)
						{
							VisualStyleElement.Taskbar.BackgroundLeft.normal = new VisualStyleElement(VisualStyleElement.Taskbar.className, VisualStyleElement.Taskbar.BackgroundLeft.part, 0);
						}
						return VisualStyleElement.Taskbar.BackgroundLeft.normal;
					}
				}

				// Token: 0x04004578 RID: 17784
				private static readonly int part = 4;

				// Token: 0x04004579 RID: 17785
				private static VisualStyleElement normal;
			}

			// Token: 0x0200090C RID: 2316
			public static class SizingBarBottom
			{
				// Token: 0x17001986 RID: 6534
				// (get) Token: 0x0600726A RID: 29290 RVA: 0x0019FA22 File Offset: 0x0019DC22
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Taskbar.SizingBarBottom.normal == null)
						{
							VisualStyleElement.Taskbar.SizingBarBottom.normal = new VisualStyleElement(VisualStyleElement.Taskbar.className, VisualStyleElement.Taskbar.SizingBarBottom.part, 0);
						}
						return VisualStyleElement.Taskbar.SizingBarBottom.normal;
					}
				}

				// Token: 0x0400457A RID: 17786
				private static readonly int part = 5;

				// Token: 0x0400457B RID: 17787
				private static VisualStyleElement normal;
			}

			// Token: 0x0200090D RID: 2317
			public static class SizingBarRight
			{
				// Token: 0x17001987 RID: 6535
				// (get) Token: 0x0600726C RID: 29292 RVA: 0x0019FA4D File Offset: 0x0019DC4D
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Taskbar.SizingBarRight.normal == null)
						{
							VisualStyleElement.Taskbar.SizingBarRight.normal = new VisualStyleElement(VisualStyleElement.Taskbar.className, VisualStyleElement.Taskbar.SizingBarRight.part, 0);
						}
						return VisualStyleElement.Taskbar.SizingBarRight.normal;
					}
				}

				// Token: 0x0400457C RID: 17788
				private static readonly int part = 6;

				// Token: 0x0400457D RID: 17789
				private static VisualStyleElement normal;
			}

			// Token: 0x0200090E RID: 2318
			public static class SizingBarTop
			{
				// Token: 0x17001988 RID: 6536
				// (get) Token: 0x0600726E RID: 29294 RVA: 0x0019FA78 File Offset: 0x0019DC78
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Taskbar.SizingBarTop.normal == null)
						{
							VisualStyleElement.Taskbar.SizingBarTop.normal = new VisualStyleElement(VisualStyleElement.Taskbar.className, VisualStyleElement.Taskbar.SizingBarTop.part, 0);
						}
						return VisualStyleElement.Taskbar.SizingBarTop.normal;
					}
				}

				// Token: 0x0400457E RID: 17790
				private static readonly int part = 7;

				// Token: 0x0400457F RID: 17791
				private static VisualStyleElement normal;
			}

			// Token: 0x0200090F RID: 2319
			public static class SizingBarLeft
			{
				// Token: 0x17001989 RID: 6537
				// (get) Token: 0x06007270 RID: 29296 RVA: 0x0019FAA3 File Offset: 0x0019DCA3
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Taskbar.SizingBarLeft.normal == null)
						{
							VisualStyleElement.Taskbar.SizingBarLeft.normal = new VisualStyleElement(VisualStyleElement.Taskbar.className, VisualStyleElement.Taskbar.SizingBarLeft.part, 0);
						}
						return VisualStyleElement.Taskbar.SizingBarLeft.normal;
					}
				}

				// Token: 0x04004580 RID: 17792
				private static readonly int part = 8;

				// Token: 0x04004581 RID: 17793
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x0200081B RID: 2075
		public static class ToolBar
		{
			// Token: 0x0400425F RID: 16991
			private static readonly string className = "TOOLBAR";

			// Token: 0x02000910 RID: 2320
			internal static class Bar
			{
				// Token: 0x1700198A RID: 6538
				// (get) Token: 0x06007272 RID: 29298 RVA: 0x0019FACE File Offset: 0x0019DCCE
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolBar.Bar.normal == null)
						{
							VisualStyleElement.ToolBar.Bar.normal = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.Bar.part, 0);
						}
						return VisualStyleElement.ToolBar.Bar.normal;
					}
				}

				// Token: 0x04004582 RID: 17794
				private static readonly int part;

				// Token: 0x04004583 RID: 17795
				private static VisualStyleElement normal;
			}

			// Token: 0x02000911 RID: 2321
			public static class Button
			{
				// Token: 0x1700198B RID: 6539
				// (get) Token: 0x06007273 RID: 29299 RVA: 0x0019FAF1 File Offset: 0x0019DCF1
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolBar.Button.normal == null)
						{
							VisualStyleElement.ToolBar.Button.normal = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.Button.part, 1);
						}
						return VisualStyleElement.ToolBar.Button.normal;
					}
				}

				// Token: 0x1700198C RID: 6540
				// (get) Token: 0x06007274 RID: 29300 RVA: 0x0019FB14 File Offset: 0x0019DD14
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ToolBar.Button.hot == null)
						{
							VisualStyleElement.ToolBar.Button.hot = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.Button.part, 2);
						}
						return VisualStyleElement.ToolBar.Button.hot;
					}
				}

				// Token: 0x1700198D RID: 6541
				// (get) Token: 0x06007275 RID: 29301 RVA: 0x0019FB37 File Offset: 0x0019DD37
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ToolBar.Button.pressed == null)
						{
							VisualStyleElement.ToolBar.Button.pressed = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.Button.part, 3);
						}
						return VisualStyleElement.ToolBar.Button.pressed;
					}
				}

				// Token: 0x1700198E RID: 6542
				// (get) Token: 0x06007276 RID: 29302 RVA: 0x0019FB5A File Offset: 0x0019DD5A
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ToolBar.Button.disabled == null)
						{
							VisualStyleElement.ToolBar.Button.disabled = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.Button.part, 4);
						}
						return VisualStyleElement.ToolBar.Button.disabled;
					}
				}

				// Token: 0x1700198F RID: 6543
				// (get) Token: 0x06007277 RID: 29303 RVA: 0x0019FB7D File Offset: 0x0019DD7D
				public static VisualStyleElement Checked
				{
					get
					{
						if (VisualStyleElement.ToolBar.Button._checked == null)
						{
							VisualStyleElement.ToolBar.Button._checked = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.Button.part, 5);
						}
						return VisualStyleElement.ToolBar.Button._checked;
					}
				}

				// Token: 0x17001990 RID: 6544
				// (get) Token: 0x06007278 RID: 29304 RVA: 0x0019FBA0 File Offset: 0x0019DDA0
				public static VisualStyleElement HotChecked
				{
					get
					{
						if (VisualStyleElement.ToolBar.Button.hotchecked == null)
						{
							VisualStyleElement.ToolBar.Button.hotchecked = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.Button.part, 6);
						}
						return VisualStyleElement.ToolBar.Button.hotchecked;
					}
				}

				// Token: 0x04004584 RID: 17796
				private static readonly int part = 1;

				// Token: 0x04004585 RID: 17797
				private static VisualStyleElement normal;

				// Token: 0x04004586 RID: 17798
				private static VisualStyleElement hot;

				// Token: 0x04004587 RID: 17799
				private static VisualStyleElement pressed;

				// Token: 0x04004588 RID: 17800
				private static VisualStyleElement disabled;

				// Token: 0x04004589 RID: 17801
				private static VisualStyleElement _checked;

				// Token: 0x0400458A RID: 17802
				private static VisualStyleElement hotchecked;
			}

			// Token: 0x02000912 RID: 2322
			public static class DropDownButton
			{
				// Token: 0x17001991 RID: 6545
				// (get) Token: 0x0600727A RID: 29306 RVA: 0x0019FBCB File Offset: 0x0019DDCB
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolBar.DropDownButton.normal == null)
						{
							VisualStyleElement.ToolBar.DropDownButton.normal = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.DropDownButton.part, 1);
						}
						return VisualStyleElement.ToolBar.DropDownButton.normal;
					}
				}

				// Token: 0x17001992 RID: 6546
				// (get) Token: 0x0600727B RID: 29307 RVA: 0x0019FBEE File Offset: 0x0019DDEE
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ToolBar.DropDownButton.hot == null)
						{
							VisualStyleElement.ToolBar.DropDownButton.hot = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.DropDownButton.part, 2);
						}
						return VisualStyleElement.ToolBar.DropDownButton.hot;
					}
				}

				// Token: 0x17001993 RID: 6547
				// (get) Token: 0x0600727C RID: 29308 RVA: 0x0019FC11 File Offset: 0x0019DE11
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ToolBar.DropDownButton.pressed == null)
						{
							VisualStyleElement.ToolBar.DropDownButton.pressed = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.DropDownButton.part, 3);
						}
						return VisualStyleElement.ToolBar.DropDownButton.pressed;
					}
				}

				// Token: 0x17001994 RID: 6548
				// (get) Token: 0x0600727D RID: 29309 RVA: 0x0019FC34 File Offset: 0x0019DE34
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ToolBar.DropDownButton.disabled == null)
						{
							VisualStyleElement.ToolBar.DropDownButton.disabled = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.DropDownButton.part, 4);
						}
						return VisualStyleElement.ToolBar.DropDownButton.disabled;
					}
				}

				// Token: 0x17001995 RID: 6549
				// (get) Token: 0x0600727E RID: 29310 RVA: 0x0019FC57 File Offset: 0x0019DE57
				public static VisualStyleElement Checked
				{
					get
					{
						if (VisualStyleElement.ToolBar.DropDownButton._checked == null)
						{
							VisualStyleElement.ToolBar.DropDownButton._checked = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.DropDownButton.part, 5);
						}
						return VisualStyleElement.ToolBar.DropDownButton._checked;
					}
				}

				// Token: 0x17001996 RID: 6550
				// (get) Token: 0x0600727F RID: 29311 RVA: 0x0019FC7A File Offset: 0x0019DE7A
				public static VisualStyleElement HotChecked
				{
					get
					{
						if (VisualStyleElement.ToolBar.DropDownButton.hotchecked == null)
						{
							VisualStyleElement.ToolBar.DropDownButton.hotchecked = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.DropDownButton.part, 6);
						}
						return VisualStyleElement.ToolBar.DropDownButton.hotchecked;
					}
				}

				// Token: 0x0400458B RID: 17803
				private static readonly int part = 2;

				// Token: 0x0400458C RID: 17804
				private static VisualStyleElement normal;

				// Token: 0x0400458D RID: 17805
				private static VisualStyleElement hot;

				// Token: 0x0400458E RID: 17806
				private static VisualStyleElement pressed;

				// Token: 0x0400458F RID: 17807
				private static VisualStyleElement disabled;

				// Token: 0x04004590 RID: 17808
				private static VisualStyleElement _checked;

				// Token: 0x04004591 RID: 17809
				private static VisualStyleElement hotchecked;
			}

			// Token: 0x02000913 RID: 2323
			public static class SplitButton
			{
				// Token: 0x17001997 RID: 6551
				// (get) Token: 0x06007281 RID: 29313 RVA: 0x0019FCA5 File Offset: 0x0019DEA5
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButton.normal == null)
						{
							VisualStyleElement.ToolBar.SplitButton.normal = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButton.part, 1);
						}
						return VisualStyleElement.ToolBar.SplitButton.normal;
					}
				}

				// Token: 0x17001998 RID: 6552
				// (get) Token: 0x06007282 RID: 29314 RVA: 0x0019FCC8 File Offset: 0x0019DEC8
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButton.hot == null)
						{
							VisualStyleElement.ToolBar.SplitButton.hot = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButton.part, 2);
						}
						return VisualStyleElement.ToolBar.SplitButton.hot;
					}
				}

				// Token: 0x17001999 RID: 6553
				// (get) Token: 0x06007283 RID: 29315 RVA: 0x0019FCEB File Offset: 0x0019DEEB
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButton.pressed == null)
						{
							VisualStyleElement.ToolBar.SplitButton.pressed = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButton.part, 3);
						}
						return VisualStyleElement.ToolBar.SplitButton.pressed;
					}
				}

				// Token: 0x1700199A RID: 6554
				// (get) Token: 0x06007284 RID: 29316 RVA: 0x0019FD0E File Offset: 0x0019DF0E
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButton.disabled == null)
						{
							VisualStyleElement.ToolBar.SplitButton.disabled = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButton.part, 4);
						}
						return VisualStyleElement.ToolBar.SplitButton.disabled;
					}
				}

				// Token: 0x1700199B RID: 6555
				// (get) Token: 0x06007285 RID: 29317 RVA: 0x0019FD31 File Offset: 0x0019DF31
				public static VisualStyleElement Checked
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButton._checked == null)
						{
							VisualStyleElement.ToolBar.SplitButton._checked = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButton.part, 5);
						}
						return VisualStyleElement.ToolBar.SplitButton._checked;
					}
				}

				// Token: 0x1700199C RID: 6556
				// (get) Token: 0x06007286 RID: 29318 RVA: 0x0019FD54 File Offset: 0x0019DF54
				public static VisualStyleElement HotChecked
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButton.hotchecked == null)
						{
							VisualStyleElement.ToolBar.SplitButton.hotchecked = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButton.part, 6);
						}
						return VisualStyleElement.ToolBar.SplitButton.hotchecked;
					}
				}

				// Token: 0x04004592 RID: 17810
				private static readonly int part = 3;

				// Token: 0x04004593 RID: 17811
				private static VisualStyleElement normal;

				// Token: 0x04004594 RID: 17812
				private static VisualStyleElement hot;

				// Token: 0x04004595 RID: 17813
				private static VisualStyleElement pressed;

				// Token: 0x04004596 RID: 17814
				private static VisualStyleElement disabled;

				// Token: 0x04004597 RID: 17815
				private static VisualStyleElement _checked;

				// Token: 0x04004598 RID: 17816
				private static VisualStyleElement hotchecked;
			}

			// Token: 0x02000914 RID: 2324
			public static class SplitButtonDropDown
			{
				// Token: 0x1700199D RID: 6557
				// (get) Token: 0x06007288 RID: 29320 RVA: 0x0019FD7F File Offset: 0x0019DF7F
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButtonDropDown.normal == null)
						{
							VisualStyleElement.ToolBar.SplitButtonDropDown.normal = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButtonDropDown.part, 1);
						}
						return VisualStyleElement.ToolBar.SplitButtonDropDown.normal;
					}
				}

				// Token: 0x1700199E RID: 6558
				// (get) Token: 0x06007289 RID: 29321 RVA: 0x0019FDA2 File Offset: 0x0019DFA2
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButtonDropDown.hot == null)
						{
							VisualStyleElement.ToolBar.SplitButtonDropDown.hot = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButtonDropDown.part, 2);
						}
						return VisualStyleElement.ToolBar.SplitButtonDropDown.hot;
					}
				}

				// Token: 0x1700199F RID: 6559
				// (get) Token: 0x0600728A RID: 29322 RVA: 0x0019FDC5 File Offset: 0x0019DFC5
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButtonDropDown.pressed == null)
						{
							VisualStyleElement.ToolBar.SplitButtonDropDown.pressed = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButtonDropDown.part, 3);
						}
						return VisualStyleElement.ToolBar.SplitButtonDropDown.pressed;
					}
				}

				// Token: 0x170019A0 RID: 6560
				// (get) Token: 0x0600728B RID: 29323 RVA: 0x0019FDE8 File Offset: 0x0019DFE8
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButtonDropDown.disabled == null)
						{
							VisualStyleElement.ToolBar.SplitButtonDropDown.disabled = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButtonDropDown.part, 4);
						}
						return VisualStyleElement.ToolBar.SplitButtonDropDown.disabled;
					}
				}

				// Token: 0x170019A1 RID: 6561
				// (get) Token: 0x0600728C RID: 29324 RVA: 0x0019FE0B File Offset: 0x0019E00B
				public static VisualStyleElement Checked
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButtonDropDown._checked == null)
						{
							VisualStyleElement.ToolBar.SplitButtonDropDown._checked = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButtonDropDown.part, 5);
						}
						return VisualStyleElement.ToolBar.SplitButtonDropDown._checked;
					}
				}

				// Token: 0x170019A2 RID: 6562
				// (get) Token: 0x0600728D RID: 29325 RVA: 0x0019FE2E File Offset: 0x0019E02E
				public static VisualStyleElement HotChecked
				{
					get
					{
						if (VisualStyleElement.ToolBar.SplitButtonDropDown.hotchecked == null)
						{
							VisualStyleElement.ToolBar.SplitButtonDropDown.hotchecked = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SplitButtonDropDown.part, 6);
						}
						return VisualStyleElement.ToolBar.SplitButtonDropDown.hotchecked;
					}
				}

				// Token: 0x04004599 RID: 17817
				private static readonly int part = 4;

				// Token: 0x0400459A RID: 17818
				private static VisualStyleElement normal;

				// Token: 0x0400459B RID: 17819
				private static VisualStyleElement hot;

				// Token: 0x0400459C RID: 17820
				private static VisualStyleElement pressed;

				// Token: 0x0400459D RID: 17821
				private static VisualStyleElement disabled;

				// Token: 0x0400459E RID: 17822
				private static VisualStyleElement _checked;

				// Token: 0x0400459F RID: 17823
				private static VisualStyleElement hotchecked;
			}

			// Token: 0x02000915 RID: 2325
			public static class SeparatorHorizontal
			{
				// Token: 0x170019A3 RID: 6563
				// (get) Token: 0x0600728F RID: 29327 RVA: 0x0019FE59 File Offset: 0x0019E059
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolBar.SeparatorHorizontal.normal == null)
						{
							VisualStyleElement.ToolBar.SeparatorHorizontal.normal = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SeparatorHorizontal.part, 0);
						}
						return VisualStyleElement.ToolBar.SeparatorHorizontal.normal;
					}
				}

				// Token: 0x040045A0 RID: 17824
				private static readonly int part = 5;

				// Token: 0x040045A1 RID: 17825
				private static VisualStyleElement normal;
			}

			// Token: 0x02000916 RID: 2326
			public static class SeparatorVertical
			{
				// Token: 0x170019A4 RID: 6564
				// (get) Token: 0x06007291 RID: 29329 RVA: 0x0019FE84 File Offset: 0x0019E084
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolBar.SeparatorVertical.normal == null)
						{
							VisualStyleElement.ToolBar.SeparatorVertical.normal = new VisualStyleElement(VisualStyleElement.ToolBar.className, VisualStyleElement.ToolBar.SeparatorVertical.part, 0);
						}
						return VisualStyleElement.ToolBar.SeparatorVertical.normal;
					}
				}

				// Token: 0x040045A2 RID: 17826
				private static readonly int part = 6;

				// Token: 0x040045A3 RID: 17827
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x0200081C RID: 2076
		public static class ToolTip
		{
			// Token: 0x04004260 RID: 16992
			private static readonly string className = "TOOLTIP";

			// Token: 0x02000917 RID: 2327
			public static class Standard
			{
				// Token: 0x170019A5 RID: 6565
				// (get) Token: 0x06007293 RID: 29331 RVA: 0x0019FEAF File Offset: 0x0019E0AF
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolTip.Standard.normal == null)
						{
							VisualStyleElement.ToolTip.Standard.normal = new VisualStyleElement(VisualStyleElement.ToolTip.className, VisualStyleElement.ToolTip.Standard.part, 1);
						}
						return VisualStyleElement.ToolTip.Standard.normal;
					}
				}

				// Token: 0x170019A6 RID: 6566
				// (get) Token: 0x06007294 RID: 29332 RVA: 0x0019FED2 File Offset: 0x0019E0D2
				public static VisualStyleElement Link
				{
					get
					{
						if (VisualStyleElement.ToolTip.Standard.link == null)
						{
							VisualStyleElement.ToolTip.Standard.link = new VisualStyleElement(VisualStyleElement.ToolTip.className, VisualStyleElement.ToolTip.Standard.part, 2);
						}
						return VisualStyleElement.ToolTip.Standard.link;
					}
				}

				// Token: 0x040045A4 RID: 17828
				private static readonly int part = 1;

				// Token: 0x040045A5 RID: 17829
				private static VisualStyleElement normal;

				// Token: 0x040045A6 RID: 17830
				private static VisualStyleElement link;
			}

			// Token: 0x02000918 RID: 2328
			public static class StandardTitle
			{
				// Token: 0x170019A7 RID: 6567
				// (get) Token: 0x06007296 RID: 29334 RVA: 0x0019FEFD File Offset: 0x0019E0FD
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolTip.StandardTitle.normal == null)
						{
							VisualStyleElement.ToolTip.StandardTitle.normal = new VisualStyleElement(VisualStyleElement.ToolTip.className, VisualStyleElement.ToolTip.StandardTitle.part, 0);
						}
						return VisualStyleElement.ToolTip.StandardTitle.normal;
					}
				}

				// Token: 0x040045A7 RID: 17831
				private static readonly int part = 2;

				// Token: 0x040045A8 RID: 17832
				private static VisualStyleElement normal;
			}

			// Token: 0x02000919 RID: 2329
			public static class Balloon
			{
				// Token: 0x170019A8 RID: 6568
				// (get) Token: 0x06007298 RID: 29336 RVA: 0x0019FF28 File Offset: 0x0019E128
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolTip.Balloon.normal == null)
						{
							VisualStyleElement.ToolTip.Balloon.normal = new VisualStyleElement(VisualStyleElement.ToolTip.className, VisualStyleElement.ToolTip.Balloon.part, 1);
						}
						return VisualStyleElement.ToolTip.Balloon.normal;
					}
				}

				// Token: 0x170019A9 RID: 6569
				// (get) Token: 0x06007299 RID: 29337 RVA: 0x0019FF4B File Offset: 0x0019E14B
				public static VisualStyleElement Link
				{
					get
					{
						if (VisualStyleElement.ToolTip.Balloon.link == null)
						{
							VisualStyleElement.ToolTip.Balloon.link = new VisualStyleElement(VisualStyleElement.ToolTip.className, VisualStyleElement.ToolTip.Balloon.part, 2);
						}
						return VisualStyleElement.ToolTip.Balloon.link;
					}
				}

				// Token: 0x040045A9 RID: 17833
				private static readonly int part = 3;

				// Token: 0x040045AA RID: 17834
				private static VisualStyleElement normal;

				// Token: 0x040045AB RID: 17835
				private static VisualStyleElement link;
			}

			// Token: 0x0200091A RID: 2330
			public static class BalloonTitle
			{
				// Token: 0x170019AA RID: 6570
				// (get) Token: 0x0600729B RID: 29339 RVA: 0x0019FF76 File Offset: 0x0019E176
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolTip.BalloonTitle.normal == null)
						{
							VisualStyleElement.ToolTip.BalloonTitle.normal = new VisualStyleElement(VisualStyleElement.ToolTip.className, VisualStyleElement.ToolTip.BalloonTitle.part, 0);
						}
						return VisualStyleElement.ToolTip.BalloonTitle.normal;
					}
				}

				// Token: 0x040045AC RID: 17836
				private static readonly int part = 4;

				// Token: 0x040045AD RID: 17837
				private static VisualStyleElement normal;
			}

			// Token: 0x0200091B RID: 2331
			public static class Close
			{
				// Token: 0x170019AB RID: 6571
				// (get) Token: 0x0600729D RID: 29341 RVA: 0x0019FFA1 File Offset: 0x0019E1A1
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.ToolTip.Close.normal == null)
						{
							VisualStyleElement.ToolTip.Close.normal = new VisualStyleElement(VisualStyleElement.ToolTip.className, VisualStyleElement.ToolTip.Close.part, 1);
						}
						return VisualStyleElement.ToolTip.Close.normal;
					}
				}

				// Token: 0x170019AC RID: 6572
				// (get) Token: 0x0600729E RID: 29342 RVA: 0x0019FFC4 File Offset: 0x0019E1C4
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.ToolTip.Close.hot == null)
						{
							VisualStyleElement.ToolTip.Close.hot = new VisualStyleElement(VisualStyleElement.ToolTip.className, VisualStyleElement.ToolTip.Close.part, 2);
						}
						return VisualStyleElement.ToolTip.Close.hot;
					}
				}

				// Token: 0x170019AD RID: 6573
				// (get) Token: 0x0600729F RID: 29343 RVA: 0x0019FFE7 File Offset: 0x0019E1E7
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.ToolTip.Close.pressed == null)
						{
							VisualStyleElement.ToolTip.Close.pressed = new VisualStyleElement(VisualStyleElement.ToolTip.className, VisualStyleElement.ToolTip.Close.part, 3);
						}
						return VisualStyleElement.ToolTip.Close.pressed;
					}
				}

				// Token: 0x040045AE RID: 17838
				private static readonly int part = 5;

				// Token: 0x040045AF RID: 17839
				private static VisualStyleElement normal;

				// Token: 0x040045B0 RID: 17840
				private static VisualStyleElement hot;

				// Token: 0x040045B1 RID: 17841
				private static VisualStyleElement pressed;
			}
		}

		// Token: 0x0200081D RID: 2077
		public static class TrackBar
		{
			// Token: 0x04004261 RID: 16993
			private static readonly string className = "TRACKBAR";

			// Token: 0x0200091C RID: 2332
			public static class Track
			{
				// Token: 0x170019AE RID: 6574
				// (get) Token: 0x060072A1 RID: 29345 RVA: 0x001A0012 File Offset: 0x0019E212
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.Track.normal == null)
						{
							VisualStyleElement.TrackBar.Track.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.Track.part, 1);
						}
						return VisualStyleElement.TrackBar.Track.normal;
					}
				}

				// Token: 0x040045B2 RID: 17842
				private static readonly int part = 1;

				// Token: 0x040045B3 RID: 17843
				private static VisualStyleElement normal;
			}

			// Token: 0x0200091D RID: 2333
			public static class TrackVertical
			{
				// Token: 0x170019AF RID: 6575
				// (get) Token: 0x060072A3 RID: 29347 RVA: 0x001A003D File Offset: 0x0019E23D
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.TrackVertical.normal == null)
						{
							VisualStyleElement.TrackBar.TrackVertical.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.TrackVertical.part, 1);
						}
						return VisualStyleElement.TrackBar.TrackVertical.normal;
					}
				}

				// Token: 0x040045B4 RID: 17844
				private static readonly int part = 2;

				// Token: 0x040045B5 RID: 17845
				private static VisualStyleElement normal;
			}

			// Token: 0x0200091E RID: 2334
			public static class Thumb
			{
				// Token: 0x170019B0 RID: 6576
				// (get) Token: 0x060072A5 RID: 29349 RVA: 0x001A0068 File Offset: 0x0019E268
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.Thumb.normal == null)
						{
							VisualStyleElement.TrackBar.Thumb.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.Thumb.part, 1);
						}
						return VisualStyleElement.TrackBar.Thumb.normal;
					}
				}

				// Token: 0x170019B1 RID: 6577
				// (get) Token: 0x060072A6 RID: 29350 RVA: 0x001A008B File Offset: 0x0019E28B
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.TrackBar.Thumb.hot == null)
						{
							VisualStyleElement.TrackBar.Thumb.hot = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.Thumb.part, 2);
						}
						return VisualStyleElement.TrackBar.Thumb.hot;
					}
				}

				// Token: 0x170019B2 RID: 6578
				// (get) Token: 0x060072A7 RID: 29351 RVA: 0x001A00AE File Offset: 0x0019E2AE
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.TrackBar.Thumb.pressed == null)
						{
							VisualStyleElement.TrackBar.Thumb.pressed = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.Thumb.part, 3);
						}
						return VisualStyleElement.TrackBar.Thumb.pressed;
					}
				}

				// Token: 0x170019B3 RID: 6579
				// (get) Token: 0x060072A8 RID: 29352 RVA: 0x001A00D1 File Offset: 0x0019E2D1
				public static VisualStyleElement Focused
				{
					get
					{
						if (VisualStyleElement.TrackBar.Thumb.focused == null)
						{
							VisualStyleElement.TrackBar.Thumb.focused = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.Thumb.part, 4);
						}
						return VisualStyleElement.TrackBar.Thumb.focused;
					}
				}

				// Token: 0x170019B4 RID: 6580
				// (get) Token: 0x060072A9 RID: 29353 RVA: 0x001A00F4 File Offset: 0x0019E2F4
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.TrackBar.Thumb.disabled == null)
						{
							VisualStyleElement.TrackBar.Thumb.disabled = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.Thumb.part, 5);
						}
						return VisualStyleElement.TrackBar.Thumb.disabled;
					}
				}

				// Token: 0x040045B6 RID: 17846
				private static readonly int part = 3;

				// Token: 0x040045B7 RID: 17847
				private static VisualStyleElement normal;

				// Token: 0x040045B8 RID: 17848
				private static VisualStyleElement hot;

				// Token: 0x040045B9 RID: 17849
				private static VisualStyleElement pressed;

				// Token: 0x040045BA RID: 17850
				private static VisualStyleElement focused;

				// Token: 0x040045BB RID: 17851
				private static VisualStyleElement disabled;
			}

			// Token: 0x0200091F RID: 2335
			public static class ThumbBottom
			{
				// Token: 0x170019B5 RID: 6581
				// (get) Token: 0x060072AB RID: 29355 RVA: 0x001A011F File Offset: 0x0019E31F
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbBottom.normal == null)
						{
							VisualStyleElement.TrackBar.ThumbBottom.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbBottom.part, 1);
						}
						return VisualStyleElement.TrackBar.ThumbBottom.normal;
					}
				}

				// Token: 0x170019B6 RID: 6582
				// (get) Token: 0x060072AC RID: 29356 RVA: 0x001A0142 File Offset: 0x0019E342
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbBottom.hot == null)
						{
							VisualStyleElement.TrackBar.ThumbBottom.hot = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbBottom.part, 2);
						}
						return VisualStyleElement.TrackBar.ThumbBottom.hot;
					}
				}

				// Token: 0x170019B7 RID: 6583
				// (get) Token: 0x060072AD RID: 29357 RVA: 0x001A0165 File Offset: 0x0019E365
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbBottom.pressed == null)
						{
							VisualStyleElement.TrackBar.ThumbBottom.pressed = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbBottom.part, 3);
						}
						return VisualStyleElement.TrackBar.ThumbBottom.pressed;
					}
				}

				// Token: 0x170019B8 RID: 6584
				// (get) Token: 0x060072AE RID: 29358 RVA: 0x001A0188 File Offset: 0x0019E388
				public static VisualStyleElement Focused
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbBottom.focused == null)
						{
							VisualStyleElement.TrackBar.ThumbBottom.focused = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbBottom.part, 4);
						}
						return VisualStyleElement.TrackBar.ThumbBottom.focused;
					}
				}

				// Token: 0x170019B9 RID: 6585
				// (get) Token: 0x060072AF RID: 29359 RVA: 0x001A01AB File Offset: 0x0019E3AB
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbBottom.disabled == null)
						{
							VisualStyleElement.TrackBar.ThumbBottom.disabled = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbBottom.part, 5);
						}
						return VisualStyleElement.TrackBar.ThumbBottom.disabled;
					}
				}

				// Token: 0x040045BC RID: 17852
				private static readonly int part = 4;

				// Token: 0x040045BD RID: 17853
				private static VisualStyleElement normal;

				// Token: 0x040045BE RID: 17854
				private static VisualStyleElement hot;

				// Token: 0x040045BF RID: 17855
				private static VisualStyleElement pressed;

				// Token: 0x040045C0 RID: 17856
				private static VisualStyleElement focused;

				// Token: 0x040045C1 RID: 17857
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000920 RID: 2336
			public static class ThumbTop
			{
				// Token: 0x170019BA RID: 6586
				// (get) Token: 0x060072B1 RID: 29361 RVA: 0x001A01D6 File Offset: 0x0019E3D6
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbTop.normal == null)
						{
							VisualStyleElement.TrackBar.ThumbTop.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbTop.part, 1);
						}
						return VisualStyleElement.TrackBar.ThumbTop.normal;
					}
				}

				// Token: 0x170019BB RID: 6587
				// (get) Token: 0x060072B2 RID: 29362 RVA: 0x001A01F9 File Offset: 0x0019E3F9
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbTop.hot == null)
						{
							VisualStyleElement.TrackBar.ThumbTop.hot = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbTop.part, 2);
						}
						return VisualStyleElement.TrackBar.ThumbTop.hot;
					}
				}

				// Token: 0x170019BC RID: 6588
				// (get) Token: 0x060072B3 RID: 29363 RVA: 0x001A021C File Offset: 0x0019E41C
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbTop.pressed == null)
						{
							VisualStyleElement.TrackBar.ThumbTop.pressed = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbTop.part, 3);
						}
						return VisualStyleElement.TrackBar.ThumbTop.pressed;
					}
				}

				// Token: 0x170019BD RID: 6589
				// (get) Token: 0x060072B4 RID: 29364 RVA: 0x001A023F File Offset: 0x0019E43F
				public static VisualStyleElement Focused
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbTop.focused == null)
						{
							VisualStyleElement.TrackBar.ThumbTop.focused = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbTop.part, 4);
						}
						return VisualStyleElement.TrackBar.ThumbTop.focused;
					}
				}

				// Token: 0x170019BE RID: 6590
				// (get) Token: 0x060072B5 RID: 29365 RVA: 0x001A0262 File Offset: 0x0019E462
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbTop.disabled == null)
						{
							VisualStyleElement.TrackBar.ThumbTop.disabled = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbTop.part, 5);
						}
						return VisualStyleElement.TrackBar.ThumbTop.disabled;
					}
				}

				// Token: 0x040045C2 RID: 17858
				private static readonly int part = 5;

				// Token: 0x040045C3 RID: 17859
				private static VisualStyleElement normal;

				// Token: 0x040045C4 RID: 17860
				private static VisualStyleElement hot;

				// Token: 0x040045C5 RID: 17861
				private static VisualStyleElement pressed;

				// Token: 0x040045C6 RID: 17862
				private static VisualStyleElement focused;

				// Token: 0x040045C7 RID: 17863
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000921 RID: 2337
			public static class ThumbVertical
			{
				// Token: 0x170019BF RID: 6591
				// (get) Token: 0x060072B7 RID: 29367 RVA: 0x001A028D File Offset: 0x0019E48D
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbVertical.normal == null)
						{
							VisualStyleElement.TrackBar.ThumbVertical.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbVertical.part, 1);
						}
						return VisualStyleElement.TrackBar.ThumbVertical.normal;
					}
				}

				// Token: 0x170019C0 RID: 6592
				// (get) Token: 0x060072B8 RID: 29368 RVA: 0x001A02B0 File Offset: 0x0019E4B0
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbVertical.hot == null)
						{
							VisualStyleElement.TrackBar.ThumbVertical.hot = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbVertical.part, 2);
						}
						return VisualStyleElement.TrackBar.ThumbVertical.hot;
					}
				}

				// Token: 0x170019C1 RID: 6593
				// (get) Token: 0x060072B9 RID: 29369 RVA: 0x001A02D3 File Offset: 0x0019E4D3
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbVertical.pressed == null)
						{
							VisualStyleElement.TrackBar.ThumbVertical.pressed = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbVertical.part, 3);
						}
						return VisualStyleElement.TrackBar.ThumbVertical.pressed;
					}
				}

				// Token: 0x170019C2 RID: 6594
				// (get) Token: 0x060072BA RID: 29370 RVA: 0x001A02F6 File Offset: 0x0019E4F6
				public static VisualStyleElement Focused
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbVertical.focused == null)
						{
							VisualStyleElement.TrackBar.ThumbVertical.focused = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbVertical.part, 4);
						}
						return VisualStyleElement.TrackBar.ThumbVertical.focused;
					}
				}

				// Token: 0x170019C3 RID: 6595
				// (get) Token: 0x060072BB RID: 29371 RVA: 0x001A0319 File Offset: 0x0019E519
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbVertical.disabled == null)
						{
							VisualStyleElement.TrackBar.ThumbVertical.disabled = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbVertical.part, 5);
						}
						return VisualStyleElement.TrackBar.ThumbVertical.disabled;
					}
				}

				// Token: 0x040045C8 RID: 17864
				private static readonly int part = 6;

				// Token: 0x040045C9 RID: 17865
				private static VisualStyleElement normal;

				// Token: 0x040045CA RID: 17866
				private static VisualStyleElement hot;

				// Token: 0x040045CB RID: 17867
				private static VisualStyleElement pressed;

				// Token: 0x040045CC RID: 17868
				private static VisualStyleElement focused;

				// Token: 0x040045CD RID: 17869
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000922 RID: 2338
			public static class ThumbLeft
			{
				// Token: 0x170019C4 RID: 6596
				// (get) Token: 0x060072BD RID: 29373 RVA: 0x001A0344 File Offset: 0x0019E544
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbLeft.normal == null)
						{
							VisualStyleElement.TrackBar.ThumbLeft.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbLeft.part, 1);
						}
						return VisualStyleElement.TrackBar.ThumbLeft.normal;
					}
				}

				// Token: 0x170019C5 RID: 6597
				// (get) Token: 0x060072BE RID: 29374 RVA: 0x001A0367 File Offset: 0x0019E567
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbLeft.hot == null)
						{
							VisualStyleElement.TrackBar.ThumbLeft.hot = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbLeft.part, 2);
						}
						return VisualStyleElement.TrackBar.ThumbLeft.hot;
					}
				}

				// Token: 0x170019C6 RID: 6598
				// (get) Token: 0x060072BF RID: 29375 RVA: 0x001A038A File Offset: 0x0019E58A
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbLeft.pressed == null)
						{
							VisualStyleElement.TrackBar.ThumbLeft.pressed = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbLeft.part, 3);
						}
						return VisualStyleElement.TrackBar.ThumbLeft.pressed;
					}
				}

				// Token: 0x170019C7 RID: 6599
				// (get) Token: 0x060072C0 RID: 29376 RVA: 0x001A03AD File Offset: 0x0019E5AD
				public static VisualStyleElement Focused
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbLeft.focused == null)
						{
							VisualStyleElement.TrackBar.ThumbLeft.focused = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbLeft.part, 4);
						}
						return VisualStyleElement.TrackBar.ThumbLeft.focused;
					}
				}

				// Token: 0x170019C8 RID: 6600
				// (get) Token: 0x060072C1 RID: 29377 RVA: 0x001A03D0 File Offset: 0x0019E5D0
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbLeft.disabled == null)
						{
							VisualStyleElement.TrackBar.ThumbLeft.disabled = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbLeft.part, 5);
						}
						return VisualStyleElement.TrackBar.ThumbLeft.disabled;
					}
				}

				// Token: 0x040045CE RID: 17870
				private static readonly int part = 7;

				// Token: 0x040045CF RID: 17871
				private static VisualStyleElement normal;

				// Token: 0x040045D0 RID: 17872
				private static VisualStyleElement hot;

				// Token: 0x040045D1 RID: 17873
				private static VisualStyleElement pressed;

				// Token: 0x040045D2 RID: 17874
				private static VisualStyleElement focused;

				// Token: 0x040045D3 RID: 17875
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000923 RID: 2339
			public static class ThumbRight
			{
				// Token: 0x170019C9 RID: 6601
				// (get) Token: 0x060072C3 RID: 29379 RVA: 0x001A03FB File Offset: 0x0019E5FB
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbRight.normal == null)
						{
							VisualStyleElement.TrackBar.ThumbRight.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbRight.part, 1);
						}
						return VisualStyleElement.TrackBar.ThumbRight.normal;
					}
				}

				// Token: 0x170019CA RID: 6602
				// (get) Token: 0x060072C4 RID: 29380 RVA: 0x001A041E File Offset: 0x0019E61E
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbRight.hot == null)
						{
							VisualStyleElement.TrackBar.ThumbRight.hot = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbRight.part, 2);
						}
						return VisualStyleElement.TrackBar.ThumbRight.hot;
					}
				}

				// Token: 0x170019CB RID: 6603
				// (get) Token: 0x060072C5 RID: 29381 RVA: 0x001A0441 File Offset: 0x0019E641
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbRight.pressed == null)
						{
							VisualStyleElement.TrackBar.ThumbRight.pressed = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbRight.part, 3);
						}
						return VisualStyleElement.TrackBar.ThumbRight.pressed;
					}
				}

				// Token: 0x170019CC RID: 6604
				// (get) Token: 0x060072C6 RID: 29382 RVA: 0x001A0464 File Offset: 0x0019E664
				public static VisualStyleElement Focused
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbRight.focused == null)
						{
							VisualStyleElement.TrackBar.ThumbRight.focused = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbRight.part, 4);
						}
						return VisualStyleElement.TrackBar.ThumbRight.focused;
					}
				}

				// Token: 0x170019CD RID: 6605
				// (get) Token: 0x060072C7 RID: 29383 RVA: 0x001A0487 File Offset: 0x0019E687
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.TrackBar.ThumbRight.disabled == null)
						{
							VisualStyleElement.TrackBar.ThumbRight.disabled = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.ThumbRight.part, 5);
						}
						return VisualStyleElement.TrackBar.ThumbRight.disabled;
					}
				}

				// Token: 0x040045D4 RID: 17876
				private static readonly int part = 8;

				// Token: 0x040045D5 RID: 17877
				private static VisualStyleElement normal;

				// Token: 0x040045D6 RID: 17878
				private static VisualStyleElement hot;

				// Token: 0x040045D7 RID: 17879
				private static VisualStyleElement pressed;

				// Token: 0x040045D8 RID: 17880
				private static VisualStyleElement focused;

				// Token: 0x040045D9 RID: 17881
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000924 RID: 2340
			public static class Ticks
			{
				// Token: 0x170019CE RID: 6606
				// (get) Token: 0x060072C9 RID: 29385 RVA: 0x001A04B2 File Offset: 0x0019E6B2
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.Ticks.normal == null)
						{
							VisualStyleElement.TrackBar.Ticks.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.Ticks.part, 1);
						}
						return VisualStyleElement.TrackBar.Ticks.normal;
					}
				}

				// Token: 0x040045DA RID: 17882
				private static readonly int part = 9;

				// Token: 0x040045DB RID: 17883
				private static VisualStyleElement normal;
			}

			// Token: 0x02000925 RID: 2341
			public static class TicksVertical
			{
				// Token: 0x170019CF RID: 6607
				// (get) Token: 0x060072CB RID: 29387 RVA: 0x001A04DE File Offset: 0x0019E6DE
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrackBar.TicksVertical.normal == null)
						{
							VisualStyleElement.TrackBar.TicksVertical.normal = new VisualStyleElement(VisualStyleElement.TrackBar.className, VisualStyleElement.TrackBar.TicksVertical.part, 1);
						}
						return VisualStyleElement.TrackBar.TicksVertical.normal;
					}
				}

				// Token: 0x040045DC RID: 17884
				private static readonly int part = 10;

				// Token: 0x040045DD RID: 17885
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x0200081E RID: 2078
		public static class TreeView
		{
			// Token: 0x04004262 RID: 16994
			private static readonly string className = "TREEVIEW";

			// Token: 0x02000926 RID: 2342
			public static class Item
			{
				// Token: 0x170019D0 RID: 6608
				// (get) Token: 0x060072CD RID: 29389 RVA: 0x001A050A File Offset: 0x0019E70A
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TreeView.Item.normal == null)
						{
							VisualStyleElement.TreeView.Item.normal = new VisualStyleElement(VisualStyleElement.TreeView.className, VisualStyleElement.TreeView.Item.part, 1);
						}
						return VisualStyleElement.TreeView.Item.normal;
					}
				}

				// Token: 0x170019D1 RID: 6609
				// (get) Token: 0x060072CE RID: 29390 RVA: 0x001A052D File Offset: 0x0019E72D
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.TreeView.Item.hot == null)
						{
							VisualStyleElement.TreeView.Item.hot = new VisualStyleElement(VisualStyleElement.TreeView.className, VisualStyleElement.TreeView.Item.part, 2);
						}
						return VisualStyleElement.TreeView.Item.hot;
					}
				}

				// Token: 0x170019D2 RID: 6610
				// (get) Token: 0x060072CF RID: 29391 RVA: 0x001A0550 File Offset: 0x0019E750
				public static VisualStyleElement Selected
				{
					get
					{
						if (VisualStyleElement.TreeView.Item.selected == null)
						{
							VisualStyleElement.TreeView.Item.selected = new VisualStyleElement(VisualStyleElement.TreeView.className, VisualStyleElement.TreeView.Item.part, 3);
						}
						return VisualStyleElement.TreeView.Item.selected;
					}
				}

				// Token: 0x170019D3 RID: 6611
				// (get) Token: 0x060072D0 RID: 29392 RVA: 0x001A0573 File Offset: 0x0019E773
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.TreeView.Item.disabled == null)
						{
							VisualStyleElement.TreeView.Item.disabled = new VisualStyleElement(VisualStyleElement.TreeView.className, VisualStyleElement.TreeView.Item.part, 4);
						}
						return VisualStyleElement.TreeView.Item.disabled;
					}
				}

				// Token: 0x170019D4 RID: 6612
				// (get) Token: 0x060072D1 RID: 29393 RVA: 0x001A0596 File Offset: 0x0019E796
				public static VisualStyleElement SelectedNotFocus
				{
					get
					{
						if (VisualStyleElement.TreeView.Item.selectednotfocus == null)
						{
							VisualStyleElement.TreeView.Item.selectednotfocus = new VisualStyleElement(VisualStyleElement.TreeView.className, VisualStyleElement.TreeView.Item.part, 5);
						}
						return VisualStyleElement.TreeView.Item.selectednotfocus;
					}
				}

				// Token: 0x040045DE RID: 17886
				private static readonly int part = 1;

				// Token: 0x040045DF RID: 17887
				private static VisualStyleElement normal;

				// Token: 0x040045E0 RID: 17888
				private static VisualStyleElement hot;

				// Token: 0x040045E1 RID: 17889
				private static VisualStyleElement selected;

				// Token: 0x040045E2 RID: 17890
				private static VisualStyleElement disabled;

				// Token: 0x040045E3 RID: 17891
				private static VisualStyleElement selectednotfocus;
			}

			// Token: 0x02000927 RID: 2343
			public static class Glyph
			{
				// Token: 0x170019D5 RID: 6613
				// (get) Token: 0x060072D3 RID: 29395 RVA: 0x001A05C1 File Offset: 0x0019E7C1
				public static VisualStyleElement Closed
				{
					get
					{
						if (VisualStyleElement.TreeView.Glyph.closed == null)
						{
							VisualStyleElement.TreeView.Glyph.closed = new VisualStyleElement(VisualStyleElement.TreeView.className, VisualStyleElement.TreeView.Glyph.part, 1);
						}
						return VisualStyleElement.TreeView.Glyph.closed;
					}
				}

				// Token: 0x170019D6 RID: 6614
				// (get) Token: 0x060072D4 RID: 29396 RVA: 0x001A05E4 File Offset: 0x0019E7E4
				public static VisualStyleElement Opened
				{
					get
					{
						if (VisualStyleElement.TreeView.Glyph.opened == null)
						{
							VisualStyleElement.TreeView.Glyph.opened = new VisualStyleElement(VisualStyleElement.TreeView.className, VisualStyleElement.TreeView.Glyph.part, 2);
						}
						return VisualStyleElement.TreeView.Glyph.opened;
					}
				}

				// Token: 0x040045E4 RID: 17892
				private static readonly int part = 2;

				// Token: 0x040045E5 RID: 17893
				private static VisualStyleElement closed;

				// Token: 0x040045E6 RID: 17894
				private static VisualStyleElement opened;
			}

			// Token: 0x02000928 RID: 2344
			public static class Branch
			{
				// Token: 0x170019D7 RID: 6615
				// (get) Token: 0x060072D6 RID: 29398 RVA: 0x001A060F File Offset: 0x0019E80F
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TreeView.Branch.normal == null)
						{
							VisualStyleElement.TreeView.Branch.normal = new VisualStyleElement(VisualStyleElement.TreeView.className, VisualStyleElement.TreeView.Branch.part, 0);
						}
						return VisualStyleElement.TreeView.Branch.normal;
					}
				}

				// Token: 0x040045E7 RID: 17895
				private static readonly int part = 3;

				// Token: 0x040045E8 RID: 17896
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x0200081F RID: 2079
		internal static class ExplorerTreeView
		{
			// Token: 0x04004263 RID: 16995
			private static readonly string className = "Explorer::TreeView";

			// Token: 0x02000929 RID: 2345
			public static class Glyph
			{
				// Token: 0x170019D8 RID: 6616
				// (get) Token: 0x060072D8 RID: 29400 RVA: 0x001A063A File Offset: 0x0019E83A
				public static VisualStyleElement Closed
				{
					get
					{
						if (VisualStyleElement.ExplorerTreeView.Glyph.closed == null)
						{
							VisualStyleElement.ExplorerTreeView.Glyph.closed = new VisualStyleElement(VisualStyleElement.ExplorerTreeView.className, VisualStyleElement.ExplorerTreeView.Glyph.part, 1);
						}
						return VisualStyleElement.ExplorerTreeView.Glyph.closed;
					}
				}

				// Token: 0x170019D9 RID: 6617
				// (get) Token: 0x060072D9 RID: 29401 RVA: 0x001A065D File Offset: 0x0019E85D
				public static VisualStyleElement Opened
				{
					get
					{
						if (VisualStyleElement.ExplorerTreeView.Glyph.opened == null)
						{
							VisualStyleElement.ExplorerTreeView.Glyph.opened = new VisualStyleElement(VisualStyleElement.ExplorerTreeView.className, VisualStyleElement.ExplorerTreeView.Glyph.part, 2);
						}
						return VisualStyleElement.ExplorerTreeView.Glyph.opened;
					}
				}

				// Token: 0x040045E9 RID: 17897
				private static readonly int part = 2;

				// Token: 0x040045EA RID: 17898
				private static VisualStyleElement closed;

				// Token: 0x040045EB RID: 17899
				private static VisualStyleElement opened;
			}
		}

		// Token: 0x02000820 RID: 2080
		public static class TextBox
		{
			// Token: 0x04004264 RID: 16996
			private static readonly string className = "EDIT";

			// Token: 0x0200092A RID: 2346
			public static class TextEdit
			{
				// Token: 0x170019DA RID: 6618
				// (get) Token: 0x060072DB RID: 29403 RVA: 0x001A0688 File Offset: 0x0019E888
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TextBox.TextEdit.normal == null)
						{
							VisualStyleElement.TextBox.TextEdit.normal = new VisualStyleElement(VisualStyleElement.TextBox.className, VisualStyleElement.TextBox.TextEdit.part, 1);
						}
						return VisualStyleElement.TextBox.TextEdit.normal;
					}
				}

				// Token: 0x170019DB RID: 6619
				// (get) Token: 0x060072DC RID: 29404 RVA: 0x001A06AB File Offset: 0x0019E8AB
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.TextBox.TextEdit.hot == null)
						{
							VisualStyleElement.TextBox.TextEdit.hot = new VisualStyleElement(VisualStyleElement.TextBox.className, VisualStyleElement.TextBox.TextEdit.part, 2);
						}
						return VisualStyleElement.TextBox.TextEdit.hot;
					}
				}

				// Token: 0x170019DC RID: 6620
				// (get) Token: 0x060072DD RID: 29405 RVA: 0x001A06CE File Offset: 0x0019E8CE
				public static VisualStyleElement Selected
				{
					get
					{
						if (VisualStyleElement.TextBox.TextEdit.selected == null)
						{
							VisualStyleElement.TextBox.TextEdit.selected = new VisualStyleElement(VisualStyleElement.TextBox.className, VisualStyleElement.TextBox.TextEdit.part, 3);
						}
						return VisualStyleElement.TextBox.TextEdit.selected;
					}
				}

				// Token: 0x170019DD RID: 6621
				// (get) Token: 0x060072DE RID: 29406 RVA: 0x001A06F1 File Offset: 0x0019E8F1
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.TextBox.TextEdit.disabled == null)
						{
							VisualStyleElement.TextBox.TextEdit.disabled = new VisualStyleElement(VisualStyleElement.TextBox.className, VisualStyleElement.TextBox.TextEdit.part, 4);
						}
						return VisualStyleElement.TextBox.TextEdit.disabled;
					}
				}

				// Token: 0x170019DE RID: 6622
				// (get) Token: 0x060072DF RID: 29407 RVA: 0x001A0714 File Offset: 0x0019E914
				public static VisualStyleElement Focused
				{
					get
					{
						if (VisualStyleElement.TextBox.TextEdit.focused == null)
						{
							VisualStyleElement.TextBox.TextEdit.focused = new VisualStyleElement(VisualStyleElement.TextBox.className, VisualStyleElement.TextBox.TextEdit.part, 5);
						}
						return VisualStyleElement.TextBox.TextEdit.focused;
					}
				}

				// Token: 0x170019DF RID: 6623
				// (get) Token: 0x060072E0 RID: 29408 RVA: 0x001A0737 File Offset: 0x0019E937
				public static VisualStyleElement ReadOnly
				{
					get
					{
						if (VisualStyleElement.TextBox.TextEdit._readonly == null)
						{
							VisualStyleElement.TextBox.TextEdit._readonly = new VisualStyleElement(VisualStyleElement.TextBox.className, VisualStyleElement.TextBox.TextEdit.part, 6);
						}
						return VisualStyleElement.TextBox.TextEdit._readonly;
					}
				}

				// Token: 0x170019E0 RID: 6624
				// (get) Token: 0x060072E1 RID: 29409 RVA: 0x001A075A File Offset: 0x0019E95A
				public static VisualStyleElement Assist
				{
					get
					{
						if (VisualStyleElement.TextBox.TextEdit.assist == null)
						{
							VisualStyleElement.TextBox.TextEdit.assist = new VisualStyleElement(VisualStyleElement.TextBox.className, VisualStyleElement.TextBox.TextEdit.part, 7);
						}
						return VisualStyleElement.TextBox.TextEdit.assist;
					}
				}

				// Token: 0x040045EC RID: 17900
				private static readonly int part = 1;

				// Token: 0x040045ED RID: 17901
				private static VisualStyleElement normal;

				// Token: 0x040045EE RID: 17902
				private static VisualStyleElement hot;

				// Token: 0x040045EF RID: 17903
				private static VisualStyleElement selected;

				// Token: 0x040045F0 RID: 17904
				private static VisualStyleElement disabled;

				// Token: 0x040045F1 RID: 17905
				private static VisualStyleElement focused;

				// Token: 0x040045F2 RID: 17906
				private static VisualStyleElement _readonly;

				// Token: 0x040045F3 RID: 17907
				private static VisualStyleElement assist;
			}

			// Token: 0x0200092B RID: 2347
			public static class Caret
			{
				// Token: 0x170019E1 RID: 6625
				// (get) Token: 0x060072E3 RID: 29411 RVA: 0x001A0785 File Offset: 0x0019E985
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TextBox.Caret.normal == null)
						{
							VisualStyleElement.TextBox.Caret.normal = new VisualStyleElement(VisualStyleElement.TextBox.className, VisualStyleElement.TextBox.Caret.part, 0);
						}
						return VisualStyleElement.TextBox.Caret.normal;
					}
				}

				// Token: 0x040045F4 RID: 17908
				private static readonly int part = 2;

				// Token: 0x040045F5 RID: 17909
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000821 RID: 2081
		public static class TrayNotify
		{
			// Token: 0x04004265 RID: 16997
			private static readonly string className = "TRAYNOTIFY";

			// Token: 0x0200092C RID: 2348
			public static class Background
			{
				// Token: 0x170019E2 RID: 6626
				// (get) Token: 0x060072E5 RID: 29413 RVA: 0x001A07B0 File Offset: 0x0019E9B0
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrayNotify.Background.normal == null)
						{
							VisualStyleElement.TrayNotify.Background.normal = new VisualStyleElement(VisualStyleElement.TrayNotify.className, VisualStyleElement.TrayNotify.Background.part, 0);
						}
						return VisualStyleElement.TrayNotify.Background.normal;
					}
				}

				// Token: 0x040045F6 RID: 17910
				private static readonly int part = 1;

				// Token: 0x040045F7 RID: 17911
				private static VisualStyleElement normal;
			}

			// Token: 0x0200092D RID: 2349
			public static class AnimateBackground
			{
				// Token: 0x170019E3 RID: 6627
				// (get) Token: 0x060072E7 RID: 29415 RVA: 0x001A07DB File Offset: 0x0019E9DB
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.TrayNotify.AnimateBackground.normal == null)
						{
							VisualStyleElement.TrayNotify.AnimateBackground.normal = new VisualStyleElement(VisualStyleElement.TrayNotify.className, VisualStyleElement.TrayNotify.AnimateBackground.part, 0);
						}
						return VisualStyleElement.TrayNotify.AnimateBackground.normal;
					}
				}

				// Token: 0x040045F8 RID: 17912
				private static readonly int part = 2;

				// Token: 0x040045F9 RID: 17913
				private static VisualStyleElement normal;
			}
		}

		// Token: 0x02000822 RID: 2082
		public static class Window
		{
			// Token: 0x04004266 RID: 16998
			private static readonly string className = "WINDOW";

			// Token: 0x0200092E RID: 2350
			public static class Caption
			{
				// Token: 0x170019E4 RID: 6628
				// (get) Token: 0x060072E9 RID: 29417 RVA: 0x001A0806 File Offset: 0x0019EA06
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.Caption.active == null)
						{
							VisualStyleElement.Window.Caption.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.Caption.part, 1);
						}
						return VisualStyleElement.Window.Caption.active;
					}
				}

				// Token: 0x170019E5 RID: 6629
				// (get) Token: 0x060072EA RID: 29418 RVA: 0x001A0829 File Offset: 0x0019EA29
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.Caption.inactive == null)
						{
							VisualStyleElement.Window.Caption.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.Caption.part, 2);
						}
						return VisualStyleElement.Window.Caption.inactive;
					}
				}

				// Token: 0x170019E6 RID: 6630
				// (get) Token: 0x060072EB RID: 29419 RVA: 0x001A084C File Offset: 0x0019EA4C
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.Caption.disabled == null)
						{
							VisualStyleElement.Window.Caption.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.Caption.part, 3);
						}
						return VisualStyleElement.Window.Caption.disabled;
					}
				}

				// Token: 0x040045FA RID: 17914
				private static readonly int part = 1;

				// Token: 0x040045FB RID: 17915
				private static VisualStyleElement active;

				// Token: 0x040045FC RID: 17916
				private static VisualStyleElement inactive;

				// Token: 0x040045FD RID: 17917
				private static VisualStyleElement disabled;
			}

			// Token: 0x0200092F RID: 2351
			public static class SmallCaption
			{
				// Token: 0x170019E7 RID: 6631
				// (get) Token: 0x060072ED RID: 29421 RVA: 0x001A0877 File Offset: 0x0019EA77
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.SmallCaption.active == null)
						{
							VisualStyleElement.Window.SmallCaption.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallCaption.part, 1);
						}
						return VisualStyleElement.Window.SmallCaption.active;
					}
				}

				// Token: 0x170019E8 RID: 6632
				// (get) Token: 0x060072EE RID: 29422 RVA: 0x001A089A File Offset: 0x0019EA9A
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.SmallCaption.inactive == null)
						{
							VisualStyleElement.Window.SmallCaption.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallCaption.part, 2);
						}
						return VisualStyleElement.Window.SmallCaption.inactive;
					}
				}

				// Token: 0x170019E9 RID: 6633
				// (get) Token: 0x060072EF RID: 29423 RVA: 0x001A08BD File Offset: 0x0019EABD
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.SmallCaption.disabled == null)
						{
							VisualStyleElement.Window.SmallCaption.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallCaption.part, 3);
						}
						return VisualStyleElement.Window.SmallCaption.disabled;
					}
				}

				// Token: 0x040045FE RID: 17918
				private static readonly int part = 2;

				// Token: 0x040045FF RID: 17919
				private static VisualStyleElement active;

				// Token: 0x04004600 RID: 17920
				private static VisualStyleElement inactive;

				// Token: 0x04004601 RID: 17921
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000930 RID: 2352
			public static class MinCaption
			{
				// Token: 0x170019EA RID: 6634
				// (get) Token: 0x060072F1 RID: 29425 RVA: 0x001A08E8 File Offset: 0x0019EAE8
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.MinCaption.active == null)
						{
							VisualStyleElement.Window.MinCaption.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MinCaption.part, 1);
						}
						return VisualStyleElement.Window.MinCaption.active;
					}
				}

				// Token: 0x170019EB RID: 6635
				// (get) Token: 0x060072F2 RID: 29426 RVA: 0x001A090B File Offset: 0x0019EB0B
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.MinCaption.inactive == null)
						{
							VisualStyleElement.Window.MinCaption.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MinCaption.part, 2);
						}
						return VisualStyleElement.Window.MinCaption.inactive;
					}
				}

				// Token: 0x170019EC RID: 6636
				// (get) Token: 0x060072F3 RID: 29427 RVA: 0x001A092E File Offset: 0x0019EB2E
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.MinCaption.disabled == null)
						{
							VisualStyleElement.Window.MinCaption.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MinCaption.part, 3);
						}
						return VisualStyleElement.Window.MinCaption.disabled;
					}
				}

				// Token: 0x04004602 RID: 17922
				private static readonly int part = 3;

				// Token: 0x04004603 RID: 17923
				private static VisualStyleElement active;

				// Token: 0x04004604 RID: 17924
				private static VisualStyleElement inactive;

				// Token: 0x04004605 RID: 17925
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000931 RID: 2353
			public static class SmallMinCaption
			{
				// Token: 0x170019ED RID: 6637
				// (get) Token: 0x060072F5 RID: 29429 RVA: 0x001A0959 File Offset: 0x0019EB59
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.SmallMinCaption.active == null)
						{
							VisualStyleElement.Window.SmallMinCaption.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallMinCaption.part, 1);
						}
						return VisualStyleElement.Window.SmallMinCaption.active;
					}
				}

				// Token: 0x170019EE RID: 6638
				// (get) Token: 0x060072F6 RID: 29430 RVA: 0x001A097C File Offset: 0x0019EB7C
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.SmallMinCaption.inactive == null)
						{
							VisualStyleElement.Window.SmallMinCaption.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallMinCaption.part, 2);
						}
						return VisualStyleElement.Window.SmallMinCaption.inactive;
					}
				}

				// Token: 0x170019EF RID: 6639
				// (get) Token: 0x060072F7 RID: 29431 RVA: 0x001A099F File Offset: 0x0019EB9F
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.SmallMinCaption.disabled == null)
						{
							VisualStyleElement.Window.SmallMinCaption.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallMinCaption.part, 3);
						}
						return VisualStyleElement.Window.SmallMinCaption.disabled;
					}
				}

				// Token: 0x04004606 RID: 17926
				private static readonly int part = 4;

				// Token: 0x04004607 RID: 17927
				private static VisualStyleElement active;

				// Token: 0x04004608 RID: 17928
				private static VisualStyleElement inactive;

				// Token: 0x04004609 RID: 17929
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000932 RID: 2354
			public static class MaxCaption
			{
				// Token: 0x170019F0 RID: 6640
				// (get) Token: 0x060072F9 RID: 29433 RVA: 0x001A09CA File Offset: 0x0019EBCA
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.MaxCaption.active == null)
						{
							VisualStyleElement.Window.MaxCaption.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MaxCaption.part, 1);
						}
						return VisualStyleElement.Window.MaxCaption.active;
					}
				}

				// Token: 0x170019F1 RID: 6641
				// (get) Token: 0x060072FA RID: 29434 RVA: 0x001A09ED File Offset: 0x0019EBED
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.MaxCaption.inactive == null)
						{
							VisualStyleElement.Window.MaxCaption.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MaxCaption.part, 2);
						}
						return VisualStyleElement.Window.MaxCaption.inactive;
					}
				}

				// Token: 0x170019F2 RID: 6642
				// (get) Token: 0x060072FB RID: 29435 RVA: 0x001A0A10 File Offset: 0x0019EC10
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.MaxCaption.disabled == null)
						{
							VisualStyleElement.Window.MaxCaption.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MaxCaption.part, 3);
						}
						return VisualStyleElement.Window.MaxCaption.disabled;
					}
				}

				// Token: 0x0400460A RID: 17930
				private static readonly int part = 5;

				// Token: 0x0400460B RID: 17931
				private static VisualStyleElement active;

				// Token: 0x0400460C RID: 17932
				private static VisualStyleElement inactive;

				// Token: 0x0400460D RID: 17933
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000933 RID: 2355
			public static class SmallMaxCaption
			{
				// Token: 0x170019F3 RID: 6643
				// (get) Token: 0x060072FD RID: 29437 RVA: 0x001A0A3B File Offset: 0x0019EC3B
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.SmallMaxCaption.active == null)
						{
							VisualStyleElement.Window.SmallMaxCaption.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallMaxCaption.part, 1);
						}
						return VisualStyleElement.Window.SmallMaxCaption.active;
					}
				}

				// Token: 0x170019F4 RID: 6644
				// (get) Token: 0x060072FE RID: 29438 RVA: 0x001A0A5E File Offset: 0x0019EC5E
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.SmallMaxCaption.inactive == null)
						{
							VisualStyleElement.Window.SmallMaxCaption.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallMaxCaption.part, 2);
						}
						return VisualStyleElement.Window.SmallMaxCaption.inactive;
					}
				}

				// Token: 0x170019F5 RID: 6645
				// (get) Token: 0x060072FF RID: 29439 RVA: 0x001A0A81 File Offset: 0x0019EC81
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.SmallMaxCaption.disabled == null)
						{
							VisualStyleElement.Window.SmallMaxCaption.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallMaxCaption.part, 3);
						}
						return VisualStyleElement.Window.SmallMaxCaption.disabled;
					}
				}

				// Token: 0x0400460E RID: 17934
				private static readonly int part = 6;

				// Token: 0x0400460F RID: 17935
				private static VisualStyleElement active;

				// Token: 0x04004610 RID: 17936
				private static VisualStyleElement inactive;

				// Token: 0x04004611 RID: 17937
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000934 RID: 2356
			public static class FrameLeft
			{
				// Token: 0x170019F6 RID: 6646
				// (get) Token: 0x06007301 RID: 29441 RVA: 0x001A0AAC File Offset: 0x0019ECAC
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.FrameLeft.active == null)
						{
							VisualStyleElement.Window.FrameLeft.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.FrameLeft.part, 1);
						}
						return VisualStyleElement.Window.FrameLeft.active;
					}
				}

				// Token: 0x170019F7 RID: 6647
				// (get) Token: 0x06007302 RID: 29442 RVA: 0x001A0ACF File Offset: 0x0019ECCF
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.FrameLeft.inactive == null)
						{
							VisualStyleElement.Window.FrameLeft.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.FrameLeft.part, 2);
						}
						return VisualStyleElement.Window.FrameLeft.inactive;
					}
				}

				// Token: 0x04004612 RID: 17938
				private static readonly int part = 7;

				// Token: 0x04004613 RID: 17939
				private static VisualStyleElement active;

				// Token: 0x04004614 RID: 17940
				private static VisualStyleElement inactive;
			}

			// Token: 0x02000935 RID: 2357
			public static class FrameRight
			{
				// Token: 0x170019F8 RID: 6648
				// (get) Token: 0x06007304 RID: 29444 RVA: 0x001A0AFA File Offset: 0x0019ECFA
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.FrameRight.active == null)
						{
							VisualStyleElement.Window.FrameRight.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.FrameRight.part, 1);
						}
						return VisualStyleElement.Window.FrameRight.active;
					}
				}

				// Token: 0x170019F9 RID: 6649
				// (get) Token: 0x06007305 RID: 29445 RVA: 0x001A0B1D File Offset: 0x0019ED1D
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.FrameRight.inactive == null)
						{
							VisualStyleElement.Window.FrameRight.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.FrameRight.part, 2);
						}
						return VisualStyleElement.Window.FrameRight.inactive;
					}
				}

				// Token: 0x04004615 RID: 17941
				private static readonly int part = 8;

				// Token: 0x04004616 RID: 17942
				private static VisualStyleElement active;

				// Token: 0x04004617 RID: 17943
				private static VisualStyleElement inactive;
			}

			// Token: 0x02000936 RID: 2358
			public static class FrameBottom
			{
				// Token: 0x170019FA RID: 6650
				// (get) Token: 0x06007307 RID: 29447 RVA: 0x001A0B48 File Offset: 0x0019ED48
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.FrameBottom.active == null)
						{
							VisualStyleElement.Window.FrameBottom.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.FrameBottom.part, 1);
						}
						return VisualStyleElement.Window.FrameBottom.active;
					}
				}

				// Token: 0x170019FB RID: 6651
				// (get) Token: 0x06007308 RID: 29448 RVA: 0x001A0B6B File Offset: 0x0019ED6B
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.FrameBottom.inactive == null)
						{
							VisualStyleElement.Window.FrameBottom.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.FrameBottom.part, 2);
						}
						return VisualStyleElement.Window.FrameBottom.inactive;
					}
				}

				// Token: 0x04004618 RID: 17944
				private static readonly int part = 9;

				// Token: 0x04004619 RID: 17945
				private static VisualStyleElement active;

				// Token: 0x0400461A RID: 17946
				private static VisualStyleElement inactive;
			}

			// Token: 0x02000937 RID: 2359
			public static class SmallFrameLeft
			{
				// Token: 0x170019FC RID: 6652
				// (get) Token: 0x0600730A RID: 29450 RVA: 0x001A0B97 File Offset: 0x0019ED97
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.SmallFrameLeft.active == null)
						{
							VisualStyleElement.Window.SmallFrameLeft.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallFrameLeft.part, 1);
						}
						return VisualStyleElement.Window.SmallFrameLeft.active;
					}
				}

				// Token: 0x170019FD RID: 6653
				// (get) Token: 0x0600730B RID: 29451 RVA: 0x001A0BBA File Offset: 0x0019EDBA
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.SmallFrameLeft.inactive == null)
						{
							VisualStyleElement.Window.SmallFrameLeft.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallFrameLeft.part, 2);
						}
						return VisualStyleElement.Window.SmallFrameLeft.inactive;
					}
				}

				// Token: 0x0400461B RID: 17947
				private static readonly int part = 10;

				// Token: 0x0400461C RID: 17948
				private static VisualStyleElement active;

				// Token: 0x0400461D RID: 17949
				private static VisualStyleElement inactive;
			}

			// Token: 0x02000938 RID: 2360
			public static class SmallFrameRight
			{
				// Token: 0x170019FE RID: 6654
				// (get) Token: 0x0600730D RID: 29453 RVA: 0x001A0BE6 File Offset: 0x0019EDE6
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.SmallFrameRight.active == null)
						{
							VisualStyleElement.Window.SmallFrameRight.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallFrameRight.part, 1);
						}
						return VisualStyleElement.Window.SmallFrameRight.active;
					}
				}

				// Token: 0x170019FF RID: 6655
				// (get) Token: 0x0600730E RID: 29454 RVA: 0x001A0C09 File Offset: 0x0019EE09
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.SmallFrameRight.inactive == null)
						{
							VisualStyleElement.Window.SmallFrameRight.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallFrameRight.part, 2);
						}
						return VisualStyleElement.Window.SmallFrameRight.inactive;
					}
				}

				// Token: 0x0400461E RID: 17950
				private static readonly int part = 11;

				// Token: 0x0400461F RID: 17951
				private static VisualStyleElement active;

				// Token: 0x04004620 RID: 17952
				private static VisualStyleElement inactive;
			}

			// Token: 0x02000939 RID: 2361
			public static class SmallFrameBottom
			{
				// Token: 0x17001A00 RID: 6656
				// (get) Token: 0x06007310 RID: 29456 RVA: 0x001A0C35 File Offset: 0x0019EE35
				public static VisualStyleElement Active
				{
					get
					{
						if (VisualStyleElement.Window.SmallFrameBottom.active == null)
						{
							VisualStyleElement.Window.SmallFrameBottom.active = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallFrameBottom.part, 1);
						}
						return VisualStyleElement.Window.SmallFrameBottom.active;
					}
				}

				// Token: 0x17001A01 RID: 6657
				// (get) Token: 0x06007311 RID: 29457 RVA: 0x001A0C58 File Offset: 0x0019EE58
				public static VisualStyleElement Inactive
				{
					get
					{
						if (VisualStyleElement.Window.SmallFrameBottom.inactive == null)
						{
							VisualStyleElement.Window.SmallFrameBottom.inactive = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallFrameBottom.part, 2);
						}
						return VisualStyleElement.Window.SmallFrameBottom.inactive;
					}
				}

				// Token: 0x04004621 RID: 17953
				private static readonly int part = 12;

				// Token: 0x04004622 RID: 17954
				private static VisualStyleElement active;

				// Token: 0x04004623 RID: 17955
				private static VisualStyleElement inactive;
			}

			// Token: 0x0200093A RID: 2362
			public static class SysButton
			{
				// Token: 0x17001A02 RID: 6658
				// (get) Token: 0x06007313 RID: 29459 RVA: 0x001A0C84 File Offset: 0x0019EE84
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.SysButton.normal == null)
						{
							VisualStyleElement.Window.SysButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SysButton.part, 1);
						}
						return VisualStyleElement.Window.SysButton.normal;
					}
				}

				// Token: 0x17001A03 RID: 6659
				// (get) Token: 0x06007314 RID: 29460 RVA: 0x001A0CA7 File Offset: 0x0019EEA7
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.SysButton.hot == null)
						{
							VisualStyleElement.Window.SysButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SysButton.part, 2);
						}
						return VisualStyleElement.Window.SysButton.hot;
					}
				}

				// Token: 0x17001A04 RID: 6660
				// (get) Token: 0x06007315 RID: 29461 RVA: 0x001A0CCA File Offset: 0x0019EECA
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.SysButton.pressed == null)
						{
							VisualStyleElement.Window.SysButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SysButton.part, 3);
						}
						return VisualStyleElement.Window.SysButton.pressed;
					}
				}

				// Token: 0x17001A05 RID: 6661
				// (get) Token: 0x06007316 RID: 29462 RVA: 0x001A0CED File Offset: 0x0019EEED
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.SysButton.disabled == null)
						{
							VisualStyleElement.Window.SysButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SysButton.part, 4);
						}
						return VisualStyleElement.Window.SysButton.disabled;
					}
				}

				// Token: 0x04004624 RID: 17956
				private static readonly int part = 13;

				// Token: 0x04004625 RID: 17957
				private static VisualStyleElement normal;

				// Token: 0x04004626 RID: 17958
				private static VisualStyleElement hot;

				// Token: 0x04004627 RID: 17959
				private static VisualStyleElement pressed;

				// Token: 0x04004628 RID: 17960
				private static VisualStyleElement disabled;
			}

			// Token: 0x0200093B RID: 2363
			public static class MdiSysButton
			{
				// Token: 0x17001A06 RID: 6662
				// (get) Token: 0x06007318 RID: 29464 RVA: 0x001A0D19 File Offset: 0x0019EF19
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.MdiSysButton.normal == null)
						{
							VisualStyleElement.Window.MdiSysButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiSysButton.part, 1);
						}
						return VisualStyleElement.Window.MdiSysButton.normal;
					}
				}

				// Token: 0x17001A07 RID: 6663
				// (get) Token: 0x06007319 RID: 29465 RVA: 0x001A0D3C File Offset: 0x0019EF3C
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.MdiSysButton.hot == null)
						{
							VisualStyleElement.Window.MdiSysButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiSysButton.part, 2);
						}
						return VisualStyleElement.Window.MdiSysButton.hot;
					}
				}

				// Token: 0x17001A08 RID: 6664
				// (get) Token: 0x0600731A RID: 29466 RVA: 0x001A0D5F File Offset: 0x0019EF5F
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.MdiSysButton.pressed == null)
						{
							VisualStyleElement.Window.MdiSysButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiSysButton.part, 3);
						}
						return VisualStyleElement.Window.MdiSysButton.pressed;
					}
				}

				// Token: 0x17001A09 RID: 6665
				// (get) Token: 0x0600731B RID: 29467 RVA: 0x001A0D82 File Offset: 0x0019EF82
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.MdiSysButton.disabled == null)
						{
							VisualStyleElement.Window.MdiSysButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiSysButton.part, 4);
						}
						return VisualStyleElement.Window.MdiSysButton.disabled;
					}
				}

				// Token: 0x04004629 RID: 17961
				private static readonly int part = 14;

				// Token: 0x0400462A RID: 17962
				private static VisualStyleElement normal;

				// Token: 0x0400462B RID: 17963
				private static VisualStyleElement hot;

				// Token: 0x0400462C RID: 17964
				private static VisualStyleElement pressed;

				// Token: 0x0400462D RID: 17965
				private static VisualStyleElement disabled;
			}

			// Token: 0x0200093C RID: 2364
			public static class MinButton
			{
				// Token: 0x17001A0A RID: 6666
				// (get) Token: 0x0600731D RID: 29469 RVA: 0x001A0DAE File Offset: 0x0019EFAE
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.MinButton.normal == null)
						{
							VisualStyleElement.Window.MinButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MinButton.part, 1);
						}
						return VisualStyleElement.Window.MinButton.normal;
					}
				}

				// Token: 0x17001A0B RID: 6667
				// (get) Token: 0x0600731E RID: 29470 RVA: 0x001A0DD1 File Offset: 0x0019EFD1
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.MinButton.hot == null)
						{
							VisualStyleElement.Window.MinButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MinButton.part, 2);
						}
						return VisualStyleElement.Window.MinButton.hot;
					}
				}

				// Token: 0x17001A0C RID: 6668
				// (get) Token: 0x0600731F RID: 29471 RVA: 0x001A0DF4 File Offset: 0x0019EFF4
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.MinButton.pressed == null)
						{
							VisualStyleElement.Window.MinButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MinButton.part, 3);
						}
						return VisualStyleElement.Window.MinButton.pressed;
					}
				}

				// Token: 0x17001A0D RID: 6669
				// (get) Token: 0x06007320 RID: 29472 RVA: 0x001A0E17 File Offset: 0x0019F017
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.MinButton.disabled == null)
						{
							VisualStyleElement.Window.MinButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MinButton.part, 4);
						}
						return VisualStyleElement.Window.MinButton.disabled;
					}
				}

				// Token: 0x0400462E RID: 17966
				private static readonly int part = 15;

				// Token: 0x0400462F RID: 17967
				private static VisualStyleElement normal;

				// Token: 0x04004630 RID: 17968
				private static VisualStyleElement hot;

				// Token: 0x04004631 RID: 17969
				private static VisualStyleElement pressed;

				// Token: 0x04004632 RID: 17970
				private static VisualStyleElement disabled;
			}

			// Token: 0x0200093D RID: 2365
			public static class MdiMinButton
			{
				// Token: 0x17001A0E RID: 6670
				// (get) Token: 0x06007322 RID: 29474 RVA: 0x001A0E43 File Offset: 0x0019F043
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.MdiMinButton.normal == null)
						{
							VisualStyleElement.Window.MdiMinButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiMinButton.part, 1);
						}
						return VisualStyleElement.Window.MdiMinButton.normal;
					}
				}

				// Token: 0x17001A0F RID: 6671
				// (get) Token: 0x06007323 RID: 29475 RVA: 0x001A0E66 File Offset: 0x0019F066
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.MdiMinButton.hot == null)
						{
							VisualStyleElement.Window.MdiMinButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiMinButton.part, 2);
						}
						return VisualStyleElement.Window.MdiMinButton.hot;
					}
				}

				// Token: 0x17001A10 RID: 6672
				// (get) Token: 0x06007324 RID: 29476 RVA: 0x001A0E89 File Offset: 0x0019F089
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.MdiMinButton.pressed == null)
						{
							VisualStyleElement.Window.MdiMinButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiMinButton.part, 3);
						}
						return VisualStyleElement.Window.MdiMinButton.pressed;
					}
				}

				// Token: 0x17001A11 RID: 6673
				// (get) Token: 0x06007325 RID: 29477 RVA: 0x001A0EAC File Offset: 0x0019F0AC
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.MdiMinButton.disabled == null)
						{
							VisualStyleElement.Window.MdiMinButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiMinButton.part, 4);
						}
						return VisualStyleElement.Window.MdiMinButton.disabled;
					}
				}

				// Token: 0x04004633 RID: 17971
				private static readonly int part = 16;

				// Token: 0x04004634 RID: 17972
				private static VisualStyleElement normal;

				// Token: 0x04004635 RID: 17973
				private static VisualStyleElement hot;

				// Token: 0x04004636 RID: 17974
				private static VisualStyleElement pressed;

				// Token: 0x04004637 RID: 17975
				private static VisualStyleElement disabled;
			}

			// Token: 0x0200093E RID: 2366
			public static class MaxButton
			{
				// Token: 0x17001A12 RID: 6674
				// (get) Token: 0x06007327 RID: 29479 RVA: 0x001A0ED8 File Offset: 0x0019F0D8
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.MaxButton.normal == null)
						{
							VisualStyleElement.Window.MaxButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MaxButton.part, 1);
						}
						return VisualStyleElement.Window.MaxButton.normal;
					}
				}

				// Token: 0x17001A13 RID: 6675
				// (get) Token: 0x06007328 RID: 29480 RVA: 0x001A0EFB File Offset: 0x0019F0FB
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.MaxButton.hot == null)
						{
							VisualStyleElement.Window.MaxButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MaxButton.part, 2);
						}
						return VisualStyleElement.Window.MaxButton.hot;
					}
				}

				// Token: 0x17001A14 RID: 6676
				// (get) Token: 0x06007329 RID: 29481 RVA: 0x001A0F1E File Offset: 0x0019F11E
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.MaxButton.pressed == null)
						{
							VisualStyleElement.Window.MaxButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MaxButton.part, 3);
						}
						return VisualStyleElement.Window.MaxButton.pressed;
					}
				}

				// Token: 0x17001A15 RID: 6677
				// (get) Token: 0x0600732A RID: 29482 RVA: 0x001A0F41 File Offset: 0x0019F141
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.MaxButton.disabled == null)
						{
							VisualStyleElement.Window.MaxButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MaxButton.part, 4);
						}
						return VisualStyleElement.Window.MaxButton.disabled;
					}
				}

				// Token: 0x04004638 RID: 17976
				private static readonly int part = 17;

				// Token: 0x04004639 RID: 17977
				private static VisualStyleElement normal;

				// Token: 0x0400463A RID: 17978
				private static VisualStyleElement hot;

				// Token: 0x0400463B RID: 17979
				private static VisualStyleElement pressed;

				// Token: 0x0400463C RID: 17980
				private static VisualStyleElement disabled;
			}

			// Token: 0x0200093F RID: 2367
			public static class CloseButton
			{
				// Token: 0x17001A16 RID: 6678
				// (get) Token: 0x0600732C RID: 29484 RVA: 0x001A0F6D File Offset: 0x0019F16D
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.CloseButton.normal == null)
						{
							VisualStyleElement.Window.CloseButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.CloseButton.part, 1);
						}
						return VisualStyleElement.Window.CloseButton.normal;
					}
				}

				// Token: 0x17001A17 RID: 6679
				// (get) Token: 0x0600732D RID: 29485 RVA: 0x001A0F90 File Offset: 0x0019F190
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.CloseButton.hot == null)
						{
							VisualStyleElement.Window.CloseButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.CloseButton.part, 2);
						}
						return VisualStyleElement.Window.CloseButton.hot;
					}
				}

				// Token: 0x17001A18 RID: 6680
				// (get) Token: 0x0600732E RID: 29486 RVA: 0x001A0FB3 File Offset: 0x0019F1B3
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.CloseButton.pressed == null)
						{
							VisualStyleElement.Window.CloseButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.CloseButton.part, 3);
						}
						return VisualStyleElement.Window.CloseButton.pressed;
					}
				}

				// Token: 0x17001A19 RID: 6681
				// (get) Token: 0x0600732F RID: 29487 RVA: 0x001A0FD6 File Offset: 0x0019F1D6
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.CloseButton.disabled == null)
						{
							VisualStyleElement.Window.CloseButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.CloseButton.part, 4);
						}
						return VisualStyleElement.Window.CloseButton.disabled;
					}
				}

				// Token: 0x0400463D RID: 17981
				private static readonly int part = 18;

				// Token: 0x0400463E RID: 17982
				private static VisualStyleElement normal;

				// Token: 0x0400463F RID: 17983
				private static VisualStyleElement hot;

				// Token: 0x04004640 RID: 17984
				private static VisualStyleElement pressed;

				// Token: 0x04004641 RID: 17985
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000940 RID: 2368
			public static class SmallCloseButton
			{
				// Token: 0x17001A1A RID: 6682
				// (get) Token: 0x06007331 RID: 29489 RVA: 0x001A1002 File Offset: 0x0019F202
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.SmallCloseButton.normal == null)
						{
							VisualStyleElement.Window.SmallCloseButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallCloseButton.part, 1);
						}
						return VisualStyleElement.Window.SmallCloseButton.normal;
					}
				}

				// Token: 0x17001A1B RID: 6683
				// (get) Token: 0x06007332 RID: 29490 RVA: 0x001A1025 File Offset: 0x0019F225
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.SmallCloseButton.hot == null)
						{
							VisualStyleElement.Window.SmallCloseButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallCloseButton.part, 2);
						}
						return VisualStyleElement.Window.SmallCloseButton.hot;
					}
				}

				// Token: 0x17001A1C RID: 6684
				// (get) Token: 0x06007333 RID: 29491 RVA: 0x001A1048 File Offset: 0x0019F248
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.SmallCloseButton.pressed == null)
						{
							VisualStyleElement.Window.SmallCloseButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallCloseButton.part, 3);
						}
						return VisualStyleElement.Window.SmallCloseButton.pressed;
					}
				}

				// Token: 0x17001A1D RID: 6685
				// (get) Token: 0x06007334 RID: 29492 RVA: 0x001A106B File Offset: 0x0019F26B
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.SmallCloseButton.disabled == null)
						{
							VisualStyleElement.Window.SmallCloseButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallCloseButton.part, 4);
						}
						return VisualStyleElement.Window.SmallCloseButton.disabled;
					}
				}

				// Token: 0x04004642 RID: 17986
				private static readonly int part = 19;

				// Token: 0x04004643 RID: 17987
				private static VisualStyleElement normal;

				// Token: 0x04004644 RID: 17988
				private static VisualStyleElement hot;

				// Token: 0x04004645 RID: 17989
				private static VisualStyleElement pressed;

				// Token: 0x04004646 RID: 17990
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000941 RID: 2369
			public static class MdiCloseButton
			{
				// Token: 0x17001A1E RID: 6686
				// (get) Token: 0x06007336 RID: 29494 RVA: 0x001A1097 File Offset: 0x0019F297
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.MdiCloseButton.normal == null)
						{
							VisualStyleElement.Window.MdiCloseButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiCloseButton.part, 1);
						}
						return VisualStyleElement.Window.MdiCloseButton.normal;
					}
				}

				// Token: 0x17001A1F RID: 6687
				// (get) Token: 0x06007337 RID: 29495 RVA: 0x001A10BA File Offset: 0x0019F2BA
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.MdiCloseButton.hot == null)
						{
							VisualStyleElement.Window.MdiCloseButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiCloseButton.part, 2);
						}
						return VisualStyleElement.Window.MdiCloseButton.hot;
					}
				}

				// Token: 0x17001A20 RID: 6688
				// (get) Token: 0x06007338 RID: 29496 RVA: 0x001A10DD File Offset: 0x0019F2DD
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.MdiCloseButton.pressed == null)
						{
							VisualStyleElement.Window.MdiCloseButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiCloseButton.part, 3);
						}
						return VisualStyleElement.Window.MdiCloseButton.pressed;
					}
				}

				// Token: 0x17001A21 RID: 6689
				// (get) Token: 0x06007339 RID: 29497 RVA: 0x001A1100 File Offset: 0x0019F300
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.MdiCloseButton.disabled == null)
						{
							VisualStyleElement.Window.MdiCloseButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiCloseButton.part, 4);
						}
						return VisualStyleElement.Window.MdiCloseButton.disabled;
					}
				}

				// Token: 0x04004647 RID: 17991
				private static readonly int part = 20;

				// Token: 0x04004648 RID: 17992
				private static VisualStyleElement normal;

				// Token: 0x04004649 RID: 17993
				private static VisualStyleElement hot;

				// Token: 0x0400464A RID: 17994
				private static VisualStyleElement pressed;

				// Token: 0x0400464B RID: 17995
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000942 RID: 2370
			public static class RestoreButton
			{
				// Token: 0x17001A22 RID: 6690
				// (get) Token: 0x0600733B RID: 29499 RVA: 0x001A112C File Offset: 0x0019F32C
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.RestoreButton.normal == null)
						{
							VisualStyleElement.Window.RestoreButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.RestoreButton.part, 1);
						}
						return VisualStyleElement.Window.RestoreButton.normal;
					}
				}

				// Token: 0x17001A23 RID: 6691
				// (get) Token: 0x0600733C RID: 29500 RVA: 0x001A114F File Offset: 0x0019F34F
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.RestoreButton.hot == null)
						{
							VisualStyleElement.Window.RestoreButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.RestoreButton.part, 2);
						}
						return VisualStyleElement.Window.RestoreButton.hot;
					}
				}

				// Token: 0x17001A24 RID: 6692
				// (get) Token: 0x0600733D RID: 29501 RVA: 0x001A1172 File Offset: 0x0019F372
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.RestoreButton.pressed == null)
						{
							VisualStyleElement.Window.RestoreButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.RestoreButton.part, 3);
						}
						return VisualStyleElement.Window.RestoreButton.pressed;
					}
				}

				// Token: 0x17001A25 RID: 6693
				// (get) Token: 0x0600733E RID: 29502 RVA: 0x001A1195 File Offset: 0x0019F395
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.RestoreButton.disabled == null)
						{
							VisualStyleElement.Window.RestoreButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.RestoreButton.part, 4);
						}
						return VisualStyleElement.Window.RestoreButton.disabled;
					}
				}

				// Token: 0x0400464C RID: 17996
				private static readonly int part = 21;

				// Token: 0x0400464D RID: 17997
				private static VisualStyleElement normal;

				// Token: 0x0400464E RID: 17998
				private static VisualStyleElement hot;

				// Token: 0x0400464F RID: 17999
				private static VisualStyleElement pressed;

				// Token: 0x04004650 RID: 18000
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000943 RID: 2371
			public static class MdiRestoreButton
			{
				// Token: 0x17001A26 RID: 6694
				// (get) Token: 0x06007340 RID: 29504 RVA: 0x001A11C1 File Offset: 0x0019F3C1
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.MdiRestoreButton.normal == null)
						{
							VisualStyleElement.Window.MdiRestoreButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiRestoreButton.part, 1);
						}
						return VisualStyleElement.Window.MdiRestoreButton.normal;
					}
				}

				// Token: 0x17001A27 RID: 6695
				// (get) Token: 0x06007341 RID: 29505 RVA: 0x001A11E4 File Offset: 0x0019F3E4
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.MdiRestoreButton.hot == null)
						{
							VisualStyleElement.Window.MdiRestoreButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiRestoreButton.part, 2);
						}
						return VisualStyleElement.Window.MdiRestoreButton.hot;
					}
				}

				// Token: 0x17001A28 RID: 6696
				// (get) Token: 0x06007342 RID: 29506 RVA: 0x001A1207 File Offset: 0x0019F407
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.MdiRestoreButton.pressed == null)
						{
							VisualStyleElement.Window.MdiRestoreButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiRestoreButton.part, 3);
						}
						return VisualStyleElement.Window.MdiRestoreButton.pressed;
					}
				}

				// Token: 0x17001A29 RID: 6697
				// (get) Token: 0x06007343 RID: 29507 RVA: 0x001A122A File Offset: 0x0019F42A
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.MdiRestoreButton.disabled == null)
						{
							VisualStyleElement.Window.MdiRestoreButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiRestoreButton.part, 4);
						}
						return VisualStyleElement.Window.MdiRestoreButton.disabled;
					}
				}

				// Token: 0x04004651 RID: 18001
				private static readonly int part = 22;

				// Token: 0x04004652 RID: 18002
				private static VisualStyleElement normal;

				// Token: 0x04004653 RID: 18003
				private static VisualStyleElement hot;

				// Token: 0x04004654 RID: 18004
				private static VisualStyleElement pressed;

				// Token: 0x04004655 RID: 18005
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000944 RID: 2372
			public static class HelpButton
			{
				// Token: 0x17001A2A RID: 6698
				// (get) Token: 0x06007345 RID: 29509 RVA: 0x001A1256 File Offset: 0x0019F456
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.HelpButton.normal == null)
						{
							VisualStyleElement.Window.HelpButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HelpButton.part, 1);
						}
						return VisualStyleElement.Window.HelpButton.normal;
					}
				}

				// Token: 0x17001A2B RID: 6699
				// (get) Token: 0x06007346 RID: 29510 RVA: 0x001A1279 File Offset: 0x0019F479
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.HelpButton.hot == null)
						{
							VisualStyleElement.Window.HelpButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HelpButton.part, 2);
						}
						return VisualStyleElement.Window.HelpButton.hot;
					}
				}

				// Token: 0x17001A2C RID: 6700
				// (get) Token: 0x06007347 RID: 29511 RVA: 0x001A129C File Offset: 0x0019F49C
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.HelpButton.pressed == null)
						{
							VisualStyleElement.Window.HelpButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HelpButton.part, 3);
						}
						return VisualStyleElement.Window.HelpButton.pressed;
					}
				}

				// Token: 0x17001A2D RID: 6701
				// (get) Token: 0x06007348 RID: 29512 RVA: 0x001A12BF File Offset: 0x0019F4BF
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.HelpButton.disabled == null)
						{
							VisualStyleElement.Window.HelpButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HelpButton.part, 4);
						}
						return VisualStyleElement.Window.HelpButton.disabled;
					}
				}

				// Token: 0x04004656 RID: 18006
				private static readonly int part = 23;

				// Token: 0x04004657 RID: 18007
				private static VisualStyleElement normal;

				// Token: 0x04004658 RID: 18008
				private static VisualStyleElement hot;

				// Token: 0x04004659 RID: 18009
				private static VisualStyleElement pressed;

				// Token: 0x0400465A RID: 18010
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000945 RID: 2373
			public static class MdiHelpButton
			{
				// Token: 0x17001A2E RID: 6702
				// (get) Token: 0x0600734A RID: 29514 RVA: 0x001A12EB File Offset: 0x0019F4EB
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.MdiHelpButton.normal == null)
						{
							VisualStyleElement.Window.MdiHelpButton.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiHelpButton.part, 1);
						}
						return VisualStyleElement.Window.MdiHelpButton.normal;
					}
				}

				// Token: 0x17001A2F RID: 6703
				// (get) Token: 0x0600734B RID: 29515 RVA: 0x001A130E File Offset: 0x0019F50E
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.MdiHelpButton.hot == null)
						{
							VisualStyleElement.Window.MdiHelpButton.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiHelpButton.part, 2);
						}
						return VisualStyleElement.Window.MdiHelpButton.hot;
					}
				}

				// Token: 0x17001A30 RID: 6704
				// (get) Token: 0x0600734C RID: 29516 RVA: 0x001A1331 File Offset: 0x0019F531
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.MdiHelpButton.pressed == null)
						{
							VisualStyleElement.Window.MdiHelpButton.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiHelpButton.part, 3);
						}
						return VisualStyleElement.Window.MdiHelpButton.pressed;
					}
				}

				// Token: 0x17001A31 RID: 6705
				// (get) Token: 0x0600734D RID: 29517 RVA: 0x001A1354 File Offset: 0x0019F554
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.MdiHelpButton.disabled == null)
						{
							VisualStyleElement.Window.MdiHelpButton.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.MdiHelpButton.part, 4);
						}
						return VisualStyleElement.Window.MdiHelpButton.disabled;
					}
				}

				// Token: 0x0400465B RID: 18011
				private static readonly int part = 24;

				// Token: 0x0400465C RID: 18012
				private static VisualStyleElement normal;

				// Token: 0x0400465D RID: 18013
				private static VisualStyleElement hot;

				// Token: 0x0400465E RID: 18014
				private static VisualStyleElement pressed;

				// Token: 0x0400465F RID: 18015
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000946 RID: 2374
			public static class HorizontalScroll
			{
				// Token: 0x17001A32 RID: 6706
				// (get) Token: 0x0600734F RID: 29519 RVA: 0x001A1380 File Offset: 0x0019F580
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.HorizontalScroll.normal == null)
						{
							VisualStyleElement.Window.HorizontalScroll.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HorizontalScroll.part, 1);
						}
						return VisualStyleElement.Window.HorizontalScroll.normal;
					}
				}

				// Token: 0x17001A33 RID: 6707
				// (get) Token: 0x06007350 RID: 29520 RVA: 0x001A13A3 File Offset: 0x0019F5A3
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.HorizontalScroll.hot == null)
						{
							VisualStyleElement.Window.HorizontalScroll.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HorizontalScroll.part, 2);
						}
						return VisualStyleElement.Window.HorizontalScroll.hot;
					}
				}

				// Token: 0x17001A34 RID: 6708
				// (get) Token: 0x06007351 RID: 29521 RVA: 0x001A13C6 File Offset: 0x0019F5C6
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.HorizontalScroll.pressed == null)
						{
							VisualStyleElement.Window.HorizontalScroll.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HorizontalScroll.part, 3);
						}
						return VisualStyleElement.Window.HorizontalScroll.pressed;
					}
				}

				// Token: 0x17001A35 RID: 6709
				// (get) Token: 0x06007352 RID: 29522 RVA: 0x001A13E9 File Offset: 0x0019F5E9
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.HorizontalScroll.disabled == null)
						{
							VisualStyleElement.Window.HorizontalScroll.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HorizontalScroll.part, 4);
						}
						return VisualStyleElement.Window.HorizontalScroll.disabled;
					}
				}

				// Token: 0x04004660 RID: 18016
				private static readonly int part = 25;

				// Token: 0x04004661 RID: 18017
				private static VisualStyleElement normal;

				// Token: 0x04004662 RID: 18018
				private static VisualStyleElement hot;

				// Token: 0x04004663 RID: 18019
				private static VisualStyleElement pressed;

				// Token: 0x04004664 RID: 18020
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000947 RID: 2375
			public static class HorizontalThumb
			{
				// Token: 0x17001A36 RID: 6710
				// (get) Token: 0x06007354 RID: 29524 RVA: 0x001A1415 File Offset: 0x0019F615
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.HorizontalThumb.normal == null)
						{
							VisualStyleElement.Window.HorizontalThumb.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HorizontalThumb.part, 1);
						}
						return VisualStyleElement.Window.HorizontalThumb.normal;
					}
				}

				// Token: 0x17001A37 RID: 6711
				// (get) Token: 0x06007355 RID: 29525 RVA: 0x001A1438 File Offset: 0x0019F638
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.HorizontalThumb.hot == null)
						{
							VisualStyleElement.Window.HorizontalThumb.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HorizontalThumb.part, 2);
						}
						return VisualStyleElement.Window.HorizontalThumb.hot;
					}
				}

				// Token: 0x17001A38 RID: 6712
				// (get) Token: 0x06007356 RID: 29526 RVA: 0x001A145B File Offset: 0x0019F65B
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.HorizontalThumb.pressed == null)
						{
							VisualStyleElement.Window.HorizontalThumb.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HorizontalThumb.part, 3);
						}
						return VisualStyleElement.Window.HorizontalThumb.pressed;
					}
				}

				// Token: 0x17001A39 RID: 6713
				// (get) Token: 0x06007357 RID: 29527 RVA: 0x001A147E File Offset: 0x0019F67E
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.HorizontalThumb.disabled == null)
						{
							VisualStyleElement.Window.HorizontalThumb.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.HorizontalThumb.part, 4);
						}
						return VisualStyleElement.Window.HorizontalThumb.disabled;
					}
				}

				// Token: 0x04004665 RID: 18021
				private static readonly int part = 26;

				// Token: 0x04004666 RID: 18022
				private static VisualStyleElement normal;

				// Token: 0x04004667 RID: 18023
				private static VisualStyleElement hot;

				// Token: 0x04004668 RID: 18024
				private static VisualStyleElement pressed;

				// Token: 0x04004669 RID: 18025
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000948 RID: 2376
			public static class VerticalScroll
			{
				// Token: 0x17001A3A RID: 6714
				// (get) Token: 0x06007359 RID: 29529 RVA: 0x001A14AA File Offset: 0x0019F6AA
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.VerticalScroll.normal == null)
						{
							VisualStyleElement.Window.VerticalScroll.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.VerticalScroll.part, 1);
						}
						return VisualStyleElement.Window.VerticalScroll.normal;
					}
				}

				// Token: 0x17001A3B RID: 6715
				// (get) Token: 0x0600735A RID: 29530 RVA: 0x001A14CD File Offset: 0x0019F6CD
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.VerticalScroll.hot == null)
						{
							VisualStyleElement.Window.VerticalScroll.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.VerticalScroll.part, 2);
						}
						return VisualStyleElement.Window.VerticalScroll.hot;
					}
				}

				// Token: 0x17001A3C RID: 6716
				// (get) Token: 0x0600735B RID: 29531 RVA: 0x001A14F0 File Offset: 0x0019F6F0
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.VerticalScroll.pressed == null)
						{
							VisualStyleElement.Window.VerticalScroll.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.VerticalScroll.part, 3);
						}
						return VisualStyleElement.Window.VerticalScroll.pressed;
					}
				}

				// Token: 0x17001A3D RID: 6717
				// (get) Token: 0x0600735C RID: 29532 RVA: 0x001A1513 File Offset: 0x0019F713
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.VerticalScroll.disabled == null)
						{
							VisualStyleElement.Window.VerticalScroll.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.VerticalScroll.part, 4);
						}
						return VisualStyleElement.Window.VerticalScroll.disabled;
					}
				}

				// Token: 0x0400466A RID: 18026
				private static readonly int part = 27;

				// Token: 0x0400466B RID: 18027
				private static VisualStyleElement normal;

				// Token: 0x0400466C RID: 18028
				private static VisualStyleElement hot;

				// Token: 0x0400466D RID: 18029
				private static VisualStyleElement pressed;

				// Token: 0x0400466E RID: 18030
				private static VisualStyleElement disabled;
			}

			// Token: 0x02000949 RID: 2377
			public static class VerticalThumb
			{
				// Token: 0x17001A3E RID: 6718
				// (get) Token: 0x0600735E RID: 29534 RVA: 0x001A153F File Offset: 0x0019F73F
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.VerticalThumb.normal == null)
						{
							VisualStyleElement.Window.VerticalThumb.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.VerticalThumb.part, 1);
						}
						return VisualStyleElement.Window.VerticalThumb.normal;
					}
				}

				// Token: 0x17001A3F RID: 6719
				// (get) Token: 0x0600735F RID: 29535 RVA: 0x001A1562 File Offset: 0x0019F762
				public static VisualStyleElement Hot
				{
					get
					{
						if (VisualStyleElement.Window.VerticalThumb.hot == null)
						{
							VisualStyleElement.Window.VerticalThumb.hot = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.VerticalThumb.part, 2);
						}
						return VisualStyleElement.Window.VerticalThumb.hot;
					}
				}

				// Token: 0x17001A40 RID: 6720
				// (get) Token: 0x06007360 RID: 29536 RVA: 0x001A1585 File Offset: 0x0019F785
				public static VisualStyleElement Pressed
				{
					get
					{
						if (VisualStyleElement.Window.VerticalThumb.pressed == null)
						{
							VisualStyleElement.Window.VerticalThumb.pressed = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.VerticalThumb.part, 3);
						}
						return VisualStyleElement.Window.VerticalThumb.pressed;
					}
				}

				// Token: 0x17001A41 RID: 6721
				// (get) Token: 0x06007361 RID: 29537 RVA: 0x001A15A8 File Offset: 0x0019F7A8
				public static VisualStyleElement Disabled
				{
					get
					{
						if (VisualStyleElement.Window.VerticalThumb.disabled == null)
						{
							VisualStyleElement.Window.VerticalThumb.disabled = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.VerticalThumb.part, 4);
						}
						return VisualStyleElement.Window.VerticalThumb.disabled;
					}
				}

				// Token: 0x0400466F RID: 18031
				private static readonly int part = 28;

				// Token: 0x04004670 RID: 18032
				private static VisualStyleElement normal;

				// Token: 0x04004671 RID: 18033
				private static VisualStyleElement hot;

				// Token: 0x04004672 RID: 18034
				private static VisualStyleElement pressed;

				// Token: 0x04004673 RID: 18035
				private static VisualStyleElement disabled;
			}

			// Token: 0x0200094A RID: 2378
			public static class Dialog
			{
				// Token: 0x17001A42 RID: 6722
				// (get) Token: 0x06007363 RID: 29539 RVA: 0x001A15D4 File Offset: 0x0019F7D4
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.Dialog.normal == null)
						{
							VisualStyleElement.Window.Dialog.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.Dialog.part, 0);
						}
						return VisualStyleElement.Window.Dialog.normal;
					}
				}

				// Token: 0x04004674 RID: 18036
				private static readonly int part = 29;

				// Token: 0x04004675 RID: 18037
				private static VisualStyleElement normal;
			}

			// Token: 0x0200094B RID: 2379
			public static class CaptionSizingTemplate
			{
				// Token: 0x17001A43 RID: 6723
				// (get) Token: 0x06007365 RID: 29541 RVA: 0x001A1600 File Offset: 0x0019F800
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.CaptionSizingTemplate.normal == null)
						{
							VisualStyleElement.Window.CaptionSizingTemplate.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.CaptionSizingTemplate.part, 0);
						}
						return VisualStyleElement.Window.CaptionSizingTemplate.normal;
					}
				}

				// Token: 0x04004676 RID: 18038
				private static readonly int part = 30;

				// Token: 0x04004677 RID: 18039
				private static VisualStyleElement normal;
			}

			// Token: 0x0200094C RID: 2380
			public static class SmallCaptionSizingTemplate
			{
				// Token: 0x17001A44 RID: 6724
				// (get) Token: 0x06007367 RID: 29543 RVA: 0x001A162C File Offset: 0x0019F82C
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.SmallCaptionSizingTemplate.normal == null)
						{
							VisualStyleElement.Window.SmallCaptionSizingTemplate.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallCaptionSizingTemplate.part, 0);
						}
						return VisualStyleElement.Window.SmallCaptionSizingTemplate.normal;
					}
				}

				// Token: 0x04004678 RID: 18040
				private static readonly int part = 31;

				// Token: 0x04004679 RID: 18041
				private static VisualStyleElement normal;
			}

			// Token: 0x0200094D RID: 2381
			public static class FrameLeftSizingTemplate
			{
				// Token: 0x17001A45 RID: 6725
				// (get) Token: 0x06007369 RID: 29545 RVA: 0x001A1658 File Offset: 0x0019F858
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.FrameLeftSizingTemplate.normal == null)
						{
							VisualStyleElement.Window.FrameLeftSizingTemplate.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.FrameLeftSizingTemplate.part, 0);
						}
						return VisualStyleElement.Window.FrameLeftSizingTemplate.normal;
					}
				}

				// Token: 0x0400467A RID: 18042
				private static readonly int part = 32;

				// Token: 0x0400467B RID: 18043
				private static VisualStyleElement normal;
			}

			// Token: 0x0200094E RID: 2382
			public static class SmallFrameLeftSizingTemplate
			{
				// Token: 0x17001A46 RID: 6726
				// (get) Token: 0x0600736B RID: 29547 RVA: 0x001A1684 File Offset: 0x0019F884
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.SmallFrameLeftSizingTemplate.normal == null)
						{
							VisualStyleElement.Window.SmallFrameLeftSizingTemplate.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallFrameLeftSizingTemplate.part, 0);
						}
						return VisualStyleElement.Window.SmallFrameLeftSizingTemplate.normal;
					}
				}

				// Token: 0x0400467C RID: 18044
				private static readonly int part = 33;

				// Token: 0x0400467D RID: 18045
				private static VisualStyleElement normal;
			}

			// Token: 0x0200094F RID: 2383
			public static class FrameRightSizingTemplate
			{
				// Token: 0x17001A47 RID: 6727
				// (get) Token: 0x0600736D RID: 29549 RVA: 0x001A16B0 File Offset: 0x0019F8B0
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.FrameRightSizingTemplate.normal == null)
						{
							VisualStyleElement.Window.FrameRightSizingTemplate.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.FrameRightSizingTemplate.part, 0);
						}
						return VisualStyleElement.Window.FrameRightSizingTemplate.normal;
					}
				}

				// Token: 0x0400467E RID: 18046
				private static readonly int part = 34;

				// Token: 0x0400467F RID: 18047
				private static VisualStyleElement normal;
			}

			// Token: 0x02000950 RID: 2384
			public static class SmallFrameRightSizingTemplate
			{
				// Token: 0x17001A48 RID: 6728
				// (get) Token: 0x0600736F RID: 29551 RVA: 0x001A16DC File Offset: 0x0019F8DC
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.SmallFrameRightSizingTemplate.normal == null)
						{
							VisualStyleElement.Window.SmallFrameRightSizingTemplate.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallFrameRightSizingTemplate.part, 0);
						}
						return VisualStyleElement.Window.SmallFrameRightSizingTemplate.normal;
					}
				}

				// Token: 0x04004680 RID: 18048
				private static readonly int part = 35;

				// Token: 0x04004681 RID: 18049
				private static VisualStyleElement normal;
			}

			// Token: 0x02000951 RID: 2385
			public static class FrameBottomSizingTemplate
			{
				// Token: 0x17001A49 RID: 6729
				// (get) Token: 0x06007371 RID: 29553 RVA: 0x001A1708 File Offset: 0x0019F908
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.FrameBottomSizingTemplate.normal == null)
						{
							VisualStyleElement.Window.FrameBottomSizingTemplate.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.FrameBottomSizingTemplate.part, 0);
						}
						return VisualStyleElement.Window.FrameBottomSizingTemplate.normal;
					}
				}

				// Token: 0x04004682 RID: 18050
				private static readonly int part = 36;

				// Token: 0x04004683 RID: 18051
				private static VisualStyleElement normal;
			}

			// Token: 0x02000952 RID: 2386
			public static class SmallFrameBottomSizingTemplate
			{
				// Token: 0x17001A4A RID: 6730
				// (get) Token: 0x06007373 RID: 29555 RVA: 0x001A1734 File Offset: 0x0019F934
				public static VisualStyleElement Normal
				{
					get
					{
						if (VisualStyleElement.Window.SmallFrameBottomSizingTemplate.normal == null)
						{
							VisualStyleElement.Window.SmallFrameBottomSizingTemplate.normal = new VisualStyleElement(VisualStyleElement.Window.className, VisualStyleElement.Window.SmallFrameBottomSizingTemplate.part, 0);
						}
						return VisualStyleElement.Window.SmallFrameBottomSizingTemplate.normal;
					}
				}

				// Token: 0x04004684 RID: 18052
				private static readonly int part = 37;

				// Token: 0x04004685 RID: 18053
				private static VisualStyleElement normal;
			}
		}
	}
}
