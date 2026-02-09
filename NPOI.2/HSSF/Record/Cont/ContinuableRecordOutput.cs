using System;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Cont
{
	// Token: 0x02000334 RID: 820
	public class ContinuableRecordOutput : LittleEndianOutput
	{
		// Token: 0x06001E66 RID: 7782 RVA: 0x000579AF File Offset: 0x00055BAF
		internal ContinuableRecordOutput(LittleEndianOutput out1, int sid)
		{
			this._ulrOutput = new UnknownLengthRecordOutput(out1, sid);
			this._out = out1;
			this._totalPreviousRecordsSize = 0;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x000579D2 File Offset: 0x00055BD2
		public static ContinuableRecordOutput CreateForCountingOnly()
		{
			return new ContinuableRecordOutput(ContinuableRecordOutput.NOPOutput, -777);
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001E68 RID: 7784 RVA: 0x000579E3 File Offset: 0x00055BE3
		public int TotalSize
		{
			get
			{
				return this._totalPreviousRecordsSize + this._ulrOutput.TotalSize;
			}
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x000579F7 File Offset: 0x00055BF7
		public void Terminate()
		{
			this._ulrOutput.Terminate();
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x00057A04 File Offset: 0x00055C04
		public int AvailableSpace
		{
			get
			{
				return this._ulrOutput.AvailableSpace;
			}
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x00057A11 File Offset: 0x00055C11
		public void WriteContinue()
		{
			this._ulrOutput.Terminate();
			this._totalPreviousRecordsSize += this._ulrOutput.TotalSize;
			this._ulrOutput = new UnknownLengthRecordOutput(this._out, 60);
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x00057A49 File Offset: 0x00055C49
		public void WriteContinueIfRequired(int requiredContinuousSize)
		{
			if (this._ulrOutput.AvailableSpace < requiredContinuousSize)
			{
				this.WriteContinue();
			}
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x00057A60 File Offset: 0x00055C60
		public void WriteStringData(string text)
		{
			bool flag = StringUtil.HasMultibyte(text);
			int num = 2;
			int num2 = 0;
			if (flag)
			{
				num2 |= 1;
				num++;
			}
			this.WriteContinueIfRequired(num);
			this.WriteByte(num2);
			this.WriteCharacterData(text, flag);
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x00057A9C File Offset: 0x00055C9C
		public void WriteString(string text, int numberOfRichTextRuns, int extendedDataSize)
		{
			bool flag = StringUtil.HasMultibyte(text);
			int num = 4;
			int num2 = 0;
			if (flag)
			{
				num2 |= 1;
				num++;
			}
			if (numberOfRichTextRuns > 0)
			{
				num2 |= 8;
				num += 2;
			}
			if (extendedDataSize > 0)
			{
				num2 |= 4;
				num += 4;
			}
			this.WriteContinueIfRequired(num);
			this.WriteShort(text.Length);
			this.WriteByte(num2);
			if (numberOfRichTextRuns > 0)
			{
				this.WriteShort(numberOfRichTextRuns);
			}
			if (extendedDataSize > 0)
			{
				this.WriteInt(extendedDataSize);
			}
			this.WriteCharacterData(text, flag);
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x00057B10 File Offset: 0x00055D10
		private void WriteCharacterData(string text, bool is16bitEncoded)
		{
			int length = text.Length;
			int num = 0;
			if (is16bitEncoded)
			{
				for (;;)
				{
					for (int i = Math.Min(length - num, this._ulrOutput.AvailableSpace / 2); i > 0; i--)
					{
						this._ulrOutput.WriteShort((int)text[num++]);
					}
					if (num >= length)
					{
						break;
					}
					this.WriteContinue();
					this.WriteByte(1);
				}
				return;
			}
			for (;;)
			{
				for (int j = Math.Min(length - num, this._ulrOutput.AvailableSpace / 1); j > 0; j--)
				{
					this._ulrOutput.WriteByte((int)text[num++]);
				}
				if (num >= length)
				{
					break;
				}
				this.WriteContinue();
				this.WriteByte(0);
			}
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x00057BBC File Offset: 0x00055DBC
		public void Write(byte[] b)
		{
			this.WriteContinueIfRequired(b.Length);
			this._ulrOutput.Write(b);
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x00057BD3 File Offset: 0x00055DD3
		public void Write(byte[] b, int offset, int len)
		{
			this.WriteContinueIfRequired(len);
			this._ulrOutput.Write(b, offset, len);
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x00057BEA File Offset: 0x00055DEA
		public void WriteByte(int v)
		{
			this.WriteContinueIfRequired(1);
			this._ulrOutput.WriteByte(v);
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x00057BFF File Offset: 0x00055DFF
		public void WriteDouble(double v)
		{
			this.WriteContinueIfRequired(8);
			this._ulrOutput.WriteDouble(v);
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x00057C14 File Offset: 0x00055E14
		public void WriteInt(int v)
		{
			this.WriteContinueIfRequired(4);
			this._ulrOutput.WriteInt(v);
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x00057C29 File Offset: 0x00055E29
		public void WriteLong(long v)
		{
			this.WriteContinueIfRequired(8);
			this._ulrOutput.WriteLong(v);
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x00057C3E File Offset: 0x00055E3E
		public void WriteShort(int v)
		{
			this.WriteContinueIfRequired(2);
			this._ulrOutput.WriteShort(v);
		}

		// Token: 0x04000EA8 RID: 3752
		private LittleEndianOutput _out;

		// Token: 0x04000EA9 RID: 3753
		private UnknownLengthRecordOutput _ulrOutput;

		// Token: 0x04000EAA RID: 3754
		private int _totalPreviousRecordsSize;

		// Token: 0x04000EAB RID: 3755
		private static LittleEndianOutput NOPOutput = new ContinuableRecordOutput.DelayableLittleEndianOutput1();

		// Token: 0x02000335 RID: 821
		private class DelayableLittleEndianOutput1 : DelayableLittleEndianOutput, LittleEndianOutput
		{
			// Token: 0x06001E78 RID: 7800 RVA: 0x00057C5F File Offset: 0x00055E5F
			public LittleEndianOutput CreateDelayedOutput(int size)
			{
				return this;
			}

			// Token: 0x06001E79 RID: 7801 RVA: 0x00057C62 File Offset: 0x00055E62
			public void Write(byte[] b)
			{
			}

			// Token: 0x06001E7A RID: 7802 RVA: 0x00057C64 File Offset: 0x00055E64
			public void Write(byte[] b, int offset, int len)
			{
			}

			// Token: 0x06001E7B RID: 7803 RVA: 0x00057C66 File Offset: 0x00055E66
			public void WriteByte(int v)
			{
			}

			// Token: 0x06001E7C RID: 7804 RVA: 0x00057C68 File Offset: 0x00055E68
			public void WriteDouble(double v)
			{
			}

			// Token: 0x06001E7D RID: 7805 RVA: 0x00057C6A File Offset: 0x00055E6A
			public void WriteInt(int v)
			{
			}

			// Token: 0x06001E7E RID: 7806 RVA: 0x00057C6C File Offset: 0x00055E6C
			public void WriteLong(long v)
			{
			}

			// Token: 0x06001E7F RID: 7807 RVA: 0x00057C6E File Offset: 0x00055E6E
			public void WriteShort(int v)
			{
			}
		}
	}
}
