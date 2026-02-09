using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using NPOI.SS.Formula.Function;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Formula.Udf;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x020003C3 RID: 963
	public class AnalysisToolPak : UDFFinder
	{
		// Token: 0x06002684 RID: 9860 RVA: 0x0007B0E6 File Offset: 0x000792E6
		private AnalysisToolPak()
		{
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x0007B0EE File Offset: 0x000792EE
		public override FreeRefFunction FindFunction(string name)
		{
			if (name.StartsWith("_xlfn."))
			{
				name = name.Substring(6);
			}
			return (FreeRefFunction)AnalysisToolPak._functionsByName[name.ToUpper()];
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x0007B11C File Offset: 0x0007931C
		private static Hashtable CreateFunctionsMap()
		{
			Hashtable hashtable = new Hashtable(100);
			AnalysisToolPak.r(hashtable, "ACCRINT", null);
			AnalysisToolPak.r(hashtable, "ACCRINTM", null);
			AnalysisToolPak.r(hashtable, "AMORDEGRC", null);
			AnalysisToolPak.r(hashtable, "AMORLINC", null);
			AnalysisToolPak.r(hashtable, "AVERAGEIF", null);
			AnalysisToolPak.r(hashtable, "AVERAGEIFS", null);
			AnalysisToolPak.r(hashtable, "BAHTTEXT", null);
			AnalysisToolPak.r(hashtable, "BESSELI", null);
			AnalysisToolPak.r(hashtable, "BESSELJ", null);
			AnalysisToolPak.r(hashtable, "BESSELK", null);
			AnalysisToolPak.r(hashtable, "BESSELY", null);
			AnalysisToolPak.r(hashtable, "BIN2DEC", Bin2Dec.instance);
			AnalysisToolPak.r(hashtable, "BIN2HEX", null);
			AnalysisToolPak.r(hashtable, "BIN2OCT", null);
			AnalysisToolPak.r(hashtable, "COMPLEX", Complex.Instance);
			AnalysisToolPak.r(hashtable, "CONVERT", null);
			AnalysisToolPak.r(hashtable, "COUNTIFS", null);
			AnalysisToolPak.r(hashtable, "COUPDAYBS", null);
			AnalysisToolPak.r(hashtable, "COUPDAYS", null);
			AnalysisToolPak.r(hashtable, "COUPDAYSNC", null);
			AnalysisToolPak.r(hashtable, "COUPNCD", null);
			AnalysisToolPak.r(hashtable, "COUPNUM", null);
			AnalysisToolPak.r(hashtable, "COUPPCD", null);
			AnalysisToolPak.r(hashtable, "CUBEKPIMEMBER", null);
			AnalysisToolPak.r(hashtable, "CUBEMEMBER", null);
			AnalysisToolPak.r(hashtable, "CUBEMEMBERPROPERTY", null);
			AnalysisToolPak.r(hashtable, "CUBERANKEDMEMBER", null);
			AnalysisToolPak.r(hashtable, "CUBESET", null);
			AnalysisToolPak.r(hashtable, "CUBESETCOUNT", null);
			AnalysisToolPak.r(hashtable, "CUBEVALUE", null);
			AnalysisToolPak.r(hashtable, "CUMIPMT", null);
			AnalysisToolPak.r(hashtable, "CUMPRINC", null);
			AnalysisToolPak.r(hashtable, "DEC2BIN", Dec2Bin.instance);
			AnalysisToolPak.r(hashtable, "DEC2HEX", Dec2Hex.instance);
			AnalysisToolPak.r(hashtable, "DEC2OCT", null);
			AnalysisToolPak.r(hashtable, "DELTA", Delta.instance);
			AnalysisToolPak.r(hashtable, "DISC", null);
			AnalysisToolPak.r(hashtable, "DOLLARDE", null);
			AnalysisToolPak.r(hashtable, "DOLLARFR", null);
			AnalysisToolPak.r(hashtable, "DURATION", null);
			AnalysisToolPak.r(hashtable, "EDATE", EDate.Instance);
			AnalysisToolPak.r(hashtable, "EFFECT", null);
			AnalysisToolPak.r(hashtable, "EOMONTH", EOMonth.instance);
			AnalysisToolPak.r(hashtable, "ERF", null);
			AnalysisToolPak.r(hashtable, "ERFC", null);
			AnalysisToolPak.r(hashtable, "FACTDOUBLE", FactDouble.instance);
			AnalysisToolPak.r(hashtable, "FVSCHEDULE", null);
			AnalysisToolPak.r(hashtable, "GCD", null);
			AnalysisToolPak.r(hashtable, "GESTEP", null);
			AnalysisToolPak.r(hashtable, "HEX2BIN", null);
			AnalysisToolPak.r(hashtable, "HEX2DEC", Hex2Dec.instance);
			AnalysisToolPak.r(hashtable, "HEX2OCT", null);
			AnalysisToolPak.r(hashtable, "IFERROR", IfError.Instance);
			AnalysisToolPak.r(hashtable, "IMABS", null);
			AnalysisToolPak.r(hashtable, "IMAGINARY", Imaginary.instance);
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
			AnalysisToolPak.r(hashtable, "IMREAL", ImReal.instance);
			AnalysisToolPak.r(hashtable, "IMSIN", null);
			AnalysisToolPak.r(hashtable, "IMSQRT", null);
			AnalysisToolPak.r(hashtable, "IMSUB", null);
			AnalysisToolPak.r(hashtable, "IMSUM", null);
			AnalysisToolPak.r(hashtable, "INTRATE", null);
			AnalysisToolPak.r(hashtable, "ISEVEN", ParityFunction.IS_EVEN);
			AnalysisToolPak.r(hashtable, "ISODD", ParityFunction.IS_ODD);
			AnalysisToolPak.r(hashtable, "JIS", null);
			AnalysisToolPak.r(hashtable, "LCM", null);
			AnalysisToolPak.r(hashtable, "MDURATION", null);
			AnalysisToolPak.r(hashtable, "MROUND", MRound.Instance);
			AnalysisToolPak.r(hashtable, "MULTINOMIAL", null);
			AnalysisToolPak.r(hashtable, "NETWORKDAYS", NetworkdaysFunction.instance);
			AnalysisToolPak.r(hashtable, "NOMINAL", null);
			AnalysisToolPak.r(hashtable, "OCT2BIN", null);
			AnalysisToolPak.r(hashtable, "OCT2DEC", Oct2Dec.instance);
			AnalysisToolPak.r(hashtable, "OCT2HEX", null);
			AnalysisToolPak.r(hashtable, "ODDFPRICE", null);
			AnalysisToolPak.r(hashtable, "ODDFYIELD", null);
			AnalysisToolPak.r(hashtable, "ODDLPRICE", null);
			AnalysisToolPak.r(hashtable, "ODDLYIELD", null);
			AnalysisToolPak.r(hashtable, "PRICE", null);
			AnalysisToolPak.r(hashtable, "PRICEDISC", null);
			AnalysisToolPak.r(hashtable, "PRICEMAT", null);
			AnalysisToolPak.r(hashtable, "QUOTIENT", Quotient.instance);
			AnalysisToolPak.r(hashtable, "RANDBETWEEN", RandBetween.Instance);
			AnalysisToolPak.r(hashtable, "RECEIVED", null);
			AnalysisToolPak.r(hashtable, "RTD", null);
			AnalysisToolPak.r(hashtable, "SERIESSUM", null);
			AnalysisToolPak.r(hashtable, "SQRTPI", null);
			AnalysisToolPak.r(hashtable, "SUMIFS", Sumifs.instance);
			AnalysisToolPak.r(hashtable, "TBILLEQ", null);
			AnalysisToolPak.r(hashtable, "TBILLPRICE", null);
			AnalysisToolPak.r(hashtable, "TBILLYIELD", null);
			AnalysisToolPak.r(hashtable, "WEEKNUM", WeekNum.instance);
			AnalysisToolPak.r(hashtable, "WORKDAY", WorkdayFunction.instance);
			AnalysisToolPak.r(hashtable, "XIRR", null);
			AnalysisToolPak.r(hashtable, "XNPV", null);
			AnalysisToolPak.r(hashtable, "YEARFRAC", YearFrac.instance);
			AnalysisToolPak.r(hashtable, "YIELD", null);
			AnalysisToolPak.r(hashtable, "YIELDDISC", null);
			AnalysisToolPak.r(hashtable, "YIELDMAT", null);
			AnalysisToolPak.r(hashtable, "COUNTIFS", Countifs.instance);
			return hashtable;
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x0007B6B0 File Offset: 0x000798B0
		private static void r(Hashtable m, string functionName, FreeRefFunction pFunc)
		{
			FreeRefFunction value = (pFunc == null) ? new NotImplemented(functionName) : pFunc;
			m[functionName] = value;
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x0007B6D2 File Offset: 0x000798D2
		public static bool IsATPFunction(string name)
		{
			return AnalysisToolPak._functionsByName.ContainsKey(name);
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x0007B6E0 File Offset: 0x000798E0
		public static ReadOnlyCollection<string> GetSupportedFunctionNames()
		{
			AnalysisToolPak analysisToolPak = (AnalysisToolPak)AnalysisToolPak.instance;
			List<string> list = new List<string>();
			foreach (object obj in AnalysisToolPak._functionsByName.Keys)
			{
				string text = (string)obj;
				FreeRefFunction freeRefFunction = (FreeRefFunction)AnalysisToolPak._functionsByName[text];
				if (freeRefFunction != null && !(freeRefFunction is NotImplemented))
				{
					list.Add(text);
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x0007B774 File Offset: 0x00079974
		public static ReadOnlyCollection<string> GetNotSupportedFunctionNames()
		{
			AnalysisToolPak analysisToolPak = (AnalysisToolPak)AnalysisToolPak.instance;
			List<string> list = new List<string>();
			foreach (object obj in AnalysisToolPak._functionsByName.Keys)
			{
				string text = (string)obj;
				FreeRefFunction freeRefFunction = (FreeRefFunction)AnalysisToolPak._functionsByName[text];
				if (freeRefFunction != null && freeRefFunction is NotImplemented)
				{
					list.Add(text);
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x0007B808 File Offset: 0x00079A08
		public static void RegisterFunction(string name, FreeRefFunction func)
		{
			AnalysisToolPak analysisToolPak = (AnalysisToolPak)AnalysisToolPak.instance;
			if (!AnalysisToolPak.IsATPFunction(name))
			{
				FunctionMetadata functionByName = FunctionMetadataRegistry.GetFunctionByName(name);
				if (functionByName != null)
				{
					throw new ArgumentException(name + " is a built-in Excel function. Use FunctoinEval.RegisterFunction(String name, Function func) instead.");
				}
				throw new ArgumentException(name + " is not a function from the Excel Analysis Toolpack.");
			}
			else
			{
				FreeRefFunction freeRefFunction = analysisToolPak.FindFunction(name);
				if (freeRefFunction != null && !(freeRefFunction is NotImplemented))
				{
					throw new ArgumentException("POI already implememts " + name + ". You cannot override POI's implementations of Excel functions");
				}
				if (AnalysisToolPak._functionsByName.ContainsKey(name))
				{
					AnalysisToolPak._functionsByName[name] = func;
					return;
				}
				AnalysisToolPak._functionsByName.Add(name, func);
				return;
			}
		}

		// Token: 0x040012A2 RID: 4770
		public static UDFFinder instance = new AnalysisToolPak();

		// Token: 0x040012A3 RID: 4771
		private static Hashtable _functionsByName = AnalysisToolPak.CreateFunctionsMap();
	}
}
