using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000A7 RID: 167
	public class Finance
	{
		// Token: 0x060003CD RID: 973 RVA: 0x0000ECB0 File Offset: 0x0000CEB0
		public static double PMT(double r, int nper, double pv, double fv, int type)
		{
			return -r * (pv * Math.Pow(1.0 + r, (double)nper) + fv) / ((1.0 + r * (double)type) * (Math.Pow(1.0 + r, (double)nper) - 1.0));
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000ED05 File Offset: 0x0000CF05
		public static double PMT(double r, int nper, double pv, double fv)
		{
			return Finance.PMT(r, nper, pv, fv, 0);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000ED11 File Offset: 0x0000CF11
		public static double PMT(double r, int nper, double pv)
		{
			return Finance.PMT(r, nper, pv, 0.0);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000ED24 File Offset: 0x0000CF24
		public static double IPMT(double r, int per, int nper, double pv, double fv, int type)
		{
			double num = Finance.FV(r, per - 1, Finance.PMT(r, nper, pv, fv, type), pv, type) * r;
			if (type == 1)
			{
				num /= 1.0 + r;
			}
			return num;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000ED60 File Offset: 0x0000CF60
		public static double IPMT(double r, int per, int nper, double pv, double fv)
		{
			return Finance.IPMT(r, per, nper, pv, fv, 0);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0000ED6E File Offset: 0x0000CF6E
		public static double IPMT(double r, int per, int nper, double pv)
		{
			return Finance.IPMT(r, per, nper, pv, 0.0);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000ED82 File Offset: 0x0000CF82
		public static double PPMT(double r, int per, int nper, double pv, double fv, int type)
		{
			return Finance.PMT(r, nper, pv, fv, type) - Finance.IPMT(r, per, nper, pv, fv, type);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000ED9E File Offset: 0x0000CF9E
		public static double PPMT(double r, int per, int nper, double pv, double fv)
		{
			return Finance.PMT(r, nper, pv, fv) - Finance.IPMT(r, per, nper, pv, fv);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000EDB6 File Offset: 0x0000CFB6
		public static double PPMT(double r, int per, int nper, double pv)
		{
			return Finance.PMT(r, nper, pv) - Finance.IPMT(r, per, nper, pv);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000EDCC File Offset: 0x0000CFCC
		public static double FV(double r, int nper, double pmt, double pv, int type)
		{
			return -(pv * Math.Pow(1.0 + r, (double)nper) + pmt * (1.0 + r * (double)type) * (Math.Pow(1.0 + r, (double)nper) - 1.0) / r);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000EE21 File Offset: 0x0000D021
		public static double FV(double r, int nper, double c, double pv)
		{
			return Finance.FV(r, nper, c, pv, 0);
		}
	}
}
