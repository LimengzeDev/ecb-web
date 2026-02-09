using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Cont
{
	// Token: 0x0200023A RID: 570
	public class ContinuableRecordOutput : ILittleEndianOutput
	{
		// Token: 0x0600147B RID: 5243 RVA: 0x0004B6F9 File Offset: 0x000498F9
		internal ContinuableRecordOutput(ILittleEndianOutput out1, int sid)
		{
			this._ulrOutput = new UnknownLengthRecordOutput(out1, sid);
			this._out = out1;
			this._totalPreviousRecordsSize = 0;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x0004B71C File Offset: 0x0004991C
		public static ContinuableRecordOutput CreateForCountingOnly()
		{
			return new ContinuableRecordOutput(ContinuableRecordOutput.NOPOutput, -777);
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x0600147D RID: 5245 RVA: 0x0004B72D File Offset: 0x0004992D
		public int TotalSize
		{
			get
			{
				return this._totalPreviousRecordsSize + this._ulrOutput.TotalSize;
			}
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x0004B741 File Offset: 0x00049941
		public void Terminate()
		{
			this._ulrOutput.Terminate();
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x0004B74E File Offset: 0x0004994E
		public int AvailableSpace
		{
			get
			{
				return this._ulrOutput.AvailableSpace;
			}
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x0004B75B File Offset: 0x0004995B
		public void WriteContinue()
		{
			this._ulrOutput.Terminate();
			this._totalPreviousRecordsSize += this._ulrOutput.TotalSize;
			this._ulrOutput = new UnknownLengthRecordOutput(this._out, 60);
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x0004B793 File Offset: 0x00049993
		public void WriteContinueIfRequired(int requiredContinuousSize)
		{
			if (this._ulrOutput.AvailableSpace < requiredContinuousSize)
			{
				this.WriteContinue();
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x0004B7AC File Offset: 0x000499AC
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

		// Token: 0x06001483 RID: 5251 RVA: 0x0004B7E8 File Offset: 0x000499E8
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

		// Token: 0x06001484 RID: 5252 RVA: 0x0004B85C File Offset: 0x00049A5C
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

		// Token: 0x06001485 RID: 5253 RVA: 0x0004B908 File Offset: 0x00049B08
		public void Write(byte[] b)
		{
			this.WriteContinueIfRequired(b.Length);
			this._ulrOutput.Write(b);
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0004B920 File Offset: 0x00049B20
		public void Write(byte[] b, int offset, int len)
		{
			int num = 0;
			for (;;)
			{
				for (int i = Math.Min(len - num, this._ulrOutput.AvailableSpace / 1); i > 0; i--)
				{
					this._ulrOutput.WriteByte((int)b[offset + num++]);
				}
				if (num >= len)
				{
					break;
				}
				this.WriteContinue();
			}
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0004B96F File Offset: 0x00049B6F
		public void WriteByte(int v)
		{
			this.WriteContinueIfRequired(1);
			this._ulrOutput.WriteByte(v);
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0004B984 File Offset: 0x00049B84
		public void WriteDouble(double v)
		{
			this.WriteContinueIfRequired(8);
			this._ulrOutput.WriteDouble(v);
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x0004B999 File Offset: 0x00049B99
		public void WriteInt(int v)
		{
			this.WriteContinueIfRequired(4);
			this._ulrOutput.WriteInt(v);
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x0004B9AE File Offset: 0x00049BAE
		public void WriteLong(long v)
		{
			this.WriteContinueIfRequired(8);
			this._ulrOutput.WriteLong(v);
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x0004B9C3 File Offset: 0x00049BC3
		public void WriteShort(int v)
		{
			this.WriteContinueIfRequired(2);
			this._ulrOutput.WriteShort(v);
		}

		// Token: 0x04000B8D RID: 2957
		private ILittleEndianOutput _out;

		// Token: 0x04000B8E RID: 2958
		private UnknownLengthRecordOutput _ulrOutput;

		// Token: 0x04000B8F RID: 2959
		private int _totalPreviousRecordsSize;

		// Token: 0x04000B90 RID: 2960
		private static ILittleEndianOutput NOPOutput = new ContinuableRecordOutput.DelayableLittleEndianOutput1();

		// Token: 0x0200023C RID: 572
		private class DelayableLittleEndianOutput1 : IDelayableLittleEndianOutput, ILittleEndianOutput
		{
			// Token: 0x0600148E RID: 5262 RVA: 0x0004B9E4 File Offset: 0x00049BE4
			public ILittleEndianOutput CreateDelayedOutput(int size)
			{
				return this;
			}

			// Token: 0x0600148F RID: 5263 RVA: 0x0004B9E7 File Offset: 0x00049BE7
			public void Write(byte[] b)
			{
			}

			// Token: 0x06001490 RID: 5264 RVA: 0x0004B9E9 File Offset: 0x00049BE9
			public void Write(byte[] b, int offset, int len)
			{
			}

			// Token: 0x06001491 RID: 5265 RVA: 0x0004B9EB File Offset: 0x00049BEB
			public void WriteByte(int v)
			{
			}

			// Token: 0x06001492 RID: 5266 RVA: 0x0004B9ED File Offset: 0x00049BED
			public void WriteDouble(double v)
			{
			}

			// Token: 0x06001493 RID: 5267 RVA: 0x0004B9EF File Offset: 0x00049BEF
			public void WriteInt(int v)
			{
			}

			// Token: 0x06001494 RID: 5268 RVA: 0x0004B9F1 File Offset: 0x00049BF1
			public void WriteLong(long v)
			{
			}

			// Token: 0x06001495 RID: 5269 RVA: 0x0004B9F3 File Offset: 0x00049BF3
			public void WriteShort(int v)
			{
			}
		}
	}
}
