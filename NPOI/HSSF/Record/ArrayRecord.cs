using System;
using System.Text;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001AF RID: 431
	public class ArrayRecord : SharedValueRecordBase
	{
		// Token: 0x06000E64 RID: 3684 RVA: 0x00038834 File Offset: 0x00036A34
		public ArrayRecord(RecordInputStream in1) : base(in1)
		{
			this._options = in1.ReadUShort();
			this._field3notUsed = in1.ReadInt();
			int encodedTokenLen = in1.ReadUShort();
			int totalEncodedLen = in1.Available();
			this._formula = Formula.Read(encodedTokenLen, in1, totalEncodedLen);
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0003887C File Offset: 0x00036A7C
		public ArrayRecord(Formula formula, CellRangeAddress8Bit range) : base(range)
		{
			this._options = 0;
			this._field3notUsed = 0;
			this._formula = formula;
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x0003889A File Offset: 0x00036A9A
		public bool IsAlwaysRecalculate
		{
			get
			{
				return (this._options & 1) != 0;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x000388AA File Offset: 0x00036AAA
		public bool IsCalculateOnOpen
		{
			get
			{
				return (this._options & 2) != 0;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x000388BA File Offset: 0x00036ABA
		public Ptg[] FormulaTokens
		{
			get
			{
				return this._formula.Tokens;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x000388C7 File Offset: 0x00036AC7
		protected override int ExtraDataSize
		{
			get
			{
				return 6 + this._formula.EncodedSize;
			}
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x000388D6 File Offset: 0x00036AD6
		protected override void SerializeExtraData(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._options);
			out1.WriteInt(this._field3notUsed);
			this._formula.Serialize(out1);
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x000388FC File Offset: 0x00036AFC
		public override short Sid
		{
			get
			{
				return 545;
			}
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00038904 File Offset: 0x00036B04
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append(" [ARRAY]\n");
			stringBuilder.Append(" range=").Append(base.Range.ToString()).Append("\n");
			stringBuilder.Append(" options=").Append(HexDump.ShortToHex(this._options)).Append("\n");
			stringBuilder.Append(" notUsed=").Append(HexDump.IntToHex(this._field3notUsed)).Append("\n");
			stringBuilder.Append(" formula:").Append("\n");
			foreach (Ptg ptg in this._formula.Tokens)
			{
				stringBuilder.Append(ptg.ToString()).Append(ptg.RVAType).Append("\n");
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00038A10 File Offset: 0x00036C10
		public override object Clone()
		{
			return new ArrayRecord(this._formula.Copy(), base.Range)
			{
				_options = this._options,
				_field3notUsed = this._field3notUsed
			};
		}

		// Token: 0x04000868 RID: 2152
		public const short sid = 545;

		// Token: 0x04000869 RID: 2153
		private const int OPT_ALWAYS_RECALCULATE = 1;

		// Token: 0x0400086A RID: 2154
		private const int OPT_CALCULATE_ON_OPEN = 2;

		// Token: 0x0400086B RID: 2155
		private int _options;

		// Token: 0x0400086C RID: 2156
		private int _field3notUsed;

		// Token: 0x0400086D RID: 2157
		private Formula _formula;
	}
}
