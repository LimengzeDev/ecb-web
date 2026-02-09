using System;
using System.Collections;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020003AB RID: 939
	public class ChartTitleFormatRecord : StandardRecord
	{
		// Token: 0x06002207 RID: 8711 RVA: 0x0006369D File Offset: 0x0006189D
		public ChartTitleFormatRecord()
		{
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x000636A8 File Offset: 0x000618A8
		public ChartTitleFormatRecord(RecordInputStream in1)
		{
			this.m_recs = in1.ReadUShort();
			if (this.m_formats == null)
			{
				this.m_formats = new ArrayList(this.m_recs);
			}
			for (int i = 0; i < this.m_recs; i++)
			{
				ChartTitleFormatRecord.CTFormat value = new ChartTitleFormatRecord.CTFormat(in1.ReadShort(), in1.ReadShort());
				this.m_formats.Add(value);
			}
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x00063710 File Offset: 0x00061910
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.m_formats.Count);
			for (int i = 0; i < this.m_formats.Count; i++)
			{
				((ChartTitleFormatRecord.CTFormat)this.m_formats[i]).Serialize(out1);
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600220A RID: 8714 RVA: 0x0006375B File Offset: 0x0006195B
		protected override int DataSize
		{
			get
			{
				return 2 + 4 * this.m_formats.Count;
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x0006376C File Offset: 0x0006196C
		public override short Sid
		{
			get
			{
				return 4176;
			}
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x00063773 File Offset: 0x00061973
		public int GetFormatCount()
		{
			return this.m_formats.Count;
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x00063780 File Offset: 0x00061980
		public void ModifyFormatRun(short oldPos, short newLen)
		{
			short num = 0;
			for (int i = 0; i < this.m_formats.Count; i++)
			{
				ChartTitleFormatRecord.CTFormat ctformat = (ChartTitleFormatRecord.CTFormat)this.m_formats[i];
				if (num != 0)
				{
					ctformat.Offset += num;
				}
				else if (oldPos == ctformat.Offset && i < this.m_formats.Count - 1)
				{
					ChartTitleFormatRecord.CTFormat ctformat2 = (ChartTitleFormatRecord.CTFormat)this.m_formats[i + 1];
					num = newLen - (ctformat2.Offset - ctformat.Offset);
				}
			}
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x0006380C File Offset: 0x00061A0C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CHARTTITLEFORMAT]\n");
			stringBuilder.Append("    .format_runs       = ").Append(this.m_recs).Append("\n");
			for (int i = 0; i < this.m_formats.Count; i++)
			{
				ChartTitleFormatRecord.CTFormat ctformat = (ChartTitleFormatRecord.CTFormat)this.m_formats[i];
				stringBuilder.Append("       .char_offset= ").Append(ctformat.Offset);
				stringBuilder.Append(",.fontidx= ").Append(ctformat.FontIndex);
				stringBuilder.Append("\n");
			}
			stringBuilder.Append("[/CHARTTITLEFORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04001017 RID: 4119
		public const short sid = 4176;

		// Token: 0x04001018 RID: 4120
		private int m_recs;

		// Token: 0x04001019 RID: 4121
		private ArrayList m_formats;

		// Token: 0x020003AC RID: 940
		private class CTFormat
		{
			// Token: 0x0600220F RID: 8719 RVA: 0x000638C0 File Offset: 0x00061AC0
			public CTFormat(short offset, short fontIdx)
			{
				this.m_offset = offset;
				this.m_fontIndex = fontIdx;
			}

			// Token: 0x1700097A RID: 2426
			// (get) Token: 0x06002210 RID: 8720 RVA: 0x000638D6 File Offset: 0x00061AD6
			// (set) Token: 0x06002211 RID: 8721 RVA: 0x000638DE File Offset: 0x00061ADE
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

			// Token: 0x1700097B RID: 2427
			// (get) Token: 0x06002212 RID: 8722 RVA: 0x000638E7 File Offset: 0x00061AE7
			public short FontIndex
			{
				get
				{
					return this.m_fontIndex;
				}
			}

			// Token: 0x06002213 RID: 8723 RVA: 0x000638EF File Offset: 0x00061AEF
			public void Serialize(LittleEndianOutput out1)
			{
				out1.WriteShort((int)this.m_offset);
				out1.WriteShort((int)this.m_fontIndex);
			}

			// Token: 0x0400101A RID: 4122
			private short m_offset;

			// Token: 0x0400101B RID: 4123
			private short m_fontIndex;
		}
	}
}
