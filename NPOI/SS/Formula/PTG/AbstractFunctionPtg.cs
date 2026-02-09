using System;
using System.Text;
using NPOI.SS.Formula.Function;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004D4 RID: 1236
	[Serializable]
	public abstract class AbstractFunctionPtg : OperationPtg
	{
		// Token: 0x06002AF7 RID: 10999 RVA: 0x0008B460 File Offset: 0x00089660
		protected AbstractFunctionPtg(int functionIndex, int pReturnClass, byte[] paramTypes, int nParams)
		{
			this._numberOfArgs = (byte)nParams;
			this._functionIndex = (short)functionIndex;
			this.returnClass = (byte)pReturnClass;
			this.paramClass = paramTypes;
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x06002AF8 RID: 11000 RVA: 0x0008B488 File Offset: 0x00089688
		public override bool IsBaseToken
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x0008B48C File Offset: 0x0008968C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.LookupName(this._functionIndex));
			stringBuilder.Append(" nArgs=").Append(this._numberOfArgs);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06002AFA RID: 11002 RVA: 0x0008B4F9 File Offset: 0x000896F9
		public short FunctionIndex
		{
			get
			{
				return this._functionIndex;
			}
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06002AFB RID: 11003 RVA: 0x0008B501 File Offset: 0x00089701
		public override int NumberOfOperands
		{
			get
			{
				return (int)this._numberOfArgs;
			}
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06002AFC RID: 11004 RVA: 0x0008B509 File Offset: 0x00089709
		public string Name
		{
			get
			{
				return this.LookupName(this._functionIndex);
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x06002AFD RID: 11005 RVA: 0x0008B517 File Offset: 0x00089717
		public bool IsExternalFunction
		{
			get
			{
				return this._functionIndex == 255;
			}
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x0008B526 File Offset: 0x00089726
		public override string ToFormulaString()
		{
			return this.Name;
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x0008B530 File Offset: 0x00089730
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.IsExternalFunction)
			{
				stringBuilder.Append(operands[0]);
				AbstractFunctionPtg.AppendArgs(stringBuilder, 1, operands);
			}
			else
			{
				stringBuilder.Append(this.Name);
				AbstractFunctionPtg.AppendArgs(stringBuilder, 0, operands);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x0008B57C File Offset: 0x0008977C
		private static void AppendArgs(StringBuilder buf, int firstArgIx, string[] operands)
		{
			buf.Append('(');
			for (int i = firstArgIx; i < operands.Length; i++)
			{
				if (i > firstArgIx)
				{
					buf.Append(',');
				}
				buf.Append(operands[i]);
			}
			buf.Append(")");
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x0008B5C4 File Offset: 0x000897C4
		public static bool IsBuiltInFunctionName(string name)
		{
			short num = FunctionMetadataRegistry.LookupIndexByName(name.ToUpper());
			return num >= 0;
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x0008B5E4 File Offset: 0x000897E4
		protected string LookupName(short index)
		{
			if (index == 255)
			{
				return "#external#";
			}
			FunctionMetadata functionByIndex = FunctionMetadataRegistry.GetFunctionByIndex((int)index);
			if (functionByIndex == null)
			{
				throw new Exception("bad function index (" + index + ")");
			}
			return functionByIndex.Name;
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x0008B62C File Offset: 0x0008982C
		protected static short LookupIndex(string name)
		{
			short num = FunctionMetadataRegistry.LookupIndexByName(name.ToUpper());
			if (num < 0)
			{
				return 255;
			}
			return num;
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x06002B04 RID: 11012 RVA: 0x0008B650 File Offset: 0x00089850
		public override byte DefaultOperandClass
		{
			get
			{
				return this.returnClass;
			}
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x0008B658 File Offset: 0x00089858
		public byte GetParameterClass(int index)
		{
			if (index >= this.paramClass.Length)
			{
				return this.paramClass[this.paramClass.Length - 1];
			}
			return this.paramClass[index];
		}

		// Token: 0x04001408 RID: 5128
		public const string FUNCTION_NAME_IF = "IF";

		// Token: 0x04001409 RID: 5129
		private const short FUNCTION_INDEX_EXTERNAL = 255;

		// Token: 0x0400140A RID: 5130
		protected byte returnClass;

		// Token: 0x0400140B RID: 5131
		protected byte[] paramClass;

		// Token: 0x0400140C RID: 5132
		protected byte _numberOfArgs;

		// Token: 0x0400140D RID: 5133
		protected short _functionIndex;
	}
}
