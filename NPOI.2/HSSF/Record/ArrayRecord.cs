using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000187 RID: 391
	public class ArrayRecord : SharedValueRecordBase
	{
		// Token: 0x06000E7A RID: 3706 RVA: 0x000251B0 File Offset: 0x000233B0
		public ArrayRecord(RecordInputStream in1) : base(in1)
		{
			this._options = in1.ReadUShort();
			this._field3notUsed = in1.ReadInt();
			int encodedTokenLen = in1.ReadUShort();
			int totalEncodedLen = in1.Available();
			this._formula = Formula.Read(encodedTokenLen, in1, totalEncodedLen);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x000251F8 File Offset: 0x000233F8
		public bool IsAlwaysRecalculate()
		{
			return (this._options & 1) != 0;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00025208 File Offset: 0x00023408
		public bool IsCalculateOnOpen()
		{
			return (this._options & 2) != 0;
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x00025218 File Offset: 0x00023418
		protected override int ExtraDataSize
		{
			get
			{
				return 6 + this._formula.EncodedSize;
			}
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00025227 File Offset: 0x00023427
		protected override void SerializeExtraData(LittleEndianOutput out1)
		{
			out1.WriteShort(this._options);
			out1.WriteInt(this._field3notUsed);
			this._formula.Serialize(out1);
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x0002524D File Offset: 0x0002344D
		public override short Sid
		{
			get
			{
				return 545;
			}
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00025254 File Offset: 0x00023454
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

		// Token: 0x0400058F RID: 1423
		public const short sid = 545;

		// Token: 0x04000590 RID: 1424
		private const int OPT_ALWAYS_RECALCULATE = 1;

		// Token: 0x04000591 RID: 1425
		private const int OPT_CALCULATE_ON_OPEN = 2;

		// Token: 0x04000592 RID: 1426
		private int _options;

		// Token: 0x04000593 RID: 1427
		private int _field3notUsed;

		// Token: 0x04000594 RID: 1428
		private Formula _formula;
	}
}
