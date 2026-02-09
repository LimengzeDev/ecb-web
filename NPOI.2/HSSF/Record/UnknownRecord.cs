using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000FD RID: 253
	public class UnknownRecord : StandardRecord
	{
		// Token: 0x0600090E RID: 2318 RVA: 0x000153A0 File Offset: 0x000135A0
		public UnknownRecord()
		{
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x000153A8 File Offset: 0x000135A8
		public UnknownRecord(int id, byte[] data)
		{
			this._sid = (id & 65535);
			this._rawData = data;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x000153C4 File Offset: 0x000135C4
		public UnknownRecord(RecordInputStream in1)
		{
			this._sid = (int)in1.Sid;
			this._rawData = in1.ReadRemainder();
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x000153E4 File Offset: 0x000135E4
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.Write(this._rawData);
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x000153F2 File Offset: 0x000135F2
		protected override int DataSize
		{
			get
			{
				return this._rawData.Length;
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x000153FC File Offset: 0x000135FC
		public override string ToString()
		{
			string text = UnknownRecord.GetBiffName(this._sid);
			if (text == null)
			{
				text = "UNKNOWNRECORD";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[").Append(text).Append("] (0x");
			stringBuilder.Append(StringUtil.ToHexString(this._sid).ToUpper() + ")\n");
			if (this._rawData.Length > 0)
			{
				stringBuilder.Append("  rawData=").Append(HexDump.ToHex(this._rawData)).Append("\n");
			}
			stringBuilder.Append("[/").Append(text).Append("]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x000154B4 File Offset: 0x000136B4
		public static string GetBiffName(int sid)
		{
			if (sid <= 222)
			{
				if (sid <= 148)
				{
					if (sid <= 80)
					{
						if (sid == 51)
						{
							return "PRINTSIZE";
						}
						if (sid == 77)
						{
							return "PLS";
						}
						if (sid == 80)
						{
							return "DCON";
						}
					}
					else
					{
						switch (sid)
						{
						case 127:
							return "IMDATA";
						case 128:
							break;
						case 129:
							return "SHEETPR";
						default:
							if (sid == 144)
							{
								return "SORT";
							}
							if (sid == 148)
							{
								return "LHRECORD";
							}
							break;
						}
					}
				}
				else if (sid <= 160)
				{
					if (sid == 153)
					{
						return "STANDARDWIDTH";
					}
					if (sid == 157)
					{
						return "AUTOFILTERINFO";
					}
					if (sid == 160)
					{
						return "SCL";
					}
				}
				else if (sid <= 181)
				{
					if (sid == 174)
					{
						return "SCENMAN";
					}
					switch (sid)
					{
					case 178:
						return "SXVI";
					case 180:
						return "SXIVD";
					case 181:
						return "SXLI";
					}
				}
				else
				{
					if (sid == 211)
					{
						return "OBPROJ";
					}
					switch (sid)
					{
					case 220:
						return "PARAMQRY";
					case 222:
						return "OLESIZE";
					}
				}
			}
			else if (sid <= 2053)
			{
				if (sid <= 351)
				{
					if (sid == 233)
					{
						return "BITMAP";
					}
					switch (sid)
					{
					case 239:
						return "PHONETICPR";
					case 240:
						break;
					case 241:
						return "SXEX";
					default:
						if (sid == 351)
						{
							return "LABELRANGES";
						}
						break;
					}
				}
				else if (sid <= 442)
				{
					switch (sid)
					{
					case 425:
						return "USERBVIEW";
					case 426:
						return "USERSVIEWBEGIN";
					case 427:
						return "USERSVIEWEND";
					case 428:
						break;
					case 429:
						return "QSI";
					default:
						if (sid == 442)
						{
							return "CODENAME";
						}
						break;
					}
				}
				else
				{
					if (sid == 448)
					{
						return "EXCEL9FILE";
					}
					switch (sid)
					{
					case 2048:
						return "QUICKTIP";
					case 2050:
						return "QSISXTAG";
					case 2051:
						return "DBQUERYEXT";
					case 2053:
						return "TXTQUERY";
					}
				}
			}
			else if (sid <= 2166)
			{
				switch (sid)
				{
				case 2064:
					return "SXVIEWEX9";
				case 2065:
					break;
				case 2066:
					return "CONTINUEFRT";
				default:
					switch (sid)
					{
					case 2146:
						return "SHEETEXT";
					case 2147:
						return "BOOKEXT";
					case 2148:
						return "SXADDL";
					case 2149:
					case 2150:
					case 2153:
					case 2154:
						break;
					case 2151:
						return "SHEETPROTECTION";
					case 2152:
						return "RANGEPROTECTION";
					case 2155:
						return "DATALABEXTCONTENTS";
					case 2156:
						return "CELLWATCH";
					default:
						switch (sid)
						{
						case 2164:
							return "DROPDOWNOBJIDS";
						case 2166:
							return "DCONN";
						}
						break;
					}
					break;
				}
			}
			else if (sid <= 2189)
			{
				switch (sid)
				{
				case 2171:
					return "CFEX";
				case 2172:
					return "XFCRC";
				case 2173:
					return "XFEXT";
				case 2174:
					break;
				case 2175:
					return "CONTINUEFRT12";
				default:
					switch (sid)
					{
					case 2187:
						return "PLV";
					case 2188:
						return "COMPAT12";
					case 2189:
						return "DXF";
					}
					break;
				}
			}
			else
			{
				switch (sid)
				{
				case 2194:
					return "STYLEEXT";
				case 2195:
				case 2196:
				case 2197:
				case 2200:
				case 2201:
				case 2205:
				case 2206:
				case 2207:
				case 2208:
				case 2210:
					break;
				case 2198:
					return "THEME";
				case 2199:
					return "GUIDTYPELIB";
				case 2202:
					return "MTRSETTINGS";
				case 2203:
					return "COMPRESSPICTURES";
				case 2204:
					return "HEADERFOOTER";
				case 2209:
					return "SHAPEPROPSSTREAM";
				case 2211:
					return "FORCEFULLCALCULATION";
				case 2212:
					return "SHAPEPROPSSTREAM";
				case 2213:
					return "TEXTPROPSSTREAM";
				case 2214:
					return "RICHTEXTSTREAM";
				default:
					if (sid == 2248)
					{
						return "PLV{Mac Excel}";
					}
					break;
				}
			}
			if (UnknownRecord.IsObservedButUnknown(sid))
			{
				return "UNKNOWN-" + StringUtil.ToHexString(sid).ToUpper();
			}
			return null;
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0001591C File Offset: 0x00013B1C
		private static bool IsObservedButUnknown(int sid)
		{
			if (sid <= 2206)
			{
				if (sid <= 445)
				{
					switch (sid)
					{
					case 51:
					case 52:
						break;
					default:
						if (sid != 445)
						{
							return false;
						}
						break;
					}
				}
				else if (sid != 450)
				{
					switch (sid)
					{
					case 2205:
					case 2206:
						break;
					default:
						return false;
					}
				}
			}
			else if (sid <= 4149)
			{
				if (sid != 2215)
				{
					switch (sid)
					{
					case 4097:
					case 4102:
					case 4103:
					case 4105:
					case 4106:
					case 4107:
					case 4108:
					case 4116:
					case 4119:
					case 4120:
					case 4121:
					case 4122:
					case 4123:
					case 4125:
					case 4126:
					case 4127:
					case 4128:
					case 4129:
					case 4130:
					case 4132:
					case 4133:
					case 4134:
					case 4135:
					case 4146:
					case 4147:
					case 4148:
					case 4149:
						break;
					case 4098:
					case 4099:
					case 4100:
					case 4101:
					case 4104:
					case 4109:
					case 4110:
					case 4111:
					case 4112:
					case 4113:
					case 4114:
					case 4115:
					case 4117:
					case 4118:
					case 4124:
					case 4131:
					case 4136:
					case 4137:
					case 4138:
					case 4139:
					case 4140:
					case 4141:
					case 4142:
					case 4143:
					case 4144:
					case 4145:
						return false;
					default:
						return false;
					}
				}
			}
			else if (sid != 4154)
			{
				switch (sid)
				{
				case 4161:
				case 4163:
				case 4164:
				case 4165:
				case 4166:
				case 4170:
				case 4171:
				case 4174:
				case 4175:
				case 4177:
					break;
				case 4162:
				case 4167:
				case 4168:
				case 4169:
				case 4172:
				case 4173:
				case 4176:
					return false;
				default:
					switch (sid)
					{
					case 4188:
					case 4189:
					case 4191:
					case 4192:
					case 4194:
					case 4195:
					case 4196:
					case 4197:
					case 4198:
						break;
					case 4190:
					case 4193:
						return false;
					default:
						return false;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00015B13 File Offset: 0x00013D13
		public override short Sid
		{
			get
			{
				return (short)this._sid;
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00015B1C File Offset: 0x00013D1C
		public override object Clone()
		{
			return this;
		}

		// Token: 0x040003AF RID: 943
		public const int PRINTSIZE_0033 = 51;

		// Token: 0x040003B0 RID: 944
		public const int PLS_004D = 77;

		// Token: 0x040003B1 RID: 945
		public const int SHEETPR_0081 = 129;

		// Token: 0x040003B2 RID: 946
		public const int SORT_0090 = 144;

		// Token: 0x040003B3 RID: 947
		public const int STANDARDWIDTH_0099 = 153;

		// Token: 0x040003B4 RID: 948
		public const int SCL_00A0 = 160;

		// Token: 0x040003B5 RID: 949
		public const int BITMAP_00E9 = 233;

		// Token: 0x040003B6 RID: 950
		public const int PHONETICPR_00EF = 239;

		// Token: 0x040003B7 RID: 951
		public const int LABELRANGES_015F = 351;

		// Token: 0x040003B8 RID: 952
		public const int USERSVIEWBEGIN_01AA = 426;

		// Token: 0x040003B9 RID: 953
		public const int USERSVIEWEND_01AB = 427;

		// Token: 0x040003BA RID: 954
		public const int QUICKTIP_0800 = 2048;

		// Token: 0x040003BB RID: 955
		public const int SHEETEXT_0862 = 2146;

		// Token: 0x040003BC RID: 956
		public const int SHEETPROTECTION_0867 = 2151;

		// Token: 0x040003BD RID: 957
		public const int RANGEPROTECTION_0868 = 2152;

		// Token: 0x040003BE RID: 958
		public const int HEADER_FOOTER_089C = 2204;

		// Token: 0x040003BF RID: 959
		private int _sid;

		// Token: 0x040003C0 RID: 960
		private byte[] _rawData;
	}
}
