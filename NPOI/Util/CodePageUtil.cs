using System;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x0200057B RID: 1403
	public class CodePageUtil
	{
		// Token: 0x06002F80 RID: 12160 RVA: 0x0009A41C File Offset: 0x0009861C
		public static byte[] GetBytesInCodePage(string string1, int codepage)
		{
			string name = CodePageUtil.CodepageToEncoding(codepage);
			return Encoding.GetEncoding(name).GetBytes(string1);
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x0009A43C File Offset: 0x0009863C
		public static string GetStringFromCodePage(byte[] string1, int codepage)
		{
			return CodePageUtil.GetStringFromCodePage(string1, 0, string1.Length, codepage);
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x0009A44C File Offset: 0x0009864C
		public static string GetStringFromCodePage(byte[] string1, int offset, int length, int codepage)
		{
			string name = CodePageUtil.CodepageToEncoding(codepage);
			return Encoding.GetEncoding(name).GetString(string1, offset, length);
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x0009A470 File Offset: 0x00098670
		public static string CodepageToEncoding(int codepage)
		{
			if (codepage <= 0)
			{
				throw new ArgumentException("Codepage number may not be " + codepage);
			}
			if (codepage > 10082)
			{
				if (codepage <= 50225)
				{
					if (codepage <= 20866)
					{
						if (codepage != 20127)
						{
							if (codepage != 20866)
							{
								goto IL_36F;
							}
							return "KOI8-R";
						}
					}
					else
					{
						switch (codepage)
						{
						case 28591:
							return "ISO-8859-1";
						case 28592:
							return "ISO-8859-2";
						case 28593:
							return "ISO-8859-3";
						case 28594:
							return "ISO-8859-4";
						case 28595:
							return "ISO-8859-5";
						case 28596:
							return "ISO-8859-6";
						case 28597:
							return "ISO-8859-7";
						case 28598:
							return "ISO-8859-8";
						case 28599:
							return "ISO-8859-9";
						default:
							switch (codepage)
							{
							case 32768:
								goto IL_2A3;
							case 32769:
								goto IL_273;
							default:
								switch (codepage)
								{
								case 50220:
								case 50221:
								case 50222:
									return "ISO-2022-JP";
								case 50223:
								case 50224:
									goto IL_36F;
								case 50225:
									return "ISO-2022-KR";
								default:
									goto IL_36F;
								}
								break;
							}
							break;
						}
					}
				}
				else if (codepage <= 51949)
				{
					if (codepage == 51932)
					{
						return "EUC-JP";
					}
					if (codepage != 51949)
					{
						goto IL_36F;
					}
					return "EUC-KR";
				}
				else
				{
					if (codepage == 52936)
					{
						return "GB2312";
					}
					if (codepage == 54936)
					{
						return "GB18030";
					}
					switch (codepage)
					{
					case 65000:
						break;
					case 65001:
						return "UTF-8";
					default:
						goto IL_36F;
					}
				}
				return "US-ASCII";
			}
			if (codepage <= 1201)
			{
				if (codepage <= 932)
				{
					if (codepage == 37)
					{
						return "cp037";
					}
					if (codepage != 932)
					{
						goto IL_36F;
					}
					return "SJIS";
				}
				else
				{
					if (codepage == 936)
					{
						return "GBK";
					}
					if (codepage == 949)
					{
						return "ms949";
					}
					switch (codepage)
					{
					case 1200:
						return "UTF-16";
					case 1201:
						return "UTF-16BE";
					default:
						goto IL_36F;
					}
				}
			}
			else if (codepage <= 1361)
			{
				switch (codepage)
				{
				case 1250:
					return "windows-1250";
				case 1251:
					return "windows-1251";
				case 1252:
					break;
				case 1253:
					return "windows-1253";
				case 1254:
					return "windows-1254";
				case 1255:
					return "windows-1255";
				case 1256:
					return "windows-1256";
				case 1257:
					return "windows-1257";
				case 1258:
					return "windows-1258";
				default:
					if (codepage != 1361)
					{
						goto IL_36F;
					}
					return "johab";
				}
			}
			else
			{
				switch (codepage)
				{
				case 10000:
					goto IL_2A3;
				case 10001:
					return "SJIS";
				case 10002:
					return "Big5";
				case 10003:
					return "EUC-KR";
				case 10004:
					return "MacArabic";
				case 10005:
					return "MacHebrew";
				case 10006:
					return "MacGreek";
				case 10007:
					return "MacCyrillic";
				case 10008:
					return "EUC_CN";
				case 10009:
				case 10011:
				case 10012:
				case 10013:
				case 10014:
				case 10015:
				case 10016:
				case 10018:
				case 10019:
				case 10020:
					goto IL_36F;
				case 10010:
					return "MacRomania";
				case 10017:
					return "MacUkraine";
				case 10021:
					return "MacThai";
				default:
					if (codepage == 10029)
					{
						return "MacCentralEurope";
					}
					switch (codepage)
					{
					case 10079:
						return "MacIceland";
					case 10080:
						goto IL_36F;
					case 10081:
						return "MacTurkish";
					case 10082:
						return "MacCroatian";
					default:
						goto IL_36F;
					}
					break;
				}
			}
			IL_273:
			return "windows-1252";
			IL_2A3:
			return "MacRoman";
			IL_36F:
			return "cp" + codepage;
		}

		// Token: 0x04001795 RID: 6037
		public const int CP_037 = 37;

		// Token: 0x04001796 RID: 6038
		public const int CP_SJIS = 932;

		// Token: 0x04001797 RID: 6039
		public const int CP_GBK = 936;

		// Token: 0x04001798 RID: 6040
		public const int CP_MS949 = 949;

		// Token: 0x04001799 RID: 6041
		public const int CP_UTF16 = 1200;

		// Token: 0x0400179A RID: 6042
		public const int CP_UTF16_BE = 1201;

		// Token: 0x0400179B RID: 6043
		public const int CP_WINDOWS_1250 = 1250;

		// Token: 0x0400179C RID: 6044
		public const int CP_WINDOWS_1251 = 1251;

		// Token: 0x0400179D RID: 6045
		public const int CP_WINDOWS_1252 = 1252;

		// Token: 0x0400179E RID: 6046
		public const int CP_WINDOWS_1252_BIFF23 = 32769;

		// Token: 0x0400179F RID: 6047
		public const int CP_WINDOWS_1253 = 1253;

		// Token: 0x040017A0 RID: 6048
		public const int CP_WINDOWS_1254 = 1254;

		// Token: 0x040017A1 RID: 6049
		public const int CP_WINDOWS_1255 = 1255;

		// Token: 0x040017A2 RID: 6050
		public const int CP_WINDOWS_1256 = 1256;

		// Token: 0x040017A3 RID: 6051
		public const int CP_WINDOWS_1257 = 1257;

		// Token: 0x040017A4 RID: 6052
		public const int CP_WINDOWS_1258 = 1258;

		// Token: 0x040017A5 RID: 6053
		public const int CP_JOHAB = 1361;

		// Token: 0x040017A6 RID: 6054
		public const int CP_MAC_ROMAN = 10000;

		// Token: 0x040017A7 RID: 6055
		public const int CP_MAC_ROMAN_BIFF23 = 32768;

		// Token: 0x040017A8 RID: 6056
		public const int CP_MAC_JAPAN = 10001;

		// Token: 0x040017A9 RID: 6057
		public const int CP_MAC_CHINESE_TRADITIONAL = 10002;

		// Token: 0x040017AA RID: 6058
		public const int CP_MAC_KOREAN = 10003;

		// Token: 0x040017AB RID: 6059
		public const int CP_MAC_ARABIC = 10004;

		// Token: 0x040017AC RID: 6060
		public const int CP_MAC_HEBREW = 10005;

		// Token: 0x040017AD RID: 6061
		public const int CP_MAC_GREEK = 10006;

		// Token: 0x040017AE RID: 6062
		public const int CP_MAC_CYRILLIC = 10007;

		// Token: 0x040017AF RID: 6063
		public const int CP_MAC_CHINESE_SIMPLE = 10008;

		// Token: 0x040017B0 RID: 6064
		public const int CP_MAC_ROMANIA = 10010;

		// Token: 0x040017B1 RID: 6065
		public const int CP_MAC_UKRAINE = 10017;

		// Token: 0x040017B2 RID: 6066
		public const int CP_MAC_THAI = 10021;

		// Token: 0x040017B3 RID: 6067
		public const int CP_MAC_CENTRAL_EUROPE = 10029;

		// Token: 0x040017B4 RID: 6068
		public const int CP_MAC_ICELAND = 10079;

		// Token: 0x040017B5 RID: 6069
		public const int CP_MAC_TURKISH = 10081;

		// Token: 0x040017B6 RID: 6070
		public const int CP_MAC_CROATIAN = 10082;

		// Token: 0x040017B7 RID: 6071
		public const int CP_US_ACSII = 20127;

		// Token: 0x040017B8 RID: 6072
		public const int CP_KOI8_R = 20866;

		// Token: 0x040017B9 RID: 6073
		public const int CP_ISO_8859_1 = 28591;

		// Token: 0x040017BA RID: 6074
		public const int CP_ISO_8859_2 = 28592;

		// Token: 0x040017BB RID: 6075
		public const int CP_ISO_8859_3 = 28593;

		// Token: 0x040017BC RID: 6076
		public const int CP_ISO_8859_4 = 28594;

		// Token: 0x040017BD RID: 6077
		public const int CP_ISO_8859_5 = 28595;

		// Token: 0x040017BE RID: 6078
		public const int CP_ISO_8859_6 = 28596;

		// Token: 0x040017BF RID: 6079
		public const int CP_ISO_8859_7 = 28597;

		// Token: 0x040017C0 RID: 6080
		public const int CP_ISO_8859_8 = 28598;

		// Token: 0x040017C1 RID: 6081
		public const int CP_ISO_8859_9 = 28599;

		// Token: 0x040017C2 RID: 6082
		public const int CP_ISO_2022_JP1 = 50220;

		// Token: 0x040017C3 RID: 6083
		public const int CP_ISO_2022_JP2 = 50221;

		// Token: 0x040017C4 RID: 6084
		public const int CP_ISO_2022_JP3 = 50222;

		// Token: 0x040017C5 RID: 6085
		public const int CP_ISO_2022_KR = 50225;

		// Token: 0x040017C6 RID: 6086
		public const int CP_EUC_JP = 51932;

		// Token: 0x040017C7 RID: 6087
		public const int CP_EUC_KR = 51949;

		// Token: 0x040017C8 RID: 6088
		public const int CP_GB2312 = 52936;

		// Token: 0x040017C9 RID: 6089
		public const int CP_GB18030 = 54936;

		// Token: 0x040017CA RID: 6090
		public const int CP_US_ASCII2 = 65000;

		// Token: 0x040017CB RID: 6091
		public const int CP_UTF8 = 65001;

		// Token: 0x040017CC RID: 6092
		public const int CP_UNICODE = 1200;
	}
}
