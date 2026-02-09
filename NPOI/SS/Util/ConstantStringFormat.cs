using System;
using System.Globalization;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x02000560 RID: 1376
	public class ConstantStringFormat : FormatBase
	{
		// Token: 0x06002E22 RID: 11810 RVA: 0x000932E7 File Offset: 0x000914E7
		public ConstantStringFormat(string s)
		{
			this.str = s;
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x000932F6 File Offset: 0x000914F6
		public override string Format(object obj)
		{
			return this.str;
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x000932FE File Offset: 0x000914FE
		public override string Format(object obj, CultureInfo culture)
		{
			return this.str;
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x00093306 File Offset: 0x00091506
		public override StringBuilder Format(object obj, StringBuilder toAppendTo, CultureInfo culture)
		{
			return toAppendTo.Append(this.str);
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x00093314 File Offset: 0x00091514
		public override object ParseObject(string source, int pos)
		{
			return ConstantStringFormat.df.ParseObject(source, pos);
		}

		// Token: 0x04001733 RID: 5939
		private static DecimalFormat df = new DecimalFormat("##########");

		// Token: 0x04001734 RID: 5940
		private string str;
	}
}
