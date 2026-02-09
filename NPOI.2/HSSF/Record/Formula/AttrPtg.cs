using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000181 RID: 385
	public class AttrPtg : ControlPtg
	{
		// Token: 0x06000E2C RID: 3628 RVA: 0x0002460F File Offset: 0x0002280F
		public AttrPtg()
		{
			this._jumpTable = null;
			this._chooseFuncOffset = -1;
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x00024628 File Offset: 0x00022828
		public AttrPtg(LittleEndianInput in1)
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

		// Token: 0x06000E2E RID: 3630 RVA: 0x000246A3 File Offset: 0x000228A3
		private AttrPtg(int options, int data, int[] jt, int chooseFuncOffset)
		{
			this.field_1_options = (byte)options;
			this.field_2_data = (short)data;
			this._jumpTable = jt;
			this._chooseFuncOffset = chooseFuncOffset;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x000246CC File Offset: 0x000228CC
		public static AttrPtg CreateSpace(int type, int count)
		{
			int data = (type & 255) | (count << 8 & 65535);
			return new AttrPtg(AttrPtg.space.Set(0), data, null, -1);
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000246FE File Offset: 0x000228FE
		public static AttrPtg CreateIf(int dist)
		{
			return new AttrPtg(AttrPtg.optiIf.Set(0), dist, null, -1);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00024713 File Offset: 0x00022913
		public static AttrPtg CreateSkip(int dist)
		{
			return new AttrPtg(AttrPtg.optiSkip.Set(0), dist, null, -1);
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x00024728 File Offset: 0x00022928
		public bool IsSemiVolatile
		{
			get
			{
				return AttrPtg.semiVolatile.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x0002473A File Offset: 0x0002293A
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x0002474C File Offset: 0x0002294C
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

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x00024765 File Offset: 0x00022965
		public bool IsOptimizedChoose
		{
			get
			{
				return AttrPtg.optiChoose.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00024777 File Offset: 0x00022977
		// (set) Token: 0x06000E37 RID: 3639 RVA: 0x00024789 File Offset: 0x00022989
		public bool IsSum
		{
			get
			{
				return AttrPtg.sum.IsSet((int)this.field_1_options);
			}
			set
			{
				this.field_1_options = AttrPtg.sum.SetByteBoolean(this.field_1_options, value);
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x000247A2 File Offset: 0x000229A2
		public bool IsBaxcel
		{
			get
			{
				return AttrPtg.baxcel.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x000247B4 File Offset: 0x000229B4
		public bool IsSpace
		{
			get
			{
				return AttrPtg.space.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x000247C6 File Offset: 0x000229C6
		public bool IsSkip
		{
			get
			{
				return AttrPtg.optiSkip.IsSet((int)this.field_1_options);
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x000247D8 File Offset: 0x000229D8
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x000247E0 File Offset: 0x000229E0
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

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x000247E9 File Offset: 0x000229E9
		public int[] JumpTable
		{
			get
			{
				return (int[])this._jumpTable.Clone();
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x000247FB File Offset: 0x000229FB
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

		// Token: 0x06000E3F RID: 3647 RVA: 0x00024818 File Offset: 0x00022A18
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

		// Token: 0x06000E40 RID: 3648 RVA: 0x0002494C File Offset: 0x00022B4C
		public override void Write(LittleEndianOutput out1)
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

		// Token: 0x06000E41 RID: 3649 RVA: 0x000249B0 File Offset: 0x00022BB0
		public override void WriteBytes(byte[] array, int offset)
		{
			LittleEndian.PutByte(array, offset, 25);
			LittleEndian.PutByte(array, offset + 1, (int)this.field_1_options);
			LittleEndian.PutShort(array, offset + 2, this.field_2_data);
			int[] jumpTable = this._jumpTable;
			if (jumpTable != null)
			{
				int num = offset + 4;
				LittleEndian.PutUShort(array, num, this._chooseFuncOffset);
				num += 2;
				for (int i = 0; i < jumpTable.Length; i++)
				{
					LittleEndian.PutUShort(array, num, jumpTable[i]);
					num += 2;
				}
				LittleEndian.PutUShort(array, num, this._chooseFuncOffset);
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x00024A2C File Offset: 0x00022C2C
		public override int Size
		{
			get
			{
				if (this._jumpTable != null)
				{
					return AttrPtg.SIZE + (this._jumpTable.Length + 1) * 2;
				}
				return AttrPtg.SIZE;
			}
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x00024A50 File Offset: 0x00022C50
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

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x00024AD7 File Offset: 0x00022CD7
		public int NumberOfOperands
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x00024ADA File Offset: 0x00022CDA
		public int Type
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x00024AE0 File Offset: 0x00022CE0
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
			if (AttrPtg.sum.IsSet((int)this.field_1_options))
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

		// Token: 0x06000E47 RID: 3655 RVA: 0x00024B9C File Offset: 0x00022D9C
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

		// Token: 0x0400056C RID: 1388
		public const byte sid = 25;

		// Token: 0x0400056D RID: 1389
		private static int SIZE = 4;

		// Token: 0x0400056E RID: 1390
		private byte field_1_options;

		// Token: 0x0400056F RID: 1391
		private short field_2_data;

		// Token: 0x04000570 RID: 1392
		private int[] _jumpTable;

		// Token: 0x04000571 RID: 1393
		private int _chooseFuncOffset;

		// Token: 0x04000572 RID: 1394
		private static BitField semiVolatile = BitFieldFactory.GetInstance(1);

		// Token: 0x04000573 RID: 1395
		private static BitField optiIf = BitFieldFactory.GetInstance(2);

		// Token: 0x04000574 RID: 1396
		private static BitField optiChoose = BitFieldFactory.GetInstance(4);

		// Token: 0x04000575 RID: 1397
		private static BitField optiSkip = BitFieldFactory.GetInstance(8);

		// Token: 0x04000576 RID: 1398
		private static BitField sum = BitFieldFactory.GetInstance(16);

		// Token: 0x04000577 RID: 1399
		private static BitField baxcel = BitFieldFactory.GetInstance(32);

		// Token: 0x04000578 RID: 1400
		private static BitField space = BitFieldFactory.GetInstance(64);

		// Token: 0x04000579 RID: 1401
		public static AttrPtg SUM = new AttrPtg(16, 0, null, -1);

		// Token: 0x02000182 RID: 386
		public class SpaceType
		{
			// Token: 0x0400057A RID: 1402
			public static int SPACE_BEFORE = 0;

			// Token: 0x0400057B RID: 1403
			public static int CR_BEFORE = 1;

			// Token: 0x0400057C RID: 1404
			public static int SPACE_BEFORE_OPEN_PAREN = 2;

			// Token: 0x0400057D RID: 1405
			public static int CR_BEFORE_OPEN_PAREN = 3;

			// Token: 0x0400057E RID: 1406
			public static int SPACE_BEFORE_CLOSE_PAREN = 4;

			// Token: 0x0400057F RID: 1407
			public static int CR_BEFORE_CLOSE_PAREN = 5;

			// Token: 0x04000580 RID: 1408
			public static int SPACE_AFTER_EQUALITY = 6;
		}
	}
}
