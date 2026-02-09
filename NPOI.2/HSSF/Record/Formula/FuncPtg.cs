using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Function;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000363 RID: 867
	[Serializable]
	public class FuncPtg : AbstractFunctionPtg
	{
		// Token: 0x0600202F RID: 8239 RVA: 0x0005D800 File Offset: 0x0005BA00
		public FuncPtg(LittleEndianInput in1)
		{
			this.field_2_fnc_index = in1.ReadShort();
			FunctionMetadata functionByIndex = FunctionMetadataRegistry.GetFunctionByIndex((int)this.field_2_fnc_index);
			if (functionByIndex == null)
			{
				throw new Exception("Invalid built-in function index (" + this.field_2_fnc_index + ")");
			}
			this.numParams = functionByIndex.MinParams;
			this.returnClass = functionByIndex.ReturnClassCode;
			this.paramClass = functionByIndex.ParameterClassCodes;
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x0005D874 File Offset: 0x0005BA74
		public FuncPtg(int functionIndex)
		{
			this.field_2_fnc_index = (short)functionIndex;
			FunctionMetadata functionByIndex = FunctionMetadataRegistry.GetFunctionByIndex(functionIndex);
			this.numParams = functionByIndex.MinParams;
			this.returnClass = functionByIndex.ReturnClassCode;
			this.paramClass = functionByIndex.ParameterClassCodes;
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x0005D8BA File Offset: 0x0005BABA
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(33 + base.PtgClass));
			out1.WriteShort((int)this.field_2_fnc_index);
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x0005D8D7 File Offset: 0x0005BAD7
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 33 + base.PtgClass;
			LittleEndian.PutShort(array, offset + 1, this.field_2_fnc_index);
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06002033 RID: 8243 RVA: 0x0005D8F5 File Offset: 0x0005BAF5
		public override int NumberOfOperands
		{
			get
			{
				return this.numParams;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06002034 RID: 8244 RVA: 0x0005D8FD File Offset: 0x0005BAFD
		public override int Size
		{
			get
			{
				return FuncPtg.SIZE;
			}
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x0005D904 File Offset: 0x0005BB04
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(base.LookupName(this.field_2_fnc_index));
			stringBuilder.Append(" nArgs=").Append(this.numParams);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000F7E RID: 3966
		public const byte sid = 33;

		// Token: 0x04000F7F RID: 3967
		public static int SIZE = 3;

		// Token: 0x04000F80 RID: 3968
		private int numParams;
	}
}
