using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x02000301 RID: 769
	public class DateFormatConverter
	{
		// Token: 0x06001CF2 RID: 7410 RVA: 0x00064F18 File Offset: 0x00063118
		private static Dictionary<string, string> PrepareTokenConversions()
		{
			return new Dictionary<string, string>
			{
				{
					"EEEE",
					"dddd"
				},
				{
					"EEE",
					"ddd"
				},
				{
					"EE",
					"ddd"
				},
				{
					"E",
					"d"
				},
				{
					"Z",
					""
				},
				{
					"z",
					""
				},
				{
					"a",
					"am/pm"
				},
				{
					"A",
					"AM/PM"
				},
				{
					"K",
					"H"
				},
				{
					"KK",
					"HH"
				},
				{
					"k",
					"h"
				},
				{
					"kk",
					"hh"
				},
				{
					"S",
					"0"
				},
				{
					"SS",
					"00"
				},
				{
					"SSS",
					"000"
				}
			};
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x0006501C File Offset: 0x0006321C
		private static Dictionary<string, string> PrepareLocalePrefixes()
		{
			return new Dictionary<string, string>
			{
				{
					"af",
					"[$-0436]"
				},
				{
					"am",
					"[$-45E]"
				},
				{
					"ar-ae",
					"[$-3801]"
				},
				{
					"ar-bh",
					"[$-3C01]"
				},
				{
					"ar-dz",
					"[$-1401]"
				},
				{
					"ar-eg",
					"[$-C01]"
				},
				{
					"ar-iq",
					"[$-0801]"
				},
				{
					"ar-jo",
					"[$-2C01]"
				},
				{
					"ar-kw",
					"[$-3401]"
				},
				{
					"ar-lb",
					"[$-3001]"
				},
				{
					"ar-ly",
					"[$-1001]"
				},
				{
					"ar-ma",
					"[$-1801]"
				},
				{
					"ar-om",
					"[$-2001]"
				},
				{
					"ar-qa",
					"[$-4001]"
				},
				{
					"ar-sa",
					"[$-0401]"
				},
				{
					"ar-sy",
					"[$-2801]"
				},
				{
					"ar-tn",
					"[$-1C01]"
				},
				{
					"ar-ye",
					"[$-2401]"
				},
				{
					"as",
					"[$-44D]"
				},
				{
					"az-az",
					"[$-82C]"
				},
				{
					"be",
					"[$-0423]"
				},
				{
					"bg",
					"[$-0402]"
				},
				{
					"bn",
					"[$-0845]"
				},
				{
					"bo",
					"[$-0451]"
				},
				{
					"bs",
					"[$-141A]"
				},
				{
					"ca",
					"[$-0403]"
				},
				{
					"cs",
					"[$-0405]"
				},
				{
					"cy",
					"[$-0452]"
				},
				{
					"da",
					"[$-0406]"
				},
				{
					"de-at",
					"[$-C07]"
				},
				{
					"de-ch",
					"[$-0807]"
				},
				{
					"de-de",
					"[$-0407]"
				},
				{
					"de-li",
					"[$-1407]"
				},
				{
					"de-lu",
					"[$-1007]"
				},
				{
					"dv",
					"[$-0465]"
				},
				{
					"el",
					"[$-0408]"
				},
				{
					"en-au",
					"[$-C09]"
				},
				{
					"en-bz",
					"[$-2809]"
				},
				{
					"en-ca",
					"[$-1009]"
				},
				{
					"en-cb",
					"[$-2409]"
				},
				{
					"en-gb",
					"[$-0809]"
				},
				{
					"en-ie",
					"[$-1809]"
				},
				{
					"en-in",
					"[$-4009]"
				},
				{
					"en-jm",
					"[$-2009]"
				},
				{
					"en-nz",
					"[$-1409]"
				},
				{
					"en-ph",
					"[$-3409]"
				},
				{
					"en-tt",
					"[$-2C09]"
				},
				{
					"en-us",
					"[$-0409]"
				},
				{
					"en-za",
					"[$-1C09]"
				},
				{
					"es-ar",
					"[$-2C0A]"
				},
				{
					"es-bo",
					"[$-400A]"
				},
				{
					"es-cl",
					"[$-340A]"
				},
				{
					"es-co",
					"[$-240A]"
				},
				{
					"es-cr",
					"[$-140A]"
				},
				{
					"es-do",
					"[$-1C0A]"
				},
				{
					"es-ec",
					"[$-300A]"
				},
				{
					"es-es",
					"[$-40A]"
				},
				{
					"es-gt",
					"[$-100A]"
				},
				{
					"es-hn",
					"[$-480A]"
				},
				{
					"es-mx",
					"[$-80A]"
				},
				{
					"es-ni",
					"[$-4C0A]"
				},
				{
					"es-pa",
					"[$-180A]"
				},
				{
					"es-pe",
					"[$-280A]"
				},
				{
					"es-pr",
					"[$-500A]"
				},
				{
					"es-py",
					"[$-3C0A]"
				},
				{
					"es-sv",
					"[$-440A]"
				},
				{
					"es-uy",
					"[$-380A]"
				},
				{
					"es-ve",
					"[$-200A]"
				},
				{
					"et",
					"[$-0425]"
				},
				{
					"eu",
					"[$-42D]"
				},
				{
					"fa",
					"[$-0429]"
				},
				{
					"fi",
					"[$-40B]"
				},
				{
					"fo",
					"[$-0438]"
				},
				{
					"fr-be",
					"[$-80C]"
				},
				{
					"fr-ca",
					"[$-C0C]"
				},
				{
					"fr-ch",
					"[$-100C]"
				},
				{
					"fr-fr",
					"[$-40C]"
				},
				{
					"fr-lu",
					"[$-140C]"
				},
				{
					"gd",
					"[$-43C]"
				},
				{
					"gd-ie",
					"[$-83C]"
				},
				{
					"gn",
					"[$-0474]"
				},
				{
					"gu",
					"[$-0447]"
				},
				{
					"he",
					"[$-40D]"
				},
				{
					"hi",
					"[$-0439]"
				},
				{
					"hr",
					"[$-41A]"
				},
				{
					"hu",
					"[$-40E]"
				},
				{
					"hy",
					"[$-42B]"
				},
				{
					"id",
					"[$-0421]"
				},
				{
					"is",
					"[$-40F]"
				},
				{
					"it-ch",
					"[$-0810]"
				},
				{
					"it-it",
					"[$-0410]"
				},
				{
					"ja",
					"[$-0411]"
				},
				{
					"kk",
					"[$-43F]"
				},
				{
					"km",
					"[$-0453]"
				},
				{
					"kn",
					"[$-44B]"
				},
				{
					"ko",
					"[$-0412]"
				},
				{
					"ks",
					"[$-0460]"
				},
				{
					"la",
					"[$-0476]"
				},
				{
					"lo",
					"[$-0454]"
				},
				{
					"lt",
					"[$-0427]"
				},
				{
					"lv",
					"[$-0426]"
				},
				{
					"mi",
					"[$-0481]"
				},
				{
					"mk",
					"[$-42F]"
				},
				{
					"ml",
					"[$-44C]"
				},
				{
					"mn",
					"[$-0850]"
				},
				{
					"mr",
					"[$-44E]"
				},
				{
					"ms-bn",
					"[$-83E]"
				},
				{
					"ms-my",
					"[$-43E]"
				},
				{
					"mt",
					"[$-43A]"
				},
				{
					"my",
					"[$-0455]"
				},
				{
					"ne",
					"[$-0461]"
				},
				{
					"nl-be",
					"[$-0813]"
				},
				{
					"nl-nl",
					"[$-0413]"
				},
				{
					"no-no",
					"[$-0814]"
				},
				{
					"or",
					"[$-0448]"
				},
				{
					"pa",
					"[$-0446]"
				},
				{
					"pl",
					"[$-0415]"
				},
				{
					"pt-br",
					"[$-0416]"
				},
				{
					"pt-pt",
					"[$-0816]"
				},
				{
					"rm",
					"[$-0417]"
				},
				{
					"ro",
					"[$-0418]"
				},
				{
					"ro-mo",
					"[$-0818]"
				},
				{
					"ru",
					"[$-0419]"
				},
				{
					"ru-mo",
					"[$-0819]"
				},
				{
					"sa",
					"[$-44F]"
				},
				{
					"sb",
					"[$-42E]"
				},
				{
					"sd",
					"[$-0459]"
				},
				{
					"si",
					"[$-45B]"
				},
				{
					"sk",
					"[$-41B]"
				},
				{
					"sl",
					"[$-0424]"
				},
				{
					"so",
					"[$-0477]"
				},
				{
					"sq",
					"[$-41C]"
				},
				{
					"sr-sp",
					"[$-C1A]"
				},
				{
					"sv-fi",
					"[$-81D]"
				},
				{
					"sv-se",
					"[$-41D]"
				},
				{
					"sw",
					"[$-0441]"
				},
				{
					"ta",
					"[$-0449]"
				},
				{
					"te",
					"[$-44A]"
				},
				{
					"tg",
					"[$-0428]"
				},
				{
					"th",
					"[$-41E]"
				},
				{
					"tk",
					"[$-0442]"
				},
				{
					"tn",
					"[$-0432]"
				},
				{
					"tr",
					"[$-41F]"
				},
				{
					"ts",
					"[$-0431]"
				},
				{
					"tt",
					"[$-0444]"
				},
				{
					"uk",
					"[$-0422]"
				},
				{
					"ur",
					"[$-0420]"
				},
				{
					"UTF-8",
					"[$-0000]"
				},
				{
					"uz-uz",
					"[$-0843]"
				},
				{
					"vi",
					"[$-42A]"
				},
				{
					"xh",
					"[$-0434]"
				},
				{
					"yi",
					"[$-43D]"
				},
				{
					"zh-cn",
					"[$-0804]"
				},
				{
					"zh-hk",
					"[$-C04]"
				},
				{
					"zh-mo",
					"[$-1404]"
				},
				{
					"zh-sg",
					"[$-1004]"
				},
				{
					"zh-tw",
					"[$-0404]"
				},
				{
					"zu",
					"[$-0435]"
				},
				{
					"ar",
					"[$-0401]"
				},
				{
					"de",
					"[$-0407]"
				},
				{
					"en",
					"[$-0409]"
				},
				{
					"es",
					"[$-40A]"
				},
				{
					"fr",
					"[$-40C]"
				},
				{
					"it",
					"[$-0410]"
				},
				{
					"ms",
					"[$-43E]"
				},
				{
					"nl",
					"[$-0413]"
				},
				{
					"nn",
					"[$-0814]"
				},
				{
					"no",
					"[$-0414]"
				},
				{
					"pt",
					"[$-0816]"
				},
				{
					"sr",
					"[$-C1A]"
				},
				{
					"sv",
					"[$-41D]"
				},
				{
					"uz",
					"[$-0843]"
				},
				{
					"zh",
					"[$-0804]"
				},
				{
					"ga",
					"[$-43C]"
				},
				{
					"ga-ie",
					"[$-83C]"
				},
				{
					"in",
					"[$-0421]"
				},
				{
					"iw",
					"[$-40D]"
				}
			};
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x00065B40 File Offset: 0x00063D40
		public static string GetPrefixForLocale(CultureInfo locale)
		{
			string text = locale.ToString().ToLower();
			string text2 = DateFormatConverter.localePrefixes[text];
			if (text2 == null)
			{
				text2 = DateFormatConverter.localePrefixes[text.Substring(0, 2)];
				if (text2 == null)
				{
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(text.Substring(0, 2));
					DateFormatConverter.logger.Log(7, string.Concat(new object[]
					{
						"Unable to find prefix for ",
						locale,
						"(",
						locale.DisplayName,
						") or ",
						text.Substring(0, 2),
						"(",
						cultureInfo.DisplayName,
						")"
					}));
					return "";
				}
			}
			return text2;
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x00065BF8 File Offset: 0x00063DF8
		public static string Convert(CultureInfo locale, string format)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateFormatConverter.GetPrefixForLocale(locale));
			DateFormatConverter.DateFormatTokenizer dateFormatTokenizer = new DateFormatConverter.DateFormatTokenizer(format);
			string nextToken;
			while ((nextToken = dateFormatTokenizer.GetNextToken()) != null)
			{
				if (nextToken.StartsWith("'"))
				{
					stringBuilder.Append(nextToken.Replace("'", "\""));
				}
				else if (!char.IsLetter(nextToken[0]))
				{
					stringBuilder.Append(nextToken);
				}
				else
				{
					string text = DateFormatConverter.tokenConversions[nextToken];
					stringBuilder.Append((text == null) ? nextToken : text);
				}
			}
			stringBuilder.Append(";@");
			return stringBuilder.ToString().Trim();
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x00065C9C File Offset: 0x00063E9C
		public static string GetDatePattern(int style, CultureInfo locale)
		{
			return DateFormat.GetDatePattern(style, locale);
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x00065CB4 File Offset: 0x00063EB4
		public static string GetTimePattern(int style, CultureInfo locale)
		{
			return DateFormat.GetTimePattern(style, locale);
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x00065CCC File Offset: 0x00063ECC
		public static string GetDateTimePattern(int style, CultureInfo locale)
		{
			return DateFormat.GetDateTimePattern(style, style, locale);
		}

		// Token: 0x0400107E RID: 4222
		private static POILogger logger = POILogFactory.GetLogger(typeof(DateFormatConverter));

		// Token: 0x0400107F RID: 4223
		private static Dictionary<string, string> tokenConversions = DateFormatConverter.PrepareTokenConversions();

		// Token: 0x04001080 RID: 4224
		private static Dictionary<string, string> localePrefixes = DateFormatConverter.PrepareLocalePrefixes();

		// Token: 0x02000302 RID: 770
		public class DateFormatTokenizer
		{
			// Token: 0x06001CFB RID: 7419 RVA: 0x00065D15 File Offset: 0x00063F15
			public DateFormatTokenizer(string format)
			{
				this.format = format;
			}

			// Token: 0x06001CFC RID: 7420 RVA: 0x00065D24 File Offset: 0x00063F24
			public string GetNextToken()
			{
				if (this.pos >= this.format.Length)
				{
					return null;
				}
				int num = this.pos;
				char c = this.format[this.pos];
				this.pos++;
				if (c == '\'')
				{
					while (this.pos < this.format.Length && this.format[this.pos] != '\'')
					{
						this.pos++;
					}
					if (this.pos < this.format.Length)
					{
						this.pos++;
					}
				}
				else
				{
					char c2 = c;
					while (this.pos < this.format.Length && this.format[this.pos] == c2)
					{
						this.pos++;
					}
				}
				return this.format.Substring(num, this.pos - num);
			}

			// Token: 0x06001CFD RID: 7421 RVA: 0x00065E20 File Offset: 0x00064020
			public static string[] Tokenize(string format)
			{
				List<string> list = new List<string>();
				DateFormatConverter.DateFormatTokenizer dateFormatTokenizer = new DateFormatConverter.DateFormatTokenizer(format);
				string nextToken;
				while ((nextToken = dateFormatTokenizer.GetNextToken()) != null)
				{
					list.Add(nextToken);
				}
				return list.ToArray();
			}

			// Token: 0x06001CFE RID: 7422 RVA: 0x00065E54 File Offset: 0x00064054
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				DateFormatConverter.DateFormatTokenizer dateFormatTokenizer = new DateFormatConverter.DateFormatTokenizer(this.format);
				string nextToken;
				while ((nextToken = dateFormatTokenizer.GetNextToken()) != null)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append("[").Append(nextToken).Append("]");
				}
				return stringBuilder.ToString();
			}

			// Token: 0x04001081 RID: 4225
			private string format;

			// Token: 0x04001082 RID: 4226
			private int pos;
		}
	}
}
