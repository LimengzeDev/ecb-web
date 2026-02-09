using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C6 RID: 710
	public class UnknownRecord : StandardRecord
	{
		// Token: 0x06001B12 RID: 6930 RVA: 0x0005F481 File Offset: 0x0005D681
		public UnknownRecord(int id, byte[] data)
		{
			this._sid = (id & 65535);
			this._rawData = data;
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x0005F49D File Offset: 0x0005D69D
		public UnknownRecord(RecordInputStream in1)
		{
			this._sid = (int)in1.Sid;
			this._rawData = in1.ReadRemainder();
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x0005F4BD File Offset: 0x0005D6BD
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.Write(this._rawData);
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x0005F4CB File Offset: 0x0005D6CB
		protected override int DataSize
		{
			get
			{
				return this._rawData.Length;
			}
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x0005F4D8 File Offset: 0x0005D6D8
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

		// Token: 0x06001B17 RID: 6935 RVA: 0x0005F590 File Offset: 0x0005D790
		public static string GetBiffName(int sid)
		{
			if (sid <= 241)
			{
				if (sid <= 153)
				{
					if (sid <= 129)
					{
						if (sid == 77)
						{
							return "PLS";
						}
						if (sid == 80)
						{
							return "DCON";
						}
						switch (sid)
						{
						case 127:
							return "IMDATA";
						case 129:
							return "SHEETPR";
						}
					}
					else
					{
						if (sid == 144)
						{
							return "SORT";
						}
						if (sid == 148)
						{
							return "LHRECORD";
						}
						if (sid == 153)
						{
							return "STANDARDWIDTH";
						}
					}
				}
				else if (sid <= 181)
				{
					if (sid == 157)
					{
						return "AUTOFILTERINFO";
					}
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
				else if (sid <= 222)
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
				else
				{
					if (sid == 233)
					{
						return "BITMAP";
					}
					switch (sid)
					{
					case 239:
						return "PHONETICPR";
					case 241:
						return "SXEX";
					}
				}
			}
			else if (sid <= 2066)
			{
				if (sid <= 429)
				{
					if (sid == 351)
					{
						return "LABELRANGES";
					}
					if (sid == 425)
					{
						return "USERBVIEW";
					}
					if (sid == 429)
					{
						return "QSI";
					}
				}
				else if (sid <= 448)
				{
					if (sid == 442)
					{
						return "CODENAME";
					}
					if (sid == 448)
					{
						return "EXCEL9FILE";
					}
				}
				else
				{
					switch (sid)
					{
					case 2048:
						return "QUICKTIP";
					case 2049:
					case 2052:
						break;
					case 2050:
						return "QSISXTAG";
					case 2051:
						return "DBQUERYEXT";
					case 2053:
						return "TXTQUERY";
					default:
						switch (sid)
						{
						case 2064:
							return "SXVIEWEX9";
						case 2066:
							return "CONTINUEFRT";
						}
						break;
					}
				}
			}
			else if (sid <= 2166)
			{
				switch (sid)
				{
				case 2147:
					return "BOOKEXT";
				case 2148:
					return "SXADDL";
				case 2149:
				case 2150:
					break;
				case 2151:
					return "SHEETPROTECTION";
				default:
					switch (sid)
					{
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
			return "BIFF Record-" + StringUtil.ToHexString(sid).ToUpper();
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x0005F9CC File Offset: 0x0005DBCC
		private static bool IsObservedButUnknown(int sid)
		{
			if (sid <= 4108)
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
				else if (sid != 450 && sid != 2206 && sid != 4108)
				{
					return false;
				}
			}
			else if (sid <= 4123)
			{
				if (sid != 4120 && sid != 4123)
				{
					return false;
				}
			}
			else
			{
				switch (sid)
				{
				case 4128:
				case 4129:
				case 4130:
				case 4132:
				case 4134:
					break;
				case 4131:
				case 4133:
					return false;
				default:
					switch (sid)
					{
					case 4147:
					case 4148:
					case 4149:
						break;
					default:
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
						case 4176:
						case 4177:
						case 4188:
						case 4189:
						case 4191:
						case 4193:
						case 4194:
						case 4195:
						case 4196:
						case 4198:
						case 4199:
						case 4200:
							break;
						case 4162:
						case 4167:
						case 4168:
						case 4169:
						case 4172:
						case 4173:
						case 4178:
						case 4179:
						case 4180:
						case 4181:
						case 4182:
						case 4183:
						case 4184:
						case 4185:
						case 4186:
						case 4187:
						case 4190:
						case 4192:
						case 4197:
							return false;
						default:
							return false;
						}
						break;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x0005FB46 File Offset: 0x0005DD46
		public override short Sid
		{
			get
			{
				return (short)this._sid;
			}
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x0005FB4F File Offset: 0x0005DD4F
		public override object Clone()
		{
			return this;
		}

		// Token: 0x04000FB6 RID: 4022
		public const int PLS_004D = 77;

		// Token: 0x04000FB7 RID: 4023
		public const int SHEETPR_0081 = 129;

		// Token: 0x04000FB8 RID: 4024
		public const int SORT_0090 = 144;

		// Token: 0x04000FB9 RID: 4025
		public const int STANDARDWIDTH_0099 = 153;

		// Token: 0x04000FBA RID: 4026
		public const int BITMAP_00E9 = 233;

		// Token: 0x04000FBB RID: 4027
		public const int PHONETICPR_00EF = 239;

		// Token: 0x04000FBC RID: 4028
		public const int LABELRANGES_015F = 351;

		// Token: 0x04000FBD RID: 4029
		public const int QUICKTIP_0800 = 2048;

		// Token: 0x04000FBE RID: 4030
		public const int SHEETPROTECTION_0867 = 2151;

		// Token: 0x04000FBF RID: 4031
		public const int HEADER_FOOTER_089C = 2204;

		// Token: 0x04000FC0 RID: 4032
		public const int CODENAME_1BA = 442;

		// Token: 0x04000FC1 RID: 4033
		public const int PLV_MAC = 2248;

		// Token: 0x04000FC2 RID: 4034
		private int _sid;

		// Token: 0x04000FC3 RID: 4035
		private byte[] _rawData;
	}
}
