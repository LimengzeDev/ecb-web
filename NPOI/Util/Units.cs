using System;

namespace NPOI.Util
{
	// Token: 0x020005A2 RID: 1442
	public class Units
	{
		// Token: 0x0600312A RID: 12586 RVA: 0x0009F814 File Offset: 0x0009DA14
		public static int ToEMU(double value)
		{
			return (int)Math.Round((double)Units.EMU_PER_POINT * value);
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x0009F824 File Offset: 0x0009DA24
		public static double ToPoints(long emu)
		{
			return (double)emu / (double)Units.EMU_PER_POINT;
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x0009F830 File Offset: 0x0009DA30
		public static double FixedPointToDecimal(int fixedPoint)
		{
			int num = fixedPoint >> 16;
			int num2 = fixedPoint & 65535;
			return (double)num + (double)num2 / 65536.0;
		}

		// Token: 0x0400184C RID: 6220
		public static int EMU_PER_PIXEL = 9525;

		// Token: 0x0400184D RID: 6221
		public static int EMU_PER_POINT = 12700;
	}
}
