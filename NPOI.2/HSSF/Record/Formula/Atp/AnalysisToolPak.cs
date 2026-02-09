using System;
using System.Collections;
using NPOI.HSSF.Record.Formula.Functions;
using NPOI.HSSF.Record.Formula.Udf;

namespace NPOI.HSSF.Record.Formula.Atp
{
	// Token: 0x02000307 RID: 775
	public class AnalysisToolPak : UDFFinder
	{
		// Token: 0x06001C6E RID: 7278 RVA: 0x00050D3F File Offset: 0x0004EF3F
		private AnalysisToolPak()
		{
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x00050D47 File Offset: 0x0004EF47
		public override FreeRefFunction FindFunction(string name)
		{
			return (FreeRefFunction)AnalysisToolPak._functionsByName[name];
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x00050D5C File Offset: 0x0004EF5C
		private static Hashtable CreateFunctionsMap()
		{
			Hashtable hashtable = new Hashtable(100);
			AnalysisToolPak.r(hashtable, "ACCRINT", null);
			AnalysisToolPak.r(hashtable, "ACCRINTM", null);
			AnalysisToolPak.r(hashtable, "AMORDEGRC", null);
			AnalysisToolPak.r(hashtable, "AMORLINC", null);
			AnalysisToolPak.r(hashtable, "BESSELI", null);
			AnalysisToolPak.r(hashtable, "BESSELJ", null);
			AnalysisToolPak.r(hashtable, "BESSELK", null);
			AnalysisToolPak.r(hashtable, "BESSELY", null);
			AnalysisToolPak.r(hashtable, "BIN2DEC", null);
			AnalysisToolPak.r(hashtable, "BIN2HEX", null);
			AnalysisToolPak.r(hashtable, "BIN2OCT", null);
			AnalysisToolPak.r(hashtable, "CO MPLEX", null);
			AnalysisToolPak.r(hashtable, "CONVERT", null);
			AnalysisToolPak.r(hashtable, "COUPDAYBS", null);
			AnalysisToolPak.r(hashtable, "COUPDAYS", null);
			AnalysisToolPak.r(hashtable, "COUPDAYSNC", null);
			AnalysisToolPak.r(hashtable, "COUPNCD", null);
			AnalysisToolPak.r(hashtable, "COUPNUM", null);
			AnalysisToolPak.r(hashtable, "COUPPCD", null);
			AnalysisToolPak.r(hashtable, "CUMIPMT", null);
			AnalysisToolPak.r(hashtable, "CUMPRINC", null);
			AnalysisToolPak.r(hashtable, "DEC2BIN", null);
			AnalysisToolPak.r(hashtable, "DEC2HEX", null);
			AnalysisToolPak.r(hashtable, "DEC2OCT", null);
			AnalysisToolPak.r(hashtable, "DELTA", null);
			AnalysisToolPak.r(hashtable, "DISC", null);
			AnalysisToolPak.r(hashtable, "DOLLARDE", null);
			AnalysisToolPak.r(hashtable, "DOLLARFR", null);
			AnalysisToolPak.r(hashtable, "DURATION", null);
			AnalysisToolPak.r(hashtable, "EDATE", null);
			AnalysisToolPak.r(hashtable, "EFFECT", null);
			AnalysisToolPak.r(hashtable, "EOMONTH", null);
			AnalysisToolPak.r(hashtable, "ERF", null);
			AnalysisToolPak.r(hashtable, "ERFC", null);
			AnalysisToolPak.r(hashtable, "FACTDOUBLE", null);
			AnalysisToolPak.r(hashtable, "FVSCHEDULE", null);
			AnalysisToolPak.r(hashtable, "GCD", null);
			AnalysisToolPak.r(hashtable, "GESTEP", null);
			AnalysisToolPak.r(hashtable, "HEX2BIN", null);
			AnalysisToolPak.r(hashtable, "HEX2DEC", null);
			AnalysisToolPak.r(hashtable, "HEX2OCT", null);
			AnalysisToolPak.r(hashtable, "IMABS", null);
			AnalysisToolPak.r(hashtable, "IMAGINARY", null);
			AnalysisToolPak.r(hashtable, "IMARGUMENT", null);
			AnalysisToolPak.r(hashtable, "IMCONJUGATE", null);
			AnalysisToolPak.r(hashtable, "IMCOS", null);
			AnalysisToolPak.r(hashtable, "IMDIV", null);
			AnalysisToolPak.r(hashtable, "IMEXP", null);
			AnalysisToolPak.r(hashtable, "IMLN", null);
			AnalysisToolPak.r(hashtable, "IMLOG10", null);
			AnalysisToolPak.r(hashtable, "IMLOG2", null);
			AnalysisToolPak.r(hashtable, "IMPOWER", null);
			AnalysisToolPak.r(hashtable, "IMPRODUCT", null);
			AnalysisToolPak.r(hashtable, "IMREAL", null);
			AnalysisToolPak.r(hashtable, "IMSIN", null);
			AnalysisToolPak.r(hashtable, "IMSQRT", null);
			AnalysisToolPak.r(hashtable, "IMSUB", null);
			AnalysisToolPak.r(hashtable, "IMSUM", null);
			AnalysisToolPak.r(hashtable, "INTRATE", null);
			AnalysisToolPak.r(hashtable, "ISEVEN", ParityFunction.IS_EVEN);
			AnalysisToolPak.r(hashtable, "ISODD", ParityFunction.IS_ODD);
			AnalysisToolPak.r(hashtable, "LCM", null);
			AnalysisToolPak.r(hashtable, "MDURATION", null);
			AnalysisToolPak.r(hashtable, "MROUND", null);
			AnalysisToolPak.r(hashtable, "MULTINOMIAL", null);
			AnalysisToolPak.r(hashtable, "NETWORKDAYS", null);
			AnalysisToolPak.r(hashtable, "NOMINAL", null);
			AnalysisToolPak.r(hashtable, "OCT2BIN", null);
			AnalysisToolPak.r(hashtable, "OCT2DEC", null);
			AnalysisToolPak.r(hashtable, "OCT2HEX", null);
			AnalysisToolPak.r(hashtable, "ODDFPRICE", null);
			AnalysisToolPak.r(hashtable, "ODDFYIELD", null);
			AnalysisToolPak.r(hashtable, "ODDLPRICE", null);
			AnalysisToolPak.r(hashtable, "ODDLYIELD", null);
			AnalysisToolPak.r(hashtable, "PRICE", null);
			AnalysisToolPak.r(hashtable, "PRICEDISC", null);
			AnalysisToolPak.r(hashtable, "PRICEMAT", null);
			AnalysisToolPak.r(hashtable, "QUOTIENT", null);
			AnalysisToolPak.r(hashtable, "RAND BETWEEN", null);
			AnalysisToolPak.r(hashtable, "RECEIVED", null);
			AnalysisToolPak.r(hashtable, "SERIESSUM", null);
			AnalysisToolPak.r(hashtable, "SQRTPI", null);
			AnalysisToolPak.r(hashtable, "TBILLEQ", null);
			AnalysisToolPak.r(hashtable, "TBILLPRICE", null);
			AnalysisToolPak.r(hashtable, "TBILLYIELD", null);
			AnalysisToolPak.r(hashtable, "WEEKNUM", null);
			AnalysisToolPak.r(hashtable, "WORKDAY", null);
			AnalysisToolPak.r(hashtable, "XIRR", null);
			AnalysisToolPak.r(hashtable, "XNPV", null);
			AnalysisToolPak.r(hashtable, "YEARFRAC", YearFrac.instance);
			AnalysisToolPak.r(hashtable, "YIELD", null);
			AnalysisToolPak.r(hashtable, "YIELDDISC", null);
			AnalysisToolPak.r(hashtable, "YIELDMAT", null);
			return hashtable;
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x000511DC File Offset: 0x0004F3DC
		private static void r(Hashtable m, string functionName, FreeRefFunction pFunc)
		{
			FreeRefFunction value = (pFunc == null) ? new NotImplemented(functionName) : pFunc;
			m[functionName] = value;
		}

		// Token: 0x04000D72 RID: 3442
		public static UDFFinder instance = new AnalysisToolPak();

		// Token: 0x04000D73 RID: 3443
		private static Hashtable _functionsByName = AnalysisToolPak.CreateFunctionsMap();
	}
}
