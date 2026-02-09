using System;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.XWPF.UserModel;

namespace NPOI.Util
{
	// Token: 0x020000DB RID: 219
	public static class EnumConverter
	{
		// Token: 0x06000BAB RID: 2987 RVA: 0x0002DC78 File Offset: 0x0002BE78
		public static ST_Jc ValueOf(ParagraphAlignment val)
		{
			switch (val)
			{
			case ParagraphAlignment.CENTER:
				return ST_Jc.center;
			case ParagraphAlignment.RIGHT:
				return ST_Jc.right;
			case ParagraphAlignment.BOTH:
				return ST_Jc.both;
			case ParagraphAlignment.MEDIUM_KASHIDA:
				return ST_Jc.mediumKashida;
			case ParagraphAlignment.DISTRIBUTE:
				return ST_Jc.distribute;
			case ParagraphAlignment.NUM_TAB:
				return ST_Jc.numTab;
			case ParagraphAlignment.HIGH_KASHIDA:
				return ST_Jc.highKashida;
			case ParagraphAlignment.LOW_KASHIDA:
				return ST_Jc.lowKashida;
			case ParagraphAlignment.THAI_DISTRIBUTE:
				return ST_Jc.thaiDistribute;
			default:
				return ST_Jc.left;
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0002DCCC File Offset: 0x0002BECC
		public static ParagraphAlignment ValueOf(ST_Jc val)
		{
			switch (val)
			{
			case ST_Jc.center:
				return ParagraphAlignment.CENTER;
			case ST_Jc.both:
				return ParagraphAlignment.BOTH;
			case ST_Jc.distribute:
				return ParagraphAlignment.DISTRIBUTE;
			}
			return ParagraphAlignment.LEFT;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0002DD00 File Offset: 0x0002BF00
		public static T ValueOf<T, F>(F val)
		{
			string name = Enum.GetName(val.GetType(), val);
			return (T)((object)Enum.Parse(typeof(T), name, true));
		}
	}
}
