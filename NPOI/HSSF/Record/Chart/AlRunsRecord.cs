using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000042 RID: 66
	public class AlRunsRecord : StandardRecord
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00007B1D File Offset: 0x00005D1D
		public AlRunsRecord()
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00007B28 File Offset: 0x00005D28
		public AlRunsRecord(RecordInputStream in1)
		{
			this.m_recs = in1.ReadUShort();
			if (this.m_formats == null)
			{
				this.m_formats = new ArrayList(this.m_recs);
			}
			for (int i = 0; i < this.m_recs; i++)
			{
				AlRunsRecord.CTFormat value = new AlRunsRecord.CTFormat(in1.ReadShort(), in1.ReadShort());
				this.m_formats.Add(value);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00007B90 File Offset: 0x00005D90
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.m_formats.Count);
			for (int i = 0; i < this.m_formats.Count; i++)
			{
				((AlRunsRecord.CTFormat)this.m_formats[i]).Serialize(out1);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00007BDB File Offset: 0x00005DDB
		protected override int DataSize
		{
			get
			{
				return 2 + 4 * this.m_formats.Count;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00007BEC File Offset: 0x00005DEC
		public override short Sid
		{
			get
			{
				return 4176;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00007BF3 File Offset: 0x00005DF3
		public int GetFormatCount()
		{
			return this.m_formats.Count;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00007C00 File Offset: 0x00005E00
		public void ModifyFormatRun(short oldPos, short newLen)
		{
			short num = 0;
			for (int i = 0; i < this.m_formats.Count; i++)
			{
				AlRunsRecord.CTFormat ctformat = (AlRunsRecord.CTFormat)this.m_formats[i];
				if (num != 0)
				{
					ctformat.Offset += num;
				}
				else if (oldPos == ctformat.Offset && i < this.m_formats.Count - 1)
				{
					AlRunsRecord.CTFormat ctformat2 = (AlRunsRecord.CTFormat)this.m_formats[i + 1];
					num = newLen - (ctformat2.Offset - ctformat.Offset);
				}
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00007C8C File Offset: 0x00005E8C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ALRUNS]\n");
			stringBuilder.Append("    .format_runs       = ").Append(this.m_recs).Append("\n");
			for (int i = 0; i < this.m_formats.Count; i++)
			{
				AlRunsRecord.CTFormat ctformat = (AlRunsRecord.CTFormat)this.m_formats[i];
				stringBuilder.Append("       .char_offset= ").Append(ctformat.Offset);
				stringBuilder.Append(",.fontidx= ").Append(ctformat.FontIndex);
				stringBuilder.Append("\n");
			}
			stringBuilder.Append("[/ALRUNS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0400011C RID: 284
		public const short sid = 4176;

		// Token: 0x0400011D RID: 285
		private int m_recs;

		// Token: 0x0400011E RID: 286
		private ArrayList m_formats;

		// Token: 0x02000043 RID: 67
		private class CTFormat
		{
			// Token: 0x0600011E RID: 286 RVA: 0x00007D40 File Offset: 0x00005F40
			public CTFormat(short offset, short fontIdx)
			{
				this.m_offset = offset;
				this.m_fontIndex = fontIdx;
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x0600011F RID: 287 RVA: 0x00007D56 File Offset: 0x00005F56
			// (set) Token: 0x06000120 RID: 288 RVA: 0x00007D5E File Offset: 0x00005F5E
			public short Offset
			{
				get
				{
					return this.m_offset;
				}
				set
				{
					this.m_offset = value;
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x06000121 RID: 289 RVA: 0x00007D67 File Offset: 0x00005F67
			public short FontIndex
			{
				get
				{
					return this.m_fontIndex;
				}
			}

			// Token: 0x06000122 RID: 290 RVA: 0x00007D6F File Offset: 0x00005F6F
			public void Serialize(ILittleEndianOutput out1)
			{
				out1.WriteShort((int)this.m_offset);
				out1.WriteShort((int)this.m_fontIndex);
			}

			// Token: 0x0400011F RID: 287
			private short m_offset;

			// Token: 0x04000120 RID: 288
			private short m_fontIndex;
		}
	}
}
