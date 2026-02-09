using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.CF
{
	// Token: 0x020002A8 RID: 680
	public class FontFormatting
	{
		// Token: 0x06001854 RID: 6228 RVA: 0x0004440B File Offset: 0x0004260B
		private FontFormatting(byte[] rawData)
		{
			this._rawData = rawData;
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0004441C File Offset: 0x0004261C
		public FontFormatting() : this(new byte[FontFormatting.RAW_DATA_SIZE])
		{
			this.FontHeight = -1;
			this.IsItalic = false;
			this.IsFontWeightModified = false;
			this.IsOutlineOn = false;
			this.IsShadowOn = false;
			this.IsStruckout = false;
			this.EscapementType = 0;
			this.UnderlineType = 0;
			this.FontColorIndex = -1;
			this.IsFontStyleModified = false;
			this.IsFontOutlineModified = false;
			this.IsFontShadowModified = false;
			this.IsFontCancellationModified = false;
			this.IsEscapementTypeModified = false;
			this.IsUnderlineTypeModified = false;
			this.SetShort(FontFormatting.OFFSet_FONT_NAME, 0);
			this.SetInt(FontFormatting.OFFSet_NOT_USED1, 1);
			this.SetInt(FontFormatting.OFFSet_NOT_USED2, 0);
			this.SetInt(FontFormatting.OFFSet_NOT_USED3, int.MaxValue);
			this.SetShort(FontFormatting.OFFSet_FONT_FORMATING_END, 1);
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x000444E4 File Offset: 0x000426E4
		public FontFormatting(RecordInputStream in1) : this(new byte[FontFormatting.RAW_DATA_SIZE])
		{
			for (int i = 0; i < this._rawData.Length; i++)
			{
				this._rawData[i] = (byte)in1.ReadByte();
			}
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00044523 File Offset: 0x00042723
		private short GetShort(int offset)
		{
			return LittleEndian.GetShort(this._rawData, offset);
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x00044531 File Offset: 0x00042731
		private void SetShort(int offset, int value)
		{
			LittleEndian.PutShort(this._rawData, offset, (short)value);
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x00044541 File Offset: 0x00042741
		private int GetInt(int offset)
		{
			return LittleEndian.GetInt(this._rawData, offset);
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0004454F File Offset: 0x0004274F
		private void SetInt(int offset, int value)
		{
			LittleEndian.PutInt(this._rawData, offset, value);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0004455E File Offset: 0x0004275E
		public byte[] GetRawRecord()
		{
			return this._rawData;
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x00044566 File Offset: 0x00042766
		// (set) Token: 0x0600185D RID: 6237 RVA: 0x00044573 File Offset: 0x00042773
		public int FontHeight
		{
			get
			{
				return this.GetInt(FontFormatting.OFFSet_FONT_HEIGHT);
			}
			set
			{
				this.SetInt(FontFormatting.OFFSet_FONT_HEIGHT, value);
			}
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x00044584 File Offset: 0x00042784
		private void SetFontOption(bool option, BitField field)
		{
			int num = this.GetInt(FontFormatting.OFFSet_FONT_OPTIONS);
			num = field.SetBoolean(num, option);
			this.SetInt(FontFormatting.OFFSet_FONT_OPTIONS, num);
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000445B4 File Offset: 0x000427B4
		private bool GetFontOption(BitField field)
		{
			int @int = this.GetInt(FontFormatting.OFFSet_FONT_OPTIONS);
			return field.IsSet(@int);
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x000445D4 File Offset: 0x000427D4
		// (set) Token: 0x06001861 RID: 6241 RVA: 0x000445E1 File Offset: 0x000427E1
		public bool IsItalic
		{
			get
			{
				return this.GetFontOption(FontFormatting.posture);
			}
			set
			{
				this.SetFontOption(value, FontFormatting.posture);
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x000445EF File Offset: 0x000427EF
		// (set) Token: 0x06001863 RID: 6243 RVA: 0x000445FC File Offset: 0x000427FC
		public bool IsOutlineOn
		{
			get
			{
				return this.GetFontOption(FontFormatting.outline);
			}
			set
			{
				this.SetFontOption(value, FontFormatting.outline);
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x0004460A File Offset: 0x0004280A
		// (set) Token: 0x06001865 RID: 6245 RVA: 0x00044617 File Offset: 0x00042817
		public bool IsShadowOn
		{
			get
			{
				return this.GetFontOption(FontFormatting.shadow);
			}
			set
			{
				this.SetFontOption(value, FontFormatting.shadow);
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x00044625 File Offset: 0x00042825
		// (set) Token: 0x06001867 RID: 6247 RVA: 0x00044632 File Offset: 0x00042832
		public bool IsStruckout
		{
			get
			{
				return this.GetFontOption(FontFormatting.cancellation);
			}
			set
			{
				this.SetFontOption(value, FontFormatting.cancellation);
			}
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x00044640 File Offset: 0x00042840
		private void SetFontWeight(short pbw)
		{
			short num = pbw;
			if (num < 100)
			{
				num = 100;
			}
			if (num > 1000)
			{
				num = 1000;
			}
			this.SetShort(FontFormatting.OFFSet_FONT_WEIGHT, (int)num);
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001869 RID: 6249 RVA: 0x00044671 File Offset: 0x00042871
		public short FontWeight
		{
			get
			{
				return this.GetShort(FontFormatting.OFFSet_FONT_WEIGHT);
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x0600186A RID: 6250 RVA: 0x0004467E File Offset: 0x0004287E
		// (set) Token: 0x0600186B RID: 6251 RVA: 0x0004468D File Offset: 0x0004288D
		public bool IsBold
		{
			get
			{
				return this.FontWeight == 700;
			}
			set
			{
				this.SetFontWeight(value ? 700 : 400);
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x0600186C RID: 6252 RVA: 0x000446A4 File Offset: 0x000428A4
		// (set) Token: 0x0600186D RID: 6253 RVA: 0x000446B1 File Offset: 0x000428B1
		public short EscapementType
		{
			get
			{
				return this.GetShort(FontFormatting.OFFSet_ESCAPEMENT_TYPE);
			}
			set
			{
				this.SetShort(FontFormatting.OFFSet_ESCAPEMENT_TYPE, (int)value);
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x000446BF File Offset: 0x000428BF
		// (set) Token: 0x0600186F RID: 6255 RVA: 0x000446CC File Offset: 0x000428CC
		public short UnderlineType
		{
			get
			{
				return this.GetShort(FontFormatting.OFFSet_UNDERLINE_TYPE);
			}
			set
			{
				this.SetShort(FontFormatting.OFFSet_UNDERLINE_TYPE, (int)value);
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x000446DA File Offset: 0x000428DA
		// (set) Token: 0x06001871 RID: 6257 RVA: 0x000446E8 File Offset: 0x000428E8
		public short FontColorIndex
		{
			get
			{
				return (short)this.GetInt(FontFormatting.OFFSet_FONT_COLOR_INDEX);
			}
			set
			{
				this.SetInt(FontFormatting.OFFSet_FONT_COLOR_INDEX, (int)value);
			}
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x000446F8 File Offset: 0x000428F8
		private bool GetOptionFlag(BitField field)
		{
			int @int = this.GetInt(FontFormatting.OFFSet_OPTION_FLAGS);
			int value = field.GetValue(@int);
			return value == 0;
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x00044720 File Offset: 0x00042920
		private void SetOptionFlag(bool modified, BitField field)
		{
			int value = modified ? 0 : 1;
			int num = this.GetInt(FontFormatting.OFFSet_OPTION_FLAGS);
			num = field.SetValue(num, value);
			this.SetInt(FontFormatting.OFFSet_OPTION_FLAGS, num);
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x00044756 File Offset: 0x00042956
		// (set) Token: 0x06001875 RID: 6261 RVA: 0x00044763 File Offset: 0x00042963
		public bool IsFontStyleModified
		{
			get
			{
				return this.GetOptionFlag(FontFormatting.styleModified);
			}
			set
			{
				this.SetOptionFlag(value, FontFormatting.styleModified);
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x00044771 File Offset: 0x00042971
		// (set) Token: 0x06001877 RID: 6263 RVA: 0x0004477E File Offset: 0x0004297E
		public bool IsFontOutlineModified
		{
			get
			{
				return this.GetOptionFlag(FontFormatting.outlineModified);
			}
			set
			{
				this.SetOptionFlag(value, FontFormatting.outlineModified);
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001878 RID: 6264 RVA: 0x0004478C File Offset: 0x0004298C
		// (set) Token: 0x06001879 RID: 6265 RVA: 0x00044799 File Offset: 0x00042999
		public bool IsFontShadowModified
		{
			get
			{
				return this.GetOptionFlag(FontFormatting.shadowModified);
			}
			set
			{
				this.SetOptionFlag(value, FontFormatting.shadowModified);
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x0600187A RID: 6266 RVA: 0x000447A7 File Offset: 0x000429A7
		// (set) Token: 0x0600187B RID: 6267 RVA: 0x000447B4 File Offset: 0x000429B4
		public bool IsFontCancellationModified
		{
			get
			{
				return this.GetOptionFlag(FontFormatting.cancellationModified);
			}
			set
			{
				this.SetOptionFlag(value, FontFormatting.cancellationModified);
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x0600187C RID: 6268 RVA: 0x000447C4 File Offset: 0x000429C4
		// (set) Token: 0x0600187D RID: 6269 RVA: 0x000447E4 File Offset: 0x000429E4
		public bool IsEscapementTypeModified
		{
			get
			{
				int @int = this.GetInt(FontFormatting.OFFSet_ESCAPEMENT_TYPE_MODIFIED);
				return @int == 0;
			}
			set
			{
				int value2 = value ? 0 : 1;
				this.SetInt(FontFormatting.OFFSet_ESCAPEMENT_TYPE_MODIFIED, value2);
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x0600187E RID: 6270 RVA: 0x00044808 File Offset: 0x00042A08
		// (set) Token: 0x0600187F RID: 6271 RVA: 0x00044828 File Offset: 0x00042A28
		public bool IsUnderlineTypeModified
		{
			get
			{
				int @int = this.GetInt(FontFormatting.OFFSet_UNDERLINE_TYPE_MODIFIED);
				return @int == 0;
			}
			set
			{
				int value2 = value ? 0 : 1;
				this.SetInt(FontFormatting.OFFSet_UNDERLINE_TYPE_MODIFIED, value2);
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001880 RID: 6272 RVA: 0x0004484C File Offset: 0x00042A4C
		// (set) Token: 0x06001881 RID: 6273 RVA: 0x0004486C File Offset: 0x00042A6C
		public bool IsFontWeightModified
		{
			get
			{
				int @int = this.GetInt(FontFormatting.OFFSet_FONT_WEIGHT_MODIFIED);
				return @int == 0;
			}
			set
			{
				int value2 = value ? 0 : 1;
				this.SetInt(FontFormatting.OFFSet_FONT_WEIGHT_MODIFIED, value2);
			}
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x00044890 File Offset: 0x00042A90
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\t[Font Formatting]\n");
			stringBuilder.Append("\t.font height = ").Append(this.FontHeight).Append(" twips\n");
			if (this.IsFontStyleModified)
			{
				stringBuilder.Append("\t.font posture = ").Append(this.IsItalic ? "Italic" : "Normal").Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font posture = ]not modified]").Append("\n");
			}
			if (this.IsFontOutlineModified)
			{
				stringBuilder.Append("\t.font outline = ").Append(this.IsOutlineOn).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font outline Is not modified\n");
			}
			if (this.IsFontShadowModified)
			{
				stringBuilder.Append("\t.font shadow = ").Append(this.IsShadowOn).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font shadow Is not modified\n");
			}
			if (this.IsFontCancellationModified)
			{
				stringBuilder.Append("\t.font strikeout = ").Append(this.IsStruckout).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font strikeout Is not modified\n");
			}
			if (this.IsFontStyleModified)
			{
				stringBuilder.Append("\t.font weight = ").Append(this.FontWeight).Append((this.FontWeight == 400) ? "(Normal)" : ((this.FontWeight == 700) ? "(Bold)" : ("0x" + StringUtil.ToHexString(this.FontWeight)))).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.font weight = ]not modified]").Append("\n");
			}
			if (this.IsEscapementTypeModified)
			{
				stringBuilder.Append("\t.escapement type = ").Append(this.EscapementType).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.escapement type Is not modified\n");
			}
			if (this.IsUnderlineTypeModified)
			{
				stringBuilder.Append("\t.underline type = ").Append(this.UnderlineType).Append("\n");
			}
			else
			{
				stringBuilder.Append("\t.underline type Is not modified\n");
			}
			stringBuilder.Append("\t.color index = ").Append("0x" + StringUtil.ToHexString(this.FontColorIndex).ToUpper()).Append("\n");
			stringBuilder.Append("\t[/Font Formatting]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x00044AFC File Offset: 0x00042CFC
		public object Clone()
		{
			byte[] rawData = (byte[])this._rawData.Clone();
			return new FontFormatting(rawData);
		}

		// Token: 0x04000B9C RID: 2972
		public const short SS_NONE = 0;

		// Token: 0x04000B9D RID: 2973
		public const short SS_SUPER = 1;

		// Token: 0x04000B9E RID: 2974
		public const short SS_SUB = 2;

		// Token: 0x04000B9F RID: 2975
		public const byte U_NONE = 0;

		// Token: 0x04000BA0 RID: 2976
		public const byte U_SINGLE = 1;

		// Token: 0x04000BA1 RID: 2977
		public const byte U_DOUBLE = 2;

		// Token: 0x04000BA2 RID: 2978
		public const byte U_SINGLE_ACCOUNTING = 33;

		// Token: 0x04000BA3 RID: 2979
		public const byte U_DOUBLE_ACCOUNTING = 34;

		// Token: 0x04000BA4 RID: 2980
		private const short FONT_WEIGHT_NORMAL = 400;

		// Token: 0x04000BA5 RID: 2981
		private const short FONT_WEIGHT_BOLD = 700;

		// Token: 0x04000BA6 RID: 2982
		private byte[] _rawData;

		// Token: 0x04000BA7 RID: 2983
		private static int OFFSet_FONT_NAME = 0;

		// Token: 0x04000BA8 RID: 2984
		private static int OFFSet_FONT_HEIGHT = 64;

		// Token: 0x04000BA9 RID: 2985
		private static int OFFSet_FONT_OPTIONS = 68;

		// Token: 0x04000BAA RID: 2986
		private static int OFFSet_FONT_WEIGHT = 72;

		// Token: 0x04000BAB RID: 2987
		private static int OFFSet_ESCAPEMENT_TYPE = 74;

		// Token: 0x04000BAC RID: 2988
		private static int OFFSet_UNDERLINE_TYPE = 76;

		// Token: 0x04000BAD RID: 2989
		private static int OFFSet_FONT_COLOR_INDEX = 80;

		// Token: 0x04000BAE RID: 2990
		private static int OFFSet_OPTION_FLAGS = 88;

		// Token: 0x04000BAF RID: 2991
		private static int OFFSet_ESCAPEMENT_TYPE_MODIFIED = 92;

		// Token: 0x04000BB0 RID: 2992
		private static int OFFSet_UNDERLINE_TYPE_MODIFIED = 96;

		// Token: 0x04000BB1 RID: 2993
		private static int OFFSet_FONT_WEIGHT_MODIFIED = 100;

		// Token: 0x04000BB2 RID: 2994
		private static int OFFSet_NOT_USED1 = 104;

		// Token: 0x04000BB3 RID: 2995
		private static int OFFSet_NOT_USED2 = 108;

		// Token: 0x04000BB4 RID: 2996
		private static int OFFSet_NOT_USED3 = 112;

		// Token: 0x04000BB5 RID: 2997
		private static int OFFSet_FONT_FORMATING_END = 116;

		// Token: 0x04000BB6 RID: 2998
		private static int RAW_DATA_SIZE = 118;

		// Token: 0x04000BB7 RID: 2999
		public static int FONT_CELL_HEIGHT_PRESERVED = -1;

		// Token: 0x04000BB8 RID: 3000
		private static BitField posture = BitFieldFactory.GetInstance(2);

		// Token: 0x04000BB9 RID: 3001
		private static BitField outline = BitFieldFactory.GetInstance(8);

		// Token: 0x04000BBA RID: 3002
		private static BitField shadow = BitFieldFactory.GetInstance(16);

		// Token: 0x04000BBB RID: 3003
		private static BitField cancellation = BitFieldFactory.GetInstance(128);

		// Token: 0x04000BBC RID: 3004
		private static BitField styleModified = BitFieldFactory.GetInstance(2);

		// Token: 0x04000BBD RID: 3005
		private static BitField outlineModified = BitFieldFactory.GetInstance(8);

		// Token: 0x04000BBE RID: 3006
		private static BitField shadowModified = BitFieldFactory.GetInstance(16);

		// Token: 0x04000BBF RID: 3007
		private static BitField cancellationModified = BitFieldFactory.GetInstance(128);
	}
}
