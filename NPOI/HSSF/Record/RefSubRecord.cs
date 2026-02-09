using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200025B RID: 603
	public class RefSubRecord
	{
		// Token: 0x06001630 RID: 5680 RVA: 0x00050074 File Offset: 0x0004E274
		public void AdjustIndex(int offset)
		{
			this._firstSheetIndex += offset;
			this._lastSheetIndex += offset;
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x00050092 File Offset: 0x0004E292
		public RefSubRecord(int extBookIndex, int firstSheetIndex, int lastSheetIndex)
		{
			this._extBookIndex = extBookIndex;
			this._firstSheetIndex = firstSheetIndex;
			this._lastSheetIndex = lastSheetIndex;
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x000500AF File Offset: 0x0004E2AF
		public RefSubRecord(RecordInputStream in1) : this((int)in1.ReadShort(), (int)in1.ReadShort(), (int)in1.ReadShort())
		{
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x000500C9 File Offset: 0x0004E2C9
		public int ExtBookIndex
		{
			get
			{
				return this._extBookIndex;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x000500D1 File Offset: 0x0004E2D1
		public int FirstSheetIndex
		{
			get
			{
				return this._firstSheetIndex;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x000500D9 File Offset: 0x0004E2D9
		public int LastSheetIndex
		{
			get
			{
				return this._lastSheetIndex;
			}
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x000500E4 File Offset: 0x0004E2E4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("extBook=").Append(this._extBookIndex);
			stringBuilder.Append(" firstSheet=").Append(this._firstSheetIndex);
			stringBuilder.Append(" lastSheet=").Append(this._lastSheetIndex);
			return stringBuilder.ToString();
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x00050142 File Offset: 0x0004E342
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._extBookIndex);
			out1.WriteShort(this._firstSheetIndex);
			out1.WriteShort(this._lastSheetIndex);
		}

		// Token: 0x04000D39 RID: 3385
		public const int ENCODED_SIZE = 6;

		// Token: 0x04000D3A RID: 3386
		private int _extBookIndex;

		// Token: 0x04000D3B RID: 3387
		private int _firstSheetIndex;

		// Token: 0x04000D3C RID: 3388
		private int _lastSheetIndex;
	}
}
