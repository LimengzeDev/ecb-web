using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using NPOI.SS.Formula.Atp;
using NPOI.SS.Formula.Function;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003E0 RID: 992
	public abstract class FunctionEval
	{
		// Token: 0x06002729 RID: 10025
		public abstract Eval Evaluate(Eval[] evals, int srcCellRow, short srcCellCol);

		// Token: 0x0600272A RID: 10026 RVA: 0x0007D55D File Offset: 0x0007B75D
		private static FunctionMetadataRegistry GetInstance()
		{
			if (FunctionEval._instance == null)
			{
				FunctionEval._instance = FunctionMetadataReader.CreateRegistry();
			}
			return FunctionEval._instance;
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x0007D578 File Offset: 0x0007B778
		public static Function GetBasicFunction(int functionIndex)
		{
			if (functionIndex == 148 || functionIndex == 255)
			{
				return null;
			}
			Function function = FunctionEval.functions[functionIndex];
			if (function == null)
			{
				throw new NotImplementedException("FuncIx=" + functionIndex);
			}
			return function;
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x0007D5BC File Offset: 0x0007B7BC
		private static Function[] ProduceFunctions()
		{
			return new Function[]
			{
				new Count(),
				new If(),
				LogicalFunction.ISNA,
				LogicalFunction.ISERROR,
				AggregateFunction.SUM,
				AggregateFunction.AVERAGE,
				AggregateFunction.MIN,
				AggregateFunction.MAX,
				new Row(),
				new Column(),
				new Na(),
				new Npv(),
				AggregateFunction.STDEV,
				NumericFunction.DOLLAR,
				new Fixed(),
				NumericFunction.SIN,
				NumericFunction.COS,
				NumericFunction.TAN,
				NumericFunction.ATAN,
				new Pi(),
				NumericFunction.SQRT,
				NumericFunction.EXP,
				NumericFunction.LN,
				NumericFunction.LOG10,
				NumericFunction.ABS,
				NumericFunction.INT,
				NumericFunction.SIGN,
				NumericFunction.ROUND,
				new Lookup(),
				new Index(),
				new Rept(),
				TextFunction.MID,
				TextFunction.LEN,
				new Value(),
				new True(),
				new False(),
				new And(),
				new Or(),
				new Not(),
				NumericFunction.MOD,
				new NotImplementedFunction("DCOUNT"),
				new NotImplementedFunction("DSUM"),
				new NotImplementedFunction("DAVERAGE"),
				new DStarRunner(new DMin()),
				new NotImplementedFunction("DMAX"),
				new NotImplementedFunction("DSTDEV"),
				AggregateFunction.VAR,
				new NotImplementedFunction("DVAR"),
				TextFunction.TEXT,
				new NotImplementedFunction("LINEST"),
				new NotImplementedFunction("TREND"),
				new NotImplementedFunction("LOGEST"),
				new NotImplementedFunction("GROWTH"),
				new NotImplementedFunction("GOTO"),
				new NotImplementedFunction("HALT"),
				null,
				FinanceFunction.PV,
				FinanceFunction.FV,
				FinanceFunction.NPER,
				FinanceFunction.PMT,
				new Rate(),
				new Mirr(),
				new Irr(),
				new Rand(),
				new Match(),
				DateFunc.instance,
				new TimeFunc(),
				CalendarFieldFunction.DAY,
				CalendarFieldFunction.MONTH,
				CalendarFieldFunction.YEAR,
				WeekdayFunc.instance,
				CalendarFieldFunction.HOUR,
				CalendarFieldFunction.MINUTE,
				CalendarFieldFunction.SECOND,
				new Now(),
				new NotImplementedFunction("AREAS"),
				new Rows(),
				new Columns(),
				new Offset(),
				new NotImplementedFunction("ABSREF"),
				new NotImplementedFunction("RELREF"),
				new NotImplementedFunction("ARGUMENT"),
				TextFunction.SEARCH,
				new NotImplementedFunction("TRANSPOSE"),
				new NotImplementedFunction("ERROR"),
				new NotImplementedFunction("STEP"),
				new NotImplementedFunction("TYPE"),
				new NotImplementedFunction("ECHO"),
				new NotImplementedFunction("SetNAME"),
				new NotImplementedFunction("CALLER"),
				new NotImplementedFunction("DEREF"),
				new NotImplementedFunction("WINDOWS"),
				new NotImplementedFunction("SERIES"),
				new NotImplementedFunction("DOCUMENTS"),
				new NotImplementedFunction("ACTIVECELL"),
				new NotImplementedFunction("SELECTION"),
				new NotImplementedFunction("RESULT"),
				NumericFunction.ATAN2,
				NumericFunction.ASIN,
				NumericFunction.ACOS,
				new Choose(),
				new Hlookup(),
				new Vlookup(),
				new NotImplementedFunction("LINKS"),
				new NotImplementedFunction("INPUT"),
				LogicalFunction.ISREF,
				new NotImplementedFunction("GetFORMULA"),
				new NotImplementedFunction("GetNAME"),
				new NotImplementedFunction("SetVALUE"),
				NumericFunction.LOG,
				new NotImplementedFunction("EXEC"),
				TextFunction.CHAR,
				TextFunction.LOWER,
				TextFunction.UPPER,
				TextFunction.PROPER,
				TextFunction.LEFT,
				TextFunction.RIGHT,
				TextFunction.EXACT,
				TextFunction.TRIM,
				new Replace(),
				new Substitute(),
				new Code(),
				new NotImplementedFunction("NAMES"),
				new NotImplementedFunction("DIRECTORY"),
				TextFunction.FIND,
				new NotImplementedFunction("CELL"),
				LogicalFunction.ISERR,
				LogicalFunction.ISTEXT,
				LogicalFunction.ISNUMBER,
				LogicalFunction.ISBLANK,
				new T(),
				new NotImplementedFunction("N"),
				new NotImplementedFunction("FOPEN"),
				new NotImplementedFunction("FCLOSE"),
				new NotImplementedFunction("FSIZE"),
				new NotImplementedFunction("FReadLN"),
				new NotImplementedFunction("FRead"),
				new NotImplementedFunction("FWriteLN"),
				new NotImplementedFunction("FWrite"),
				new NotImplementedFunction("FPOS"),
				new NotImplementedFunction("DATEVALUE"),
				new NotImplementedFunction("TIMEVALUE"),
				new NotImplementedFunction("SLN"),
				new NotImplementedFunction("SYD"),
				new NotImplementedFunction("DDB"),
				new NotImplementedFunction("GetDEF"),
				new NotImplementedFunction("REFTEXT"),
				new NotImplementedFunction("TEXTREF"),
				null,
				new NotImplementedFunction("REGISTER"),
				new NotImplementedFunction("CALL"),
				new NotImplementedFunction("AddBAR"),
				new NotImplementedFunction("AddMENU"),
				new NotImplementedFunction("AddCOMMAND"),
				new NotImplementedFunction("ENABLECOMMAND"),
				new NotImplementedFunction("CHECKCOMMAND"),
				new NotImplementedFunction("RenameCOMMAND"),
				new NotImplementedFunction("SHOWBAR"),
				new NotImplementedFunction("DELETEMENU"),
				new NotImplementedFunction("DELETECOMMAND"),
				new NotImplementedFunction("GetCHARTITEM"),
				new NotImplementedFunction("DIALOGBOX"),
				TextFunction.CLEAN,
				new NotImplementedFunction("MDETERM"),
				new NotImplementedFunction("MINVERSE"),
				new NotImplementedFunction("MMULT"),
				new NotImplementedFunction("FILES"),
				new IPMT(),
				new PPMT(),
				new Counta(),
				new NotImplementedFunction("CANCELKEY"),
				null,
				null,
				null,
				null,
				new NotImplementedFunction("INITIATE"),
				new NotImplementedFunction("REQUEST"),
				new NotImplementedFunction("POKE"),
				new NotImplementedFunction("EXECUTE"),
				new NotImplementedFunction("TERMINATE"),
				new NotImplementedFunction("RESTART"),
				new NotImplementedFunction("HELP"),
				new NotImplementedFunction("GetBAR"),
				AggregateFunction.PRODUCT,
				NumericFunction.FACT,
				new NotImplementedFunction("GetCELL"),
				new NotImplementedFunction("GetWORKSPACE"),
				new NotImplementedFunction("GetWINDOW"),
				new NotImplementedFunction("GetDOCUMENT"),
				new NotImplementedFunction("DPRODUCT"),
				LogicalFunction.ISNONTEXT,
				new NotImplementedFunction("GetNOTE"),
				new NotImplementedFunction("NOTE"),
				new NotImplementedFunction("STDEVP"),
				AggregateFunction.VARP,
				new NotImplementedFunction("DSTDEVP"),
				new NotImplementedFunction("DVARP"),
				NumericFunction.TRUNC,
				LogicalFunction.ISLOGICAL,
				new NotImplementedFunction("DCOUNTA"),
				new NotImplementedFunction("DELETEBAR"),
				new NotImplementedFunction("UNREGISTER"),
				null,
				null,
				new NotImplementedFunction("USDOLLAR"),
				new NotImplementedFunction("FindB"),
				new NotImplementedFunction("SEARCHB"),
				new NotImplementedFunction("ReplaceB"),
				new NotImplementedFunction("LEFTB"),
				new NotImplementedFunction("RIGHTB"),
				new NotImplementedFunction("MIDB"),
				new NotImplementedFunction("LENB"),
				NumericFunction.ROUNDUP,
				NumericFunction.ROUNDDOWN,
				new NotImplementedFunction("ASC"),
				new NotImplementedFunction("DBCS"),
				new Rank(),
				null,
				null,
				new Address(),
				new Days360(),
				new Today(),
				new NotImplementedFunction("VDB"),
				null,
				null,
				null,
				null,
				AggregateFunction.MEDIAN,
				new Sumproduct(),
				NumericFunction.SINH,
				NumericFunction.COSH,
				NumericFunction.TANH,
				NumericFunction.ASINH,
				NumericFunction.ACOSH,
				NumericFunction.ATANH,
				new DStarRunner(new DGet()),
				new NotImplementedFunction("CreateOBJECT"),
				new NotImplementedFunction("VOLATILE"),
				new NotImplementedFunction("LASTERROR"),
				new NotImplementedFunction("CUSTOMUNDO"),
				new NotImplementedFunction("CUSTOMREPEAT"),
				new NotImplementedFunction("FORMULAConvert"),
				new NotImplementedFunction("GetLINKINFO"),
				new NotImplementedFunction("TEXTBOX"),
				new NotImplementedFunction("INFO"),
				new NotImplementedFunction("GROUP"),
				new NotImplementedFunction("GetOBJECT"),
				new NotImplementedFunction("DB"),
				new NotImplementedFunction("PAUSE"),
				null,
				new NotImplementedFunction("RESUME"),
				null,
				new NotImplementedFunction("FREQUENCY"),
				new NotImplementedFunction("AddTOOLBAR"),
				new NotImplementedFunction("DELETETOOLBAR"),
				null,
				new NotImplementedFunction("RESetTOOLBAR"),
				new NotImplementedFunction("EVALUATE"),
				new NotImplementedFunction("GetTOOLBAR"),
				new NotImplementedFunction("GetTOOL"),
				new NotImplementedFunction("SPELLINGCHECK"),
				new Errortype(),
				new NotImplementedFunction("APPTITLE"),
				new NotImplementedFunction("WINDOWTITLE"),
				new NotImplementedFunction("SAVETOOLBAR"),
				new NotImplementedFunction("ENABLETOOL"),
				new NotImplementedFunction("PRESSTOOL"),
				new NotImplementedFunction("REGISTERID"),
				new NotImplementedFunction("GetWORKBOOK"),
				AggregateFunction.AVEDEV,
				new NotImplementedFunction("BETADIST"),
				new NotImplementedFunction("GAMMALN"),
				new NotImplementedFunction("BETAINV"),
				new NotImplementedFunction("BINOMDIST"),
				new NotImplementedFunction("CHIDIST"),
				new NotImplementedFunction("CHIINV"),
				NumericFunction.COMBIN,
				new NotImplementedFunction("CONFIDENCE"),
				new NotImplementedFunction("CRITBINOM"),
				new Even(),
				new NotImplementedFunction("EXPONDIST"),
				new NotImplementedFunction("FDIST"),
				new NotImplementedFunction("FINV"),
				new NotImplementedFunction("FISHER"),
				new NotImplementedFunction("FISHERINV"),
				NumericFunction.FLOOR,
				new NotImplementedFunction("GAMMADIST"),
				new NotImplementedFunction("GAMMAINV"),
				NumericFunction.CEILING,
				new NotImplementedFunction("HYPGEOMDIST"),
				new NotImplementedFunction("LOGNORMDIST"),
				new NotImplementedFunction("LOGINV"),
				new NotImplementedFunction("NEGBINOMDIST"),
				new NotImplementedFunction("NORMDIST"),
				new NotImplementedFunction("NORMSDIST"),
				new NotImplementedFunction("NORMINV"),
				new NotImplementedFunction("NORMSINV"),
				new NotImplementedFunction("STANDARDIZE"),
				new Odd(),
				new NotImplementedFunction("PERMUT"),
				NumericFunction.POISSON,
				new NotImplementedFunction("TDIST"),
				new NotImplementedFunction("WEIBULL"),
				new Sumxmy2(),
				new Sumx2my2(),
				new Sumx2py2(),
				new NotImplementedFunction("CHITEST"),
				new NotImplementedFunction("CORREL"),
				new NotImplementedFunction("COVAR"),
				new NotImplementedFunction("FORECAST"),
				new NotImplementedFunction("FTEST"),
				new Intercept(),
				new NotImplementedFunction("PEARSON"),
				new NotImplementedFunction("RSQ"),
				new NotImplementedFunction("STEYX"),
				new Slope(),
				new NotImplementedFunction("TTEST"),
				new NotImplementedFunction("PROB"),
				AggregateFunction.DEVSQ,
				new NotImplementedFunction("GEOMEAN"),
				new NotImplementedFunction("HARMEAN"),
				AggregateFunction.SUMSQ,
				new NotImplementedFunction("KURT"),
				new NotImplementedFunction("SKEW"),
				new NotImplementedFunction("ZTEST"),
				AggregateFunction.LARGE,
				AggregateFunction.SMALL,
				new NotImplementedFunction("QUARTILE"),
				AggregateFunction.PERCENTILE,
				new NotImplementedFunction("PERCENTRANK"),
				new Mode(),
				new NotImplementedFunction("TRIMMEAN"),
				new NotImplementedFunction("TINV"),
				null,
				new NotImplementedFunction("MOVIECOMMAND"),
				new NotImplementedFunction("GetMOVIE"),
				TextFunction.CONCATENATE,
				NumericFunction.POWER,
				new NotImplementedFunction("PIVOTAddDATA"),
				new NotImplementedFunction("GetPIVOTTABLE"),
				new NotImplementedFunction("GetPIVOTFIELD"),
				new NotImplementedFunction("GetPIVOTITEM"),
				NumericFunction.RADIANS,
				NumericFunction.DEGREES,
				new Subtotal(),
				new Sumif(),
				new Countif(),
				new Countblank(),
				new NotImplementedFunction("SCENARIOGet"),
				new NotImplementedFunction("OPTIONSLISTSGet"),
				new NotImplementedFunction("IsPMT"),
				new NotImplementedFunction("DATEDIF"),
				new NotImplementedFunction("DATESTRING"),
				new NotImplementedFunction("NUMBERSTRING"),
				new Roman(),
				new NotImplementedFunction("OPENDIALOG"),
				new NotImplementedFunction("SAVEDIALOG"),
				new NotImplementedFunction("VIEWGet"),
				new NotImplementedFunction("GetPIVOTDATA"),
				new Hyperlink(),
				new NotImplementedFunction("PHONETIC"),
				new NotImplementedFunction("AVERAGEA"),
				new Maxa(),
				new Mina(),
				new NotImplementedFunction("STDEVPA"),
				new NotImplementedFunction("VARPA"),
				new NotImplementedFunction("STDEVA"),
				new NotImplementedFunction("VARA")
			};
		}

		// Token: 0x0600272D RID: 10029 RVA: 0x0007E8C8 File Offset: 0x0007CAC8
		public static void RegisterFunction(string name, Function func)
		{
			FunctionMetadata functionByName = FunctionMetadataRegistry.GetFunctionByName(name);
			if (functionByName == null)
			{
				if (AnalysisToolPak.IsATPFunction(name))
				{
					throw new ArgumentException(name + " is a function from the Excel Analysis Toolpack. Use AnalysisToolpack.RegisterFunction(String name, FreeRefFunction func) instead.");
				}
				throw new ArgumentException("Unknown function: " + name);
			}
			else
			{
				int index = functionByName.Index;
				if (FunctionEval.functions[index] is NotImplementedFunction)
				{
					FunctionEval.functions[index] = func;
					return;
				}
				throw new ArgumentException("POI already implememts " + name + ". You cannot override POI's implementations of Excel functions");
			}
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x0007E93C File Offset: 0x0007CB3C
		public static ReadOnlyCollection<string> GetSupportedFunctionNames()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < FunctionEval.functions.Length; i++)
			{
				Function function = FunctionEval.functions[i];
				FunctionMetadata functionByIndex = FunctionMetadataRegistry.GetFunctionByIndex(i);
				if (function != null && !(function is NotImplementedFunction))
				{
					list.Add(functionByIndex.Name);
				}
			}
			list.Add("INDIRECT");
			return list.AsReadOnly();
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x0007E998 File Offset: 0x0007CB98
		public static ReadOnlyCollection<string> GetNotSupportedFunctionNames()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < FunctionEval.functions.Length; i++)
			{
				Function function = FunctionEval.functions[i];
				if (function != null && function is NotImplementedFunction)
				{
					FunctionMetadata functionByIndex = FunctionMetadataRegistry.GetFunctionByIndex(i);
					list.Add(functionByIndex.Name);
				}
			}
			list.Remove("INDIRECT");
			return list.AsReadOnly();
		}

		// Token: 0x040012EC RID: 4844
		protected static Function[] functions = FunctionEval.ProduceFunctions();

		// Token: 0x040012ED RID: 4845
		private static FunctionMetadataRegistry _instance;

		// Token: 0x020003E1 RID: 993
		private class FunctionID
		{
			// Token: 0x040012EE RID: 4846
			public const int IF = 1;

			// Token: 0x040012EF RID: 4847
			public const int SUM = 4;

			// Token: 0x040012F0 RID: 4848
			public const int OFFSET = 78;

			// Token: 0x040012F1 RID: 4849
			public const int CHOOSE = 100;

			// Token: 0x040012F2 RID: 4850
			public const int INDIRECT = 148;

			// Token: 0x040012F3 RID: 4851
			public const int EXTERNAL_FUNC = 255;
		}
	}
}
