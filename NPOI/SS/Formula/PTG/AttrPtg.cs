using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004E1 RID: 1249
	public class AttrPtg : ControlPtg
	{
		// Token: 0x06002B54 RID: 11092 RVA: 0x0008C0AE File Offset: 0x0008A2AE
		public AttrPtg()
		{
			this._jumpTable = null;
			this._chooseFuncOffset = -1;
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x0008C0C4 File Offset: 0x0008A2C4
		public AttrPtg(ILittleEndianInput in1)
		{
			this.field_1_options = (byte)in1.ReadByte();
			this.field_2_data = in1.ReadShort();
			if (this.IsOptimizedChoose)
			{
				int num = (int)this.field_2_data;
				int[] array = new int[num];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = in1.ReadUShort();
				}
				this._jumpTable = array;
				this._chooseFuncOffset = in1.ReadUShort();
				return;
			}
			this._jumpTable = null;
			this._chooseFuncOffset = -1;
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x0008C13F File Offset: 0x0008A33F
		private AttrPtg(int options, int data, int[] jt, int chooseFuncOffset)
		{
			this.field_1_options = (byte)options;
			this.field_2_data = (short)data;
			this._jumpTable = jt;
			this._chooseFuncOffset = chooseFuncOffset;
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x0008C168 File Offset: 0x0008A368
		public static AttrPtg CreateSpace(AttrPtg.SpaceType type, int count)
		{
			int data = (int)((type & (AttrPtg.SpaceType)255) | (AttrPtg.SpaceType)(count << 8 & 65535));
			return new AttrPtg(AttrPtg.space.Set(0), data, null, -1);
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x0008C19A File Offset: 0x0008A39A
		public static AttrPtg CreateIf(int dist)
		{
			return new AttrPtg(AttrPtg.optiIf.Set(0), dist, null, -1);
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x0008C1AF File Offset: 0x0008A3AF
		public static AttrPtg CreateSkip(int dist)
		{
			return new AttrPtg(AttrPtg.optiSkip.Set(0), dist, null, -1);
		}

		// Token: 0x06002B5A RID: 11098 RVA: 0x0008C1C4 File Offset: 0x0008A3C4
		public static AttrPtg GetSumSingle()
		{
			return new AttrPtg(AttrPtg.optiSum.Set(0), 0, null, -1);
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06002B5B RID: 11099 RVA: 0x0008C1D9 File Offset: 0x0008A3D9
		public bool IsSemiVolatile
		{
			get
			{
				return AttrPtg.semiVolatile.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06002B5C RID: 11100 RVA: 0x0008C1EB File Offset: 0x0008A3EB
		// (set) Token: 0x06002B5D RID: 11101 RVA: 0x0008C1FD File Offset: 0x0008A3FD
		public bool IsOptimizedIf
		{
			get
			{
				return AttrPtg.optiIf.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = AttrPtg.optiIf.SetByteBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06002B5E RID: 11102 RVA: 0x0008C216 File Offset: 0x0008A416
		public bool IsOptimizedChoose
		{
			get
			{
				return AttrPtg.optiChoose.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x06002B5F RID: 11103 RVA: 0x0008C228 File Offset: 0x0008A428
		// (set) Token: 0x06002B60 RID: 11104 RVA: 0x0008C23A File Offset: 0x0008A43A
		public bool IsSum
		{
			get
			{
				return AttrPtg.optiSum.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = AttrPtg.optiSum.SetByteBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06002B61 RID: 11105 RVA: 0x0008C253 File Offset: 0x0008A453
		public bool IsBaxcel
		{
			get
			{
				return AttrPtg.baxcel.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06002B62 RID: 11106 RVA: 0x0008C265 File Offset: 0x0008A465
		public bool IsSpace
		{
			get
			{
				return AttrPtg.space.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06002B63 RID: 11107 RVA: 0x0008C277 File Offset: 0x0008A477
		public bool IsSkip
		{
			get
			{
				return AttrPtg.optiSkip.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x0008C289 File Offset: 0x0008A489
		// (set) Token: 0x06002B65 RID: 11109 RVA: 0x0008C291 File Offset: 0x0008A491
		public short Data
		{
			get
			{
				return this.field_2_data;
			}
			set
			{
				this.field_2_data = value;
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06002B66 RID: 11110 RVA: 0x0008C29A File Offset: 0x0008A49A
		public int[] JumpTable
		{
			get
			{
				return (int[])this._jumpTable.Clone();
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06002B67 RID: 11111 RVA: 0x0008C2AC File Offset: 0x0008A4AC
		public int ChooseFuncOffset
		{
			get
			{
				if (this._jumpTable == null)
				{
					throw new InvalidOperationException("Not tAttrChoose");
				}
				return this._chooseFuncOffset;
			}
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x0008C2C8 File Offset: 0x0008A4C8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			if (this.IsSemiVolatile)
			{
				stringBuilder.Append("volatile ");
			}
			if (this.IsSpace)
			{
				stringBuilder.Append("space count=").Append(this.field_2_data >> 8 & 255);
				stringBuilder.Append(" type=").Append((int)(this.field_2_data & 255)).Append(" ");
			}
			if (this.IsOptimizedIf)
			{
				stringBuilder.Append("if dist=").Append(this.Data);
			}
			else if (this.IsOptimizedChoose)
			{
				stringBuilder.Append("choose nCases=").Append(this.Data);
			}
			else if (this.IsSkip)
			{
				stringBuilder.Append("skip dist=").Append(this.Data);
			}
			else if (this.IsSum)
			{
				stringBuilder.Append("sum ");
			}
			else if (this.IsBaxcel)
			{
				stringBuilder.Append("assign ");
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x0008C3FC File Offset: 0x0008A5FC
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(25 + base.PtgClass));
			out1.WriteByte((int)this.field_1_options);
			out1.WriteShort((int)this.field_2_data);
			int[] jumpTable = this._jumpTable;
			if (jumpTable != null)
			{
				for (int i = 0; i < jumpTable.Length; i++)
				{
					out1.WriteShort(jumpTable[i]);
				}
				out1.WriteShort(this._chooseFuncOffset);
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06002B6A RID: 11114 RVA: 0x0008C45D File Offset: 0x0008A65D
		public override int Size
		{
			get
			{
				if (this._jumpTable != null)
				{
					return 4 + (this._jumpTable.Length + 1) * 2;
				}
				return 4;
			}
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x0008C478 File Offset: 0x0008A678
		public string ToFormulaString(string[] operands)
		{
			if (AttrPtg.space.IsSet((int)this.field_1_options))
			{
				return operands[0];
			}
			if (AttrPtg.optiIf.IsSet((int)this.field_1_options))
			{
				return this.ToFormulaString() + "(" + operands[0] + ")";
			}
			if (AttrPtg.optiSkip.IsSet((int)this.field_1_options))
			{
				return this.ToFormulaString() + operands[0];
			}
			return this.ToFormulaString() + "(" + operands[0] + ")";
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06002B6C RID: 11116 RVA: 0x0008C4FF File Offset: 0x0008A6FF
		public int NumberOfOperands
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06002B6D RID: 11117 RVA: 0x0008C502 File Offset: 0x0008A702
		public int Type
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x0008C508 File Offset: 0x0008A708
		public override string ToFormulaString()
		{
			if (AttrPtg.semiVolatile.IsSet((int)this.field_1_options))
			{
				return "ATTR(semiVolatile)";
			}
			if (AttrPtg.optiIf.IsSet((int)this.field_1_options))
			{
				return "IF";
			}
			if (AttrPtg.optiChoose.IsSet((int)this.field_1_options))
			{
				return "CHOOSE";
			}
			if (AttrPtg.optiSkip.IsSet((int)this.field_1_options))
			{
				return "";
			}
			if (AttrPtg.optiSum.IsSet((int)this.field_1_options))
			{
				return "SUM";
			}
			if (AttrPtg.baxcel.IsSet((int)this.field_1_options))
			{
				return "ATTR(baxcel)";
			}
			if (AttrPtg.space.IsSet((int)this.field_1_options))
			{
				return "";
			}
			return "UNKNOWN ATTRIBUTE";
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x0008C5C4 File Offset: 0x0008A7C4
		public override object Clone()
		{
			int[] jt;
			if (this._jumpTable == null)
			{
				jt = null;
			}
			else
			{
				jt = (int[])this._jumpTable.Clone();
			}
			return new AttrPtg((int)this.field_1_options, (int)this.field_2_data, jt, this._chooseFuncOffset);
		}

		// Token: 0x0400142C RID: 5164
		public const byte sid = 25;

		// Token: 0x0400142D RID: 5165
		private const int SIZE = 4;

		// Token: 0x0400142E RID: 5166
		private byte field_1_options;

		// Token: 0x0400142F RID: 5167
		private short field_2_data;

		// Token: 0x04001430 RID: 5168
		private int[] _jumpTable;

		// Token: 0x04001431 RID: 5169
		private int _chooseFuncOffset;

		// Token: 0x04001432 RID: 5170
		private static BitField semiVolatile = BitFieldFactory.GetInstance(1);

		// Token: 0x04001433 RID: 5171
		private static BitField optiIf = BitFieldFactory.GetInstance(2);

		// Token: 0x04001434 RID: 5172
		private static BitField optiChoose = BitFieldFactory.GetInstance(4);

		// Token: 0x04001435 RID: 5173
		private static BitField optiSkip = BitFieldFactory.GetInstance(8);

		// Token: 0x04001436 RID: 5174
		private static BitField optiSum = BitFieldFactory.GetInstance(16);

		// Token: 0x04001437 RID: 5175
		private static BitField baxcel = BitFieldFactory.GetInstance(32);

		// Token: 0x04001438 RID: 5176
		private static BitField space = BitFieldFactory.GetInstance(64);

		// Token: 0x04001439 RID: 5177
		public static readonly AttrPtg SUM = new AttrPtg(16, 0, null, -1);

		// Token: 0x020004E2 RID: 1250
		public enum SpaceType
		{
			// Token: 0x0400143B RID: 5179
			SpaceBefore,
			// Token: 0x0400143C RID: 5180
			CrBefore,
			// Token: 0x0400143D RID: 5181
			SpaceBeforeOpenParen,
			// Token: 0x0400143E RID: 5182
			CrBeforeOpenParen,
			// Token: 0x0400143F RID: 5183
			SpaceBeforeCloseParen,
			// Token: 0x04001440 RID: 5184
			CrBeforeCloseParen,
			// Token: 0x04001441 RID: 5185
			SpaceAfterEquality
		}
	}
}
