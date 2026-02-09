using System;
using NPOI.SS.Formula.Function;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F0 RID: 1264
	public class FuncVarPtg : AbstractFunctionPtg
	{
		// Token: 0x06002BBA RID: 11194 RVA: 0x0008D441 File Offset: 0x0008B641
		private FuncVarPtg(int functionIndex, int returnClass, byte[] paramClasses, int numArgs) : base(functionIndex, returnClass, paramClasses, numArgs)
		{
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x0008D44E File Offset: 0x0008B64E
		public static FuncVarPtg Create(ILittleEndianInput in1)
		{
			return FuncVarPtg.Create(in1.ReadByte(), (int)in1.ReadShort());
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x0008D461 File Offset: 0x0008B661
		public static FuncVarPtg Create(string pName, int numArgs)
		{
			return FuncVarPtg.Create(numArgs, (int)AbstractFunctionPtg.LookupIndex(pName));
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x0008D470 File Offset: 0x0008B670
		private static FuncVarPtg Create(int numArgs, int functionIndex)
		{
			FunctionMetadata functionByIndex = FunctionMetadataRegistry.GetFunctionByIndex(functionIndex);
			if (functionByIndex == null)
			{
				return new FuncVarPtg(functionIndex, 32, new byte[]
				{
					32
				}, numArgs);
			}
			return new FuncVarPtg(functionIndex, (int)functionByIndex.ReturnClassCode, functionByIndex.ParameterClassCodes, numArgs);
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x0008D4B1 File Offset: 0x0008B6B1
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(34 + base.PtgClass));
			out1.WriteByte((int)this._numberOfArgs);
			out1.WriteShort((int)this._functionIndex);
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06002BBF RID: 11199 RVA: 0x0008D4DA File Offset: 0x0008B6DA
		public override int Size
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x0400146E RID: 5230
		public const byte sid = 34;

		// Token: 0x0400146F RID: 5231
		private const int SIZE = 4;

		// Token: 0x04001470 RID: 5232
		public static readonly OperationPtg SUM = FuncVarPtg.Create("SUM", 1);
	}
}
