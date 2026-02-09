using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Function;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000029 RID: 41
	public class FuncVarPtg : AbstractFunctionPtg
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00004A3C File Offset: 0x00002C3C
		public FuncVarPtg(LittleEndianInput in1)
		{
			this.field_1_num_args = (byte)in1.ReadByte();
			this.field_2_fnc_index = in1.ReadShort();
			FunctionMetadata functionByIndex = FunctionMetadataRegistry.GetFunctionByIndex((int)this.field_2_fnc_index);
			if (functionByIndex == null)
			{
				this.returnClass = 32;
				this.paramClass = new byte[]
				{
					32
				};
				return;
			}
			this.returnClass = functionByIndex.ReturnClassCode;
			this.paramClass = functionByIndex.ParameterClassCodes;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00004AAC File Offset: 0x00002CAC
		public FuncVarPtg(string pName, byte pNumOperands)
		{
			this.field_1_num_args = pNumOperands;
			this.field_2_fnc_index = AbstractFunctionPtg.LookupIndex(pName);
			FunctionMetadata functionByIndex = FunctionMetadataRegistry.GetFunctionByIndex((int)this.field_2_fnc_index);
			if (functionByIndex == null)
			{
				this.returnClass = 32;
				this.paramClass = new byte[]
				{
					32
				};
				return;
			}
			this.returnClass = functionByIndex.ReturnClassCode;
			this.paramClass = functionByIndex.ParameterClassCodes;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00004B15 File Offset: 0x00002D15
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(34 + base.PtgClass));
			out1.WriteByte((int)this.field_1_num_args);
			out1.WriteShort((int)this.field_2_fnc_index);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00004B3E File Offset: 0x00002D3E
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 34 + base.PtgClass;
			array[offset + 1] = this.field_1_num_args;
			LittleEndian.PutShort(array, offset + 2, this.field_2_fnc_index);
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00004B67 File Offset: 0x00002D67
		public override int NumberOfOperands
		{
			get
			{
				return (int)this.field_1_num_args;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00004B6F File Offset: 0x00002D6F
		public override int Size
		{
			get
			{
				return FuncVarPtg.SIZE;
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00004B78 File Offset: 0x00002D78
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(base.LookupName(this.field_2_fnc_index));
			stringBuilder.Append(" nArgs=").Append(this.field_1_num_args);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040000CF RID: 207
		public const byte sid = 34;

		// Token: 0x040000D0 RID: 208
		private static int SIZE = 4;
	}
}
