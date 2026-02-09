using System;
using NPOI.SS.Formula.Function;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004EF RID: 1263
	[Serializable]
	public class FuncPtg : AbstractFunctionPtg
	{
		// Token: 0x06002BB5 RID: 11189 RVA: 0x0008D3C0 File Offset: 0x0008B5C0
		public static FuncPtg Create(ILittleEndianInput in1)
		{
			return FuncPtg.Create(in1.ReadUShort());
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x0008D3CD File Offset: 0x0008B5CD
		private FuncPtg(int funcIndex, FunctionMetadata fm) : base(funcIndex, (int)fm.ReturnClassCode, fm.ParameterClassCodes, fm.MinParams)
		{
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x0008D3E8 File Offset: 0x0008B5E8
		public static FuncPtg Create(int functionIndex)
		{
			FunctionMetadata functionByIndex = FunctionMetadataRegistry.GetFunctionByIndex(functionIndex);
			if (functionByIndex == null)
			{
				throw new Exception("Invalid built-in function index (" + functionIndex + ")");
			}
			return new FuncPtg(functionIndex, functionByIndex);
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x0008D421 File Offset: 0x0008B621
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(33 + base.PtgClass));
			out1.WriteShort((int)this._functionIndex);
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x0008D43E File Offset: 0x0008B63E
		public override int Size
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x0400146C RID: 5228
		public const byte sid = 33;

		// Token: 0x0400146D RID: 5229
		public const int SIZE = 3;
	}
}
