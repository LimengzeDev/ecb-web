using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200033F RID: 831
	public abstract class HeaderFooter : IHeaderFooter
	{
		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06001F5E RID: 8030
		public abstract string RawText { get; }

		// Token: 0x06001F5F RID: 8031 RVA: 0x0006D12C File Offset: 0x0006B32C
		private string[] SplitParts()
		{
			string text = this.RawText;
			string text2 = "";
			string text3 = "";
			string text4 = "";
			while (text.Length > 1)
			{
				if (text[0] != '&')
				{
					text3 = text;
					break;
				}
				int num = text.Length;
				char c = text[1];
				if (c != 'C')
				{
					if (c != 'L')
					{
						if (c != 'R')
						{
							text3 = text;
						}
						else
						{
							if (text.IndexOf("&C", StringComparison.Ordinal) >= 0)
							{
								num = Math.Min(num, text.IndexOf("&C", StringComparison.Ordinal));
							}
							if (text.IndexOf("&L", StringComparison.Ordinal) >= 0)
							{
								num = Math.Min(num, text.IndexOf("&L", StringComparison.Ordinal));
							}
							text4 = text.Substring(2, num - 2);
							text = text.Substring(num);
						}
					}
					else
					{
						if (text.IndexOf("&C", StringComparison.Ordinal) >= 0)
						{
							num = Math.Min(num, text.IndexOf("&C", StringComparison.Ordinal));
						}
						if (text.IndexOf("&R", StringComparison.Ordinal) >= 0)
						{
							num = Math.Min(num, text.IndexOf("&R", StringComparison.Ordinal));
						}
						text2 = text.Substring(2, num - 2);
						text = text.Substring(num);
					}
				}
				else
				{
					if (text.IndexOf("&L", StringComparison.Ordinal) >= 0)
					{
						num = Math.Min(num, text.IndexOf("&L", StringComparison.Ordinal));
					}
					if (text.IndexOf("&R", StringComparison.Ordinal) >= 0)
					{
						num = Math.Min(num, text.IndexOf("&R", StringComparison.Ordinal));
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

		// Token: 0x06001F60 RID: 8032 RVA: 0x0006D2DC File Offset: 0x0006B4DC
		private void UpdatePart(int partIndex, string newValue)
		{
			string[] array = this.SplitParts();
			array[partIndex] = ((newValue == null) ? "" : newValue);
			this.UpdateHeaderFooterText(array);
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x0006D308 File Offset: 0x0006B508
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

		// Token: 0x06001F63 RID: 8035
		protected abstract void SetHeaderFooterText(string text);

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x0006D3A4 File Offset: 0x0006B5A4
		// (set) Token: 0x06001F65 RID: 8037 RVA: 0x0006D3AE File Offset: 0x0006B5AE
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

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x0006D3B8 File Offset: 0x0006B5B8
		// (set) Token: 0x06001F67 RID: 8039 RVA: 0x0006D3C2 File Offset: 0x0006B5C2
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

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x0006D3CC File Offset: 0x0006B5CC
		// (set) Token: 0x06001F69 RID: 8041 RVA: 0x0006D3D6 File Offset: 0x0006B5D6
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

		// Token: 0x06001F6A RID: 8042 RVA: 0x0006D3E0 File Offset: 0x0006B5E0
		public static string FontSize(short size)
		{
			return "&" + size;
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x0006D3F4 File Offset: 0x0006B5F4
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

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x0006D42E File Offset: 0x0006B62E
		public static string Page
		{
			get
			{
				return HeaderFooter.PAGE_FIELD.sequence;
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06001F6D RID: 8045 RVA: 0x0006D43A File Offset: 0x0006B63A
		public static string NumPages
		{
			get
			{
				return HeaderFooter.NUM_PAGES_FIELD.sequence;
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x0006D446 File Offset: 0x0006B646
		public static string Date
		{
			get
			{
				return HeaderFooter.DATE_FIELD.sequence;
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x0006D452 File Offset: 0x0006B652
		public static string Time
		{
			get
			{
				return HeaderFooter.TIME_FIELD.sequence;
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x0006D45E File Offset: 0x0006B65E
		public static string File
		{
			get
			{
				return HeaderFooter.FILE_FIELD.sequence;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06001F71 RID: 8049 RVA: 0x0006D46A File Offset: 0x0006B66A
		public static string Tab
		{
			get
			{
				return HeaderFooter.SHEET_NAME_FIELD.sequence;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x0006D476 File Offset: 0x0006B676
		public static string StartBold
		{
			get
			{
				return HeaderFooter.BOLD_FIELD.sequence;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06001F73 RID: 8051 RVA: 0x0006D482 File Offset: 0x0006B682
		public static string EndBold
		{
			get
			{
				return HeaderFooter.BOLD_FIELD.sequence;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x0006D48E File Offset: 0x0006B68E
		public static string StartUnderline
		{
			get
			{
				return HeaderFooter.UNDERLINE_FIELD.sequence;
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06001F75 RID: 8053 RVA: 0x0006D49A File Offset: 0x0006B69A
		public static string EndUnderline
		{
			get
			{
				return HeaderFooter.UNDERLINE_FIELD.sequence;
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06001F76 RID: 8054 RVA: 0x0006D4A6 File Offset: 0x0006B6A6
		public static string StartDoubleUnderline
		{
			get
			{
				return HeaderFooter.DOUBLE_UNDERLINE_FIELD.sequence;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06001F77 RID: 8055 RVA: 0x0006D4B2 File Offset: 0x0006B6B2
		public static string EndDoubleUnderline
		{
			get
			{
				return HeaderFooter.DOUBLE_UNDERLINE_FIELD.sequence;
			}
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x0006D4C0 File Offset: 0x0006B6C0
		public static string StripFields(string text)
		{
			if (text == null || text.Length == 0)
			{
				return text;
			}
			foreach (HeaderFooter.Field field in HeaderFooter.Fields.AllFields)
			{
				string sequence = field.sequence;
				int num;
				while ((num = text.IndexOf(sequence, StringComparison.CurrentCulture)) > -1)
				{
					text = text.Substring(0, num) + text.Substring(num + sequence.Length);
				}
			}
			text = Regex.Replace(text, "\\&\\d+", "");
			text = Regex.Replace(text, "\\&\".*?,.*?\"", "");
			return text;
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06001F79 RID: 8057 RVA: 0x0006D56C File Offset: 0x0006B76C
		// (set) Token: 0x06001F7A RID: 8058 RVA: 0x0006D574 File Offset: 0x0006B774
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

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06001F7B RID: 8059 RVA: 0x0006D57D File Offset: 0x0006B77D
		internal static HeaderFooter.Field SHEET_NAME_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.SHEET_NAME_FIELD;
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x0006D589 File Offset: 0x0006B789
		internal static HeaderFooter.Field DATE_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.DATE_FIELD;
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001F7D RID: 8061 RVA: 0x0006D595 File Offset: 0x0006B795
		internal static HeaderFooter.Field FILE_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.FILE_FIELD;
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x0006D5A1 File Offset: 0x0006B7A1
		public static HeaderFooter.Field FULL_FILE_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.FULL_FILE_FIELD;
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001F7F RID: 8063 RVA: 0x0006D5AD File Offset: 0x0006B7AD
		internal static HeaderFooter.Field PAGE_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.PAGE_FIELD;
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001F80 RID: 8064 RVA: 0x0006D5B9 File Offset: 0x0006B7B9
		internal static HeaderFooter.Field TIME_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.TIME_FIELD;
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001F81 RID: 8065 RVA: 0x0006D5C5 File Offset: 0x0006B7C5
		internal static HeaderFooter.Field NUM_PAGES_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.NUM_PAGES_FIELD;
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x0006D5D1 File Offset: 0x0006B7D1
		public static HeaderFooter.Field PICTURE_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.PICTURE_FIELD;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06001F83 RID: 8067 RVA: 0x0006D5DD File Offset: 0x0006B7DD
		internal static HeaderFooter.PairField BOLD_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.BOLD_FIELD;
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06001F84 RID: 8068 RVA: 0x0006D5E9 File Offset: 0x0006B7E9
		public static HeaderFooter.PairField ITALIC_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.ITALIC_FIELD;
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06001F85 RID: 8069 RVA: 0x0006D5F5 File Offset: 0x0006B7F5
		public static HeaderFooter.PairField STRIKETHROUGH_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.STRIKETHROUGH_FIELD;
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001F86 RID: 8070 RVA: 0x0006D601 File Offset: 0x0006B801
		public static HeaderFooter.PairField SUBSCRIPT_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.SUBSCRIPT_FIELD;
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001F87 RID: 8071 RVA: 0x0006D60D File Offset: 0x0006B80D
		public static HeaderFooter.PairField SUPERSCRIPT_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.SUPERSCRIPT_FIELD;
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001F88 RID: 8072 RVA: 0x0006D619 File Offset: 0x0006B819
		internal static HeaderFooter.PairField UNDERLINE_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.UNDERLINE_FIELD;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x0006D625 File Offset: 0x0006B825
		internal static HeaderFooter.PairField DOUBLE_UNDERLINE_FIELD
		{
			get
			{
				return HeaderFooter.Fields.Instance.DOUBLE_UNDERLINE_FIELD;
			}
		}

		// Token: 0x0400115D RID: 4445
		protected bool stripFields;

		// Token: 0x02000340 RID: 832
		public class Field
		{
			// Token: 0x17000932 RID: 2354
			// (get) Token: 0x06001F8A RID: 8074 RVA: 0x0006D631 File Offset: 0x0006B831
			[Obsolete("Use the generic list Fields.AllFields instead.")]
			public static ArrayList ALL_FIELDS
			{
				get
				{
					return new ArrayList(HeaderFooter.Fields.AllFields);
				}
			}

			// Token: 0x06001F8B RID: 8075 RVA: 0x0006D63D File Offset: 0x0006B83D
			public Field(HeaderFooter.Fields fields, string sequence)
			{
				this.sequence = sequence;
				fields.Add(this);
			}

			// Token: 0x0400115E RID: 4446
			public string sequence;
		}

		// Token: 0x02000341 RID: 833
		public class PairField : HeaderFooter.Field
		{
			// Token: 0x06001F8C RID: 8076 RVA: 0x0006D653 File Offset: 0x0006B853
			public PairField(HeaderFooter.Fields fields, string sequence) : base(fields, sequence)
			{
			}
		}

		// Token: 0x02000342 RID: 834
		public class Fields
		{
			// Token: 0x17000933 RID: 2355
			// (get) Token: 0x06001F8D RID: 8077 RVA: 0x0006D65D File Offset: 0x0006B85D
			public static ReadOnlyCollection<HeaderFooter.Field> AllFields
			{
				get
				{
					return HeaderFooter.Fields.Instance.allFields.AsReadOnly();
				}
			}

			// Token: 0x17000934 RID: 2356
			// (get) Token: 0x06001F8E RID: 8078 RVA: 0x0006D66E File Offset: 0x0006B86E
			public HeaderFooter.Field SHEET_NAME_FIELD
			{
				get
				{
					return this._sheetnamefield;
				}
			}

			// Token: 0x17000935 RID: 2357
			// (get) Token: 0x06001F8F RID: 8079 RVA: 0x0006D676 File Offset: 0x0006B876
			public HeaderFooter.Field DATE_FIELD
			{
				get
				{
					return this._datefield;
				}
			}

			// Token: 0x17000936 RID: 2358
			// (get) Token: 0x06001F90 RID: 8080 RVA: 0x0006D67E File Offset: 0x0006B87E
			public HeaderFooter.Field FILE_FIELD
			{
				get
				{
					return this._filefield;
				}
			}

			// Token: 0x17000937 RID: 2359
			// (get) Token: 0x06001F91 RID: 8081 RVA: 0x0006D686 File Offset: 0x0006B886
			public HeaderFooter.Field FULL_FILE_FIELD
			{
				get
				{
					return this._fullfilefield;
				}
			}

			// Token: 0x17000938 RID: 2360
			// (get) Token: 0x06001F92 RID: 8082 RVA: 0x0006D68E File Offset: 0x0006B88E
			public HeaderFooter.Field PAGE_FIELD
			{
				get
				{
					return this._pagefield;
				}
			}

			// Token: 0x17000939 RID: 2361
			// (get) Token: 0x06001F93 RID: 8083 RVA: 0x0006D696 File Offset: 0x0006B896
			public HeaderFooter.Field TIME_FIELD
			{
				get
				{
					return this._timefield;
				}
			}

			// Token: 0x1700093A RID: 2362
			// (get) Token: 0x06001F94 RID: 8084 RVA: 0x0006D69E File Offset: 0x0006B89E
			public HeaderFooter.Field NUM_PAGES_FIELD
			{
				get
				{
					return this._numpagesfield;
				}
			}

			// Token: 0x1700093B RID: 2363
			// (get) Token: 0x06001F95 RID: 8085 RVA: 0x0006D6A6 File Offset: 0x0006B8A6
			public HeaderFooter.Field PICTURE_FIELD
			{
				get
				{
					return this._picturefield;
				}
			}

			// Token: 0x1700093C RID: 2364
			// (get) Token: 0x06001F96 RID: 8086 RVA: 0x0006D6AE File Offset: 0x0006B8AE
			public HeaderFooter.PairField BOLD_FIELD
			{
				get
				{
					return this._boldfield;
				}
			}

			// Token: 0x1700093D RID: 2365
			// (get) Token: 0x06001F97 RID: 8087 RVA: 0x0006D6B6 File Offset: 0x0006B8B6
			public HeaderFooter.PairField ITALIC_FIELD
			{
				get
				{
					return this._italicfield;
				}
			}

			// Token: 0x1700093E RID: 2366
			// (get) Token: 0x06001F98 RID: 8088 RVA: 0x0006D6BE File Offset: 0x0006B8BE
			public HeaderFooter.PairField STRIKETHROUGH_FIELD
			{
				get
				{
					return this._strikethroughfield;
				}
			}

			// Token: 0x1700093F RID: 2367
			// (get) Token: 0x06001F99 RID: 8089 RVA: 0x0006D6C6 File Offset: 0x0006B8C6
			public HeaderFooter.PairField SUBSCRIPT_FIELD
			{
				get
				{
					return this._subscriptfield;
				}
			}

			// Token: 0x17000940 RID: 2368
			// (get) Token: 0x06001F9A RID: 8090 RVA: 0x0006D6CE File Offset: 0x0006B8CE
			public HeaderFooter.PairField SUPERSCRIPT_FIELD
			{
				get
				{
					return this._superscriptfield;
				}
			}

			// Token: 0x17000941 RID: 2369
			// (get) Token: 0x06001F9B RID: 8091 RVA: 0x0006D6D6 File Offset: 0x0006B8D6
			public HeaderFooter.PairField UNDERLINE_FIELD
			{
				get
				{
					return this._underlinefield;
				}
			}

			// Token: 0x17000942 RID: 2370
			// (get) Token: 0x06001F9C RID: 8092 RVA: 0x0006D6DE File Offset: 0x0006B8DE
			public HeaderFooter.PairField DOUBLE_UNDERLINE_FIELD
			{
				get
				{
					return this._doubleunderlinefield;
				}
			}

			// Token: 0x06001F9E RID: 8094 RVA: 0x0006D6F4 File Offset: 0x0006B8F4
			private Fields()
			{
				this._sheetnamefield = new HeaderFooter.Field(this, "&A");
				this._datefield = new HeaderFooter.Field(this, "&D");
				this._filefield = new HeaderFooter.Field(this, "&F");
				this._fullfilefield = new HeaderFooter.Field(this, "&Z");
				this._pagefield = new HeaderFooter.Field(this, "&P");
				this._timefield = new HeaderFooter.Field(this, "&T");
				this._numpagesfield = new HeaderFooter.Field(this, "&N");
				this._picturefield = new HeaderFooter.Field(this, "&G");
				this._boldfield = new HeaderFooter.PairField(this, "&B");
				this._italicfield = new HeaderFooter.PairField(this, "&I");
				this._strikethroughfield = new HeaderFooter.PairField(this, "&S");
				this._subscriptfield = new HeaderFooter.PairField(this, "&Y");
				this._superscriptfield = new HeaderFooter.PairField(this, "&X");
				this._underlinefield = new HeaderFooter.PairField(this, "&U");
				this._doubleunderlinefield = new HeaderFooter.PairField(this, "&E");
			}

			// Token: 0x17000943 RID: 2371
			// (get) Token: 0x06001F9F RID: 8095 RVA: 0x0006D811 File Offset: 0x0006BA11
			public static HeaderFooter.Fields Instance
			{
				get
				{
					return HeaderFooter.Fields.instance;
				}
			}

			// Token: 0x06001FA0 RID: 8096 RVA: 0x0006D818 File Offset: 0x0006BA18
			internal void Add(HeaderFooter.Field field)
			{
				this.allFields.Add(field);
			}

			// Token: 0x0400115F RID: 4447
			private List<HeaderFooter.Field> allFields = new List<HeaderFooter.Field>();

			// Token: 0x04001160 RID: 4448
			private HeaderFooter.Field _sheetnamefield;

			// Token: 0x04001161 RID: 4449
			private HeaderFooter.Field _filefield;

			// Token: 0x04001162 RID: 4450
			private HeaderFooter.Field _fullfilefield;

			// Token: 0x04001163 RID: 4451
			private HeaderFooter.Field _pagefield;

			// Token: 0x04001164 RID: 4452
			private HeaderFooter.Field _datefield;

			// Token: 0x04001165 RID: 4453
			private HeaderFooter.Field _timefield;

			// Token: 0x04001166 RID: 4454
			private HeaderFooter.Field _numpagesfield;

			// Token: 0x04001167 RID: 4455
			private HeaderFooter.Field _picturefield;

			// Token: 0x04001168 RID: 4456
			private HeaderFooter.PairField _boldfield;

			// Token: 0x04001169 RID: 4457
			private HeaderFooter.PairField _italicfield;

			// Token: 0x0400116A RID: 4458
			private HeaderFooter.PairField _strikethroughfield;

			// Token: 0x0400116B RID: 4459
			private HeaderFooter.PairField _subscriptfield;

			// Token: 0x0400116C RID: 4460
			private HeaderFooter.PairField _superscriptfield;

			// Token: 0x0400116D RID: 4461
			private HeaderFooter.PairField _underlinefield;

			// Token: 0x0400116E RID: 4462
			private HeaderFooter.PairField _doubleunderlinefield;

			// Token: 0x0400116F RID: 4463
			private static readonly HeaderFooter.Fields instance = new HeaderFooter.Fields();
		}
	}
}
