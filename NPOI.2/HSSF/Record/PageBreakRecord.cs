using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200016B RID: 363
	public class PageBreakRecord : Record
	{
		// Token: 0x06000DA1 RID: 3489 RVA: 0x0002216D File Offset: 0x0002036D
		public PageBreakRecord()
		{
			this._breaks = new ArrayList();
			this._breakMap = new Hashtable();
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0002218C File Offset: 0x0002038C
		public PageBreakRecord(RecordInputStream in1)
		{
			int num = (int)in1.ReadShort();
			this._breaks = new ArrayList(num + 2);
			this._breakMap = new Hashtable();
			for (int i = 0; i < num; i++)
			{
				PageBreakRecord.Break @break = new PageBreakRecord.Break(in1);
				this._breaks.Add(@break);
				this._breakMap[@break.main] = @break;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x000221F6 File Offset: 0x000203F6
		public override short Sid
		{
			get
			{
				return this.sid;
			}
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x00022200 File Offset: 0x00020400
		public override int Serialize(int offset, byte[] data)
		{
			int count = this._breaks.Count;
			if (count < 1)
			{
				return 0;
			}
			int dataSize = this.DataSize;
			LittleEndian.PutUShort(data, offset, (int)this.Sid);
			LittleEndian.PutUShort(data, offset + 2, dataSize);
			LittleEndian.PutUShort(data, offset + 4, count);
			int num = 6;
			for (int i = 0; i < count; i++)
			{
				PageBreakRecord.Break @break = (PageBreakRecord.Break)this._breaks[i];
				num += @break.Serialize(offset + num, data);
			}
			return 4 + dataSize;
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x00022279 File Offset: 0x00020479
		private int DataSize
		{
			get
			{
				return 2 + this._breaks.Count * PageBreakRecord.Break.ENCODED_SIZE;
			}
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x0002228E File Offset: 0x0002048E
		public IEnumerator GetBreaksEnumerator()
		{
			if (this._breaks == null)
			{
				return new ArrayList().GetEnumerator();
			}
			return this._breaks.GetEnumerator();
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x000222B0 File Offset: 0x000204B0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.Sid != 27 && this.Sid != 26)
			{
				return "[INVALIDPAGEBREAK]\n     .Sid =" + this.Sid + "[INVALIDPAGEBREAK]";
			}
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

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00022474 File Offset: 0x00020674
		public void AddBreak(int main, int subFrom, int subTo)
		{
			if (this._breaks == null)
			{
				this._breaks = new ArrayList(this.NumBreaks + 10);
				this._breakMap = new Hashtable();
			}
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

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00022504 File Offset: 0x00020704
		public void RemoveBreak(int main)
		{
			PageBreakRecord.Break value = (PageBreakRecord.Break)this._breakMap[main];
			this._breaks.Remove(value);
			this._breakMap.Remove(main);
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00022548 File Offset: 0x00020748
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

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x0002256F File Offset: 0x0002076F
		public int NumBreaks
		{
			get
			{
				return this._breaks.Count;
			}
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0002257C File Offset: 0x0002077C
		public PageBreakRecord.Break GetBreak(int main)
		{
			if (this._breakMap == null)
			{
				return null;
			}
			return (PageBreakRecord.Break)this._breakMap[main];
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x000225AC File Offset: 0x000207AC
		public int[] GetBreaks()
		{
			int num = this.NumBreaks;
			if (num < 1)
			{
				return PageBreakRecord.EMPTY_INT_ARRAY;
			}
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				PageBreakRecord.Break @break = (PageBreakRecord.Break)this._breaks[i];
				array[i] = @break.main;
			}
			return array;
		}

		// Token: 0x04000518 RID: 1304
		private const bool IS_EMPTY_RECORD_WRITTEN = false;

		// Token: 0x04000519 RID: 1305
		public const short HORIZONTAL_SID = 27;

		// Token: 0x0400051A RID: 1306
		public const short VERTICAL_SID = 26;

		// Token: 0x0400051B RID: 1307
		private static int[] EMPTY_INT_ARRAY = new int[0];

		// Token: 0x0400051C RID: 1308
		public short sid;

		// Token: 0x0400051D RID: 1309
		private short numBreaks;

		// Token: 0x0400051E RID: 1310
		private IList _breaks;

		// Token: 0x0400051F RID: 1311
		private Hashtable _breakMap;

		// Token: 0x0200016C RID: 364
		public class Break
		{
			// Token: 0x06000DAF RID: 3503 RVA: 0x00022606 File Offset: 0x00020806
			public Break(RecordInputStream in1)
			{
				this.main = in1.ReadUShort() - 1;
				this.subFrom = in1.ReadUShort();
				this.subTo = in1.ReadUShort();
			}

			// Token: 0x06000DB0 RID: 3504 RVA: 0x00022634 File Offset: 0x00020834
			public Break(int main, int subFrom, int subTo)
			{
				this.main = main;
				this.subFrom = subFrom;
				this.subTo = subTo;
			}

			// Token: 0x06000DB1 RID: 3505 RVA: 0x00022651 File Offset: 0x00020851
			public int Serialize(int offset, byte[] data)
			{
				LittleEndian.PutUShort(data, offset, this.main + 1);
				LittleEndian.PutUShort(data, offset + 2, this.subFrom);
				LittleEndian.PutUShort(data, offset + 4, this.subTo);
				return PageBreakRecord.Break.ENCODED_SIZE;
			}

			// Token: 0x04000520 RID: 1312
			public static int ENCODED_SIZE = 6;

			// Token: 0x04000521 RID: 1313
			public int main;

			// Token: 0x04000522 RID: 1314
			public int subFrom;

			// Token: 0x04000523 RID: 1315
			public int subTo;
		}
	}
}
