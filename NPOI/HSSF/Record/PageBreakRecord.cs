using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200026F RID: 623
	public class PageBreakRecord : StandardRecord
	{
		// Token: 0x06001731 RID: 5937 RVA: 0x000526F3 File Offset: 0x000508F3
		public PageBreakRecord()
		{
			this._breaks = new List<PageBreakRecord.Break>();
			this._breakMap = new Hashtable();
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x00052714 File Offset: 0x00050914
		public PageBreakRecord(RecordInputStream in1)
		{
			int num = (int)in1.ReadShort();
			this._breaks = new List<PageBreakRecord.Break>(num + 2);
			this._breakMap = new Hashtable();
			for (int i = 0; i < num; i++)
			{
				PageBreakRecord.Break @break = new PageBreakRecord.Break(in1);
				this._breaks.Add(@break);
				this._breakMap[@break.main] = @break;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06001733 RID: 5939 RVA: 0x0005277D File Offset: 0x0005097D
		public override short Sid
		{
			get
			{
				return this.sid;
			}
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x00052788 File Offset: 0x00050988
		public override void Serialize(ILittleEndianOutput out1)
		{
			int count = this._breaks.Count;
			out1.WriteShort(count);
			for (int i = 0; i < count; i++)
			{
				this._breaks[i].Serialize(out1);
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x000527C6 File Offset: 0x000509C6
		protected override int DataSize
		{
			get
			{
				return 2 + this._breaks.Count * 6;
			}
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x000527D7 File Offset: 0x000509D7
		public IEnumerator<PageBreakRecord.Break> GetBreaksEnumerator()
		{
			return this._breaks.GetEnumerator();
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x000527E4 File Offset: 0x000509E4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string str;
			string value;
			string value2;
			if (this.Sid == 27)
			{
				str = "HORIZONTALPAGEBREAK";
				value = "row";
				value2 = "col";
			}
			else
			{
				str = "VERTICALPAGEBREAK";
				value = "column";
				value2 = "row";
			}
			stringBuilder.Append("[" + str + "]").Append("\n");
			stringBuilder.Append("     .Sid        =").Append(this.Sid).Append("\n");
			stringBuilder.Append("     .num_breaks =").Append(this.NumBreaks).Append("\n");
			IEnumerator breaksEnumerator = this.GetBreaksEnumerator();
			for (int i = 0; i < this.NumBreaks; i++)
			{
				PageBreakRecord.Break @break = (PageBreakRecord.Break)breaksEnumerator.Current;
				stringBuilder.Append("     .").Append(value).Append(" (zero-based) =").Append(@break.main).Append("\n");
				stringBuilder.Append("     .").Append(value2).Append("From    =").Append(@break.subFrom).Append("\n");
				stringBuilder.Append("     .").Append(value2).Append("To      =").Append(@break.subTo).Append("\n");
			}
			stringBuilder.Append("[" + str + "]").Append("\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x00052978 File Offset: 0x00050B78
		public void AddBreak(int main, int subFrom, int subTo)
		{
			PageBreakRecord.Break @break = (PageBreakRecord.Break)this._breakMap[main];
			if (@break != null)
			{
				@break.main = main;
				@break.subFrom = subFrom;
				@break.subTo = subTo;
			}
			else
			{
				@break = new PageBreakRecord.Break(main, subFrom, subTo);
				this._breaks.Add(@break);
			}
			this._breakMap[main] = @break;
		}

		// Token: 0x06001739 RID: 5945 RVA: 0x000529E0 File Offset: 0x00050BE0
		public void RemoveBreak(int main)
		{
			PageBreakRecord.Break item = (PageBreakRecord.Break)this._breakMap[main];
			this._breaks.Remove(item);
			this._breakMap.Remove(main);
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x00052A24 File Offset: 0x00050C24
		public override int RecordSize
		{
			get
			{
				int count = this._breaks.Count;
				if (count < 1)
				{
					return 0;
				}
				return 4 + this.DataSize;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x00052A4B File Offset: 0x00050C4B
		public int NumBreaks
		{
			get
			{
				return this._breaks.Count;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x00052A58 File Offset: 0x00050C58
		public bool IsEmpty
		{
			get
			{
				return this._breaks.Count == 0;
			}
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x00052A68 File Offset: 0x00050C68
		public PageBreakRecord.Break GetBreak(int main)
		{
			return (PageBreakRecord.Break)this._breakMap[main];
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x00052A80 File Offset: 0x00050C80
		public int[] GetBreaks()
		{
			int numBreaks = this.NumBreaks;
			if (numBreaks < 1)
			{
				return PageBreakRecord.EMPTY_INT_ARRAY;
			}
			int[] array = new int[numBreaks];
			for (int i = 0; i < numBreaks; i++)
			{
				PageBreakRecord.Break @break = this._breaks[i];
				array[i] = @break.main;
			}
			return array;
		}

		// Token: 0x04000D9B RID: 3483
		private const bool IS_EMPTY_RECORD_WRITTEN = false;

		// Token: 0x04000D9C RID: 3484
		private static readonly int[] EMPTY_INT_ARRAY = new int[0];

		// Token: 0x04000D9D RID: 3485
		public short sid;

		// Token: 0x04000D9E RID: 3486
		private IList<PageBreakRecord.Break> _breaks;

		// Token: 0x04000D9F RID: 3487
		private Hashtable _breakMap;

		// Token: 0x02000270 RID: 624
		public class Break
		{
			// Token: 0x06001740 RID: 5952 RVA: 0x00052AD5 File Offset: 0x00050CD5
			public Break(RecordInputStream in1)
			{
				this.main = in1.ReadUShort() - 1;
				this.subFrom = in1.ReadUShort();
				this.subTo = in1.ReadUShort();
			}

			// Token: 0x06001741 RID: 5953 RVA: 0x00052B03 File Offset: 0x00050D03
			public Break(int main, int subFrom, int subTo)
			{
				this.main = main;
				this.subFrom = subFrom;
				this.subTo = subTo;
			}

			// Token: 0x06001742 RID: 5954 RVA: 0x00052B20 File Offset: 0x00050D20
			public void Serialize(ILittleEndianOutput out1)
			{
				out1.WriteShort(this.main + 1);
				out1.WriteShort(this.subFrom);
				out1.WriteShort(this.subTo);
			}

			// Token: 0x04000DA0 RID: 3488
			public const int ENCODED_SIZE = 6;

			// Token: 0x04000DA1 RID: 3489
			public int main;

			// Token: 0x04000DA2 RID: 3490
			public int subFrom;

			// Token: 0x04000DA3 RID: 3491
			public int subTo;
		}
	}
}
