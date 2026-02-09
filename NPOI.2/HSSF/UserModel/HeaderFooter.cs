using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000063 RID: 99
	public abstract class HeaderFooter : HeaderFooter
	{
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600030F RID: 783
		protected abstract string RawText { get; }

		// Token: 0x06000310 RID: 784 RVA: 0x00007EE0 File Offset: 0x000060E0
		private string[] SplitParts()
		{
			string text = this.RawText;
			string text2 = "";
			string text3 = "";
			string text4 = "";
			while (text != null && text.Length > 1)
			{
				int num = text.Length;
				char c = text.Substring(1, (text.Length - 2 > 0) ? 2 : (text.Length - 1))[0];
				if (c != 'C')
				{
					if (c != 'L')
					{
						if (c != 'R')
						{
							text = null;
						}
						else
						{
							if (text.IndexOf("&C") >= 0)
							{
								num = Math.Min(num, text.IndexOf("&C"));
							}
							if (text.IndexOf("&L") >= 0)
							{
								num = Math.Min(num, text.IndexOf("&L"));
							}
							text4 = text.Substring(2, num - 2);
							text = text.Substring(num);
						}
					}
					else
					{
						if (text.IndexOf("&C") >= 0)
						{
							num = Math.Min(num, text.IndexOf("&C"));
						}
						if (text.IndexOf("&R") >= 0)
						{
							num = Math.Min(num, text.IndexOf("&R"));
						}
						text2 = text.Substring(2, num - 2);
						text = text.Substring(num);
					}
				}
				else
				{
					if (text.IndexOf("&L") >= 0)
					{
						num = Math.Min(num, text.IndexOf("&L"));
					}
					if (text.IndexOf("&R") >= 0)
					{
						num = Math.Min(num, text.IndexOf("&R"));
					}
					text3 = text.Substring(2, num - 2);
					text = text.Substring(num);
				}
			}
			return new string[]
			{
				text2,
				text3,
				text4
			};
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00008090 File Offset: 0x00006290
		private void UpdatePart(int partIndex, string newValue)
		{
			string[] array = this.SplitParts();
			array[partIndex] = ((newValue == null) ? "" : newValue);
			this.UpdateHeaderFooterText(array);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x000080BC File Offset: 0x000062BC
		private void UpdateHeaderFooterText(string[] parts)
		{
			string text = parts[0];
			string text2 = parts[1];
			string text3 = parts[2];
			if (text2.Length < 1 && text.Length < 1 && text3.Length < 1)
			{
				this.SetHeaderFooterText(string.Empty);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("&C");
			stringBuilder.Append(text2);
			stringBuilder.Append("&L");
			stringBuilder.Append(text);
			stringBuilder.Append("&R");
			stringBuilder.Append(text3);
			string headerFooterText = stringBuilder.ToString();
			this.SetHeaderFooterText(headerFooterText);
		}

		// Token: 0x06000314 RID: 788
		protected abstract void SetHeaderFooterText(string text);

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00008158 File Offset: 0x00006358
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00008162 File Offset: 0x00006362
		public string Left
		{
			get
			{
				return this.SplitParts()[0];
			}
			set
			{
				this.UpdatePart(0, value);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000816C File Offset: 0x0000636C
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00008176 File Offset: 0x00006376
		public string Center
		{
			get
			{
				return this.SplitParts()[1];
			}
			set
			{
				this.UpdatePart(1, value);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00008180 File Offset: 0x00006380
		// (set) Token: 0x0600031A RID: 794 RVA: 0x0000818A File Offset: 0x0000638A
		public string Right
		{
			get
			{
				return this.SplitParts()[2];
			}
			set
			{
				this.UpdatePart(2, value);
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00008194 File Offset: 0x00006394
		public static string FontSize(short size)
		{
			return "&" + size;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000081A8 File Offset: 0x000063A8
		public static string Font(string font, string style)
		{
			return string.Concat(new string[]
			{
				"&\"",
				font,
				",",
				style,
				"\""
			});
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600031D RID: 797 RVA: 0x000081E2 File Offset: 0x000063E2
		public static string Page
		{
			get
			{
				return HeaderFooter.PAGE_FIELD.sequence;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600031E RID: 798 RVA: 0x000081EE File Offset: 0x000063EE
		public static string NumPages
		{
			get
			{
				return HeaderFooter.NUM_PAGES_FIELD.sequence;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600031F RID: 799 RVA: 0x000081FA File Offset: 0x000063FA
		public static string Date
		{
			get
			{
				return HeaderFooter.DATE_FIELD.sequence;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00008206 File Offset: 0x00006406
		public static string Time
		{
			get
			{
				return HeaderFooter.TIME_FIELD.sequence;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00008212 File Offset: 0x00006412
		public static string File
		{
			get
			{
				return HeaderFooter.FILE_FIELD.sequence;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0000821E File Offset: 0x0000641E
		public static string Tab
		{
			get
			{
				return HeaderFooter.SHEET_NAME_FIELD.sequence;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000822A File Offset: 0x0000642A
		public static string StartBold
		{
			get
			{
				return HeaderFooter.BOLD_FIELD.sequence;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00008236 File Offset: 0x00006436
		public static string EndBold
		{
			get
			{
				return HeaderFooter.BOLD_FIELD.sequence;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00008242 File Offset: 0x00006442
		public static string StartUnderline
		{
			get
			{
				return HeaderFooter.UNDERLINE_FIELD.sequence;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000824E File Offset: 0x0000644E
		public static string EndUnderline
		{
			get
			{
				return HeaderFooter.UNDERLINE_FIELD.sequence;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000825A File Offset: 0x0000645A
		public static string StartDoubleUnderline
		{
			get
			{
				return HeaderFooter.DOUBLE_UNDERLINE_FIELD.sequence;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00008266 File Offset: 0x00006466
		public static string EndDoubleUnderline
		{
			get
			{
				return HeaderFooter.DOUBLE_UNDERLINE_FIELD.sequence;
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00008274 File Offset: 0x00006474
		public static string StripFields(string text)
		{
			if (text == null || text.Length == 0)
			{
				return text;
			}
			for (int i = 0; i < HeaderFooter.Field.ALL_FIELDS.Count; i++)
			{
				string sequence = ((HeaderFooter.Field)HeaderFooter.Field.ALL_FIELDS[i]).sequence;
				int num;
				while ((num = text.IndexOf(sequence)) > -1)
				{
					text = text.Substring(0, num) + text.Substring(num + sequence.Length);
				}
			}
			text = Regex.Replace(text, "\\&\\d+", "");
			text = Regex.Replace(text, "\\&\".*?,.*?\"", "");
			return text;
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00008309 File Offset: 0x00006509
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00008311 File Offset: 0x00006511
		public bool AreFieldsStripped
		{
			get
			{
				return this.stripFields;
			}
			set
			{
				this.stripFields = value;
			}
		}

		// Token: 0x0400017F RID: 383
		protected bool stripFields;

		// Token: 0x04000180 RID: 384
		public static HeaderFooter.Field SHEET_NAME_FIELD = new HeaderFooter.Field("&A");

		// Token: 0x04000181 RID: 385
		public static HeaderFooter.Field DATE_FIELD = new HeaderFooter.Field("&D");

		// Token: 0x04000182 RID: 386
		public static HeaderFooter.Field FILE_FIELD = new HeaderFooter.Field("&F");

		// Token: 0x04000183 RID: 387
		public static HeaderFooter.Field FULL_FILE_FIELD = new HeaderFooter.Field("&Z");

		// Token: 0x04000184 RID: 388
		public static HeaderFooter.Field PAGE_FIELD = new HeaderFooter.Field("&P");

		// Token: 0x04000185 RID: 389
		public static HeaderFooter.Field TIME_FIELD = new HeaderFooter.Field("&T");

		// Token: 0x04000186 RID: 390
		public static HeaderFooter.Field NUM_PAGES_FIELD = new HeaderFooter.Field("&N");

		// Token: 0x04000187 RID: 391
		public static HeaderFooter.Field PICTURE_FIELD = new HeaderFooter.Field("&G");

		// Token: 0x04000188 RID: 392
		public static HeaderFooter.PairField BOLD_FIELD = new HeaderFooter.PairField("&B");

		// Token: 0x04000189 RID: 393
		public static HeaderFooter.PairField ITALIC_FIELD = new HeaderFooter.PairField("&I");

		// Token: 0x0400018A RID: 394
		public static HeaderFooter.PairField STRIKETHROUGH_FIELD = new HeaderFooter.PairField("&S");

		// Token: 0x0400018B RID: 395
		public static HeaderFooter.PairField SUBSCRIPT_FIELD = new HeaderFooter.PairField("&Y");

		// Token: 0x0400018C RID: 396
		public static HeaderFooter.PairField SUPERSCRIPT_FIELD = new HeaderFooter.PairField("&X");

		// Token: 0x0400018D RID: 397
		public static HeaderFooter.PairField UNDERLINE_FIELD = new HeaderFooter.PairField("&U");

		// Token: 0x0400018E RID: 398
		public static HeaderFooter.PairField DOUBLE_UNDERLINE_FIELD = new HeaderFooter.PairField("&E");

		// Token: 0x02000064 RID: 100
		public class Field
		{
			// Token: 0x0600032D RID: 813 RVA: 0x0000840A File Offset: 0x0000660A
			public Field(string sequence)
			{
				this.sequence = sequence;
				HeaderFooter.Field.ALL_FIELDS.Add(this);
			}

			// Token: 0x0400018F RID: 399
			public static ArrayList ALL_FIELDS = new ArrayList();

			// Token: 0x04000190 RID: 400
			public string sequence;
		}

		// Token: 0x02000065 RID: 101
		public class PairField : HeaderFooter.Field
		{
			// Token: 0x0600032F RID: 815 RVA: 0x00008431 File Offset: 0x00006631
			public PairField(string sequence) : base(sequence)
			{
			}
		}
	}
}
