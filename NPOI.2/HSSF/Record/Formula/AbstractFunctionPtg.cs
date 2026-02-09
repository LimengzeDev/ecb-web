using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Function;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000028 RID: 40
	[Serializable]
	public abstract class AbstractFunctionPtg : OperationPtg
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00004813 File Offset: 0x00002A13
		public override bool IsBaseToken
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00004818 File Offset: 0x00002A18
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.field_2_fnc_index).Append(" ").Append(this.field_1_num_args);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000487D File Offset: 0x00002A7D
		public short GetFunctionIndex()
		{
			return this.field_2_fnc_index;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00004885 File Offset: 0x00002A85
		public string Name
		{
			get
			{
				return this.LookupName(this.field_2_fnc_index);
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00004893 File Offset: 0x00002A93
		public bool IsExternalFunction
		{
			get
			{
				return this.field_2_fnc_index == AbstractFunctionPtg.FUNCTION_INDEX_EXTERNAL;
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000048A2 File Offset: 0x00002AA2
		public override string ToFormulaString()
		{
			return this.Name;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000048AC File Offset: 0x00002AAC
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

		// Token: 0x06000165 RID: 357 RVA: 0x000048F8 File Offset: 0x00002AF8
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

		// Token: 0x06000166 RID: 358 RVA: 0x00004940 File Offset: 0x00002B40
		public static bool IsInternalFunctionName(string name)
		{
			short num = FunctionMetadataRegistry.LookupIndexByName(name.ToUpper());
			return num >= 0;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00004960 File Offset: 0x00002B60
		public static bool IsBuiltInFunctionName(string name)
		{
			short num = FunctionMetadataRegistry.LookupIndexByName(name.ToUpper());
			return num >= 0;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00004980 File Offset: 0x00002B80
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

		// Token: 0x06000169 RID: 361 RVA: 0x000049C8 File Offset: 0x00002BC8
		protected static short LookupIndex(string name)
		{
			short num = FunctionMetadataRegistry.LookupIndexByName(name.ToUpper());
			if (num < 0)
			{
				return AbstractFunctionPtg.FUNCTION_INDEX_EXTERNAL;
			}
			return num;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000049EC File Offset: 0x00002BEC
		public override byte DefaultOperandClass
		{
			get
			{
				return this.returnClass;
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000049F4 File Offset: 0x00002BF4
		public byte GetParameterClass(int index)
		{
			if (index >= this.paramClass.Length)
			{
				return this.paramClass[this.paramClass.Length - 1];
			}
			return this.paramClass[index];
		}

		// Token: 0x040000C9 RID: 201
		public static string FUNCTION_NAME_IF = "IF";

		// Token: 0x040000CA RID: 202
		private static short FUNCTION_INDEX_EXTERNAL = 255;

		// Token: 0x040000CB RID: 203
		protected byte returnClass;

		// Token: 0x040000CC RID: 204
		protected byte[] paramClass;

		// Token: 0x040000CD RID: 205
		protected byte field_1_num_args;

		// Token: 0x040000CE RID: 206
		protected short field_2_fnc_index;
	}
}
