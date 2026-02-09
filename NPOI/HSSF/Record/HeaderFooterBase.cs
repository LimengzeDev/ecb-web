using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000264 RID: 612
	public abstract class HeaderFooterBase : StandardRecord
	{
		// Token: 0x060016B3 RID: 5811 RVA: 0x00051666 File Offset: 0x0004F866
		protected HeaderFooterBase(string text)
		{
			this.Text = text;
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x00051678 File Offset: 0x0004F878
		protected HeaderFooterBase(RecordInputStream in1)
		{
			if (in1.Remaining <= 0)
			{
				this.field_3_text = "";
				return;
			}
			int requestedLength = (int)in1.ReadShort();
			this.field_2_hasMultibyte = (in1.ReadByte() != 0);
			if (this.field_2_hasMultibyte)
			{
				this.field_3_text = in1.ReadUnicodeLEString(requestedLength);
				return;
			}
			this.field_3_text = in1.ReadCompressedUnicode(requestedLength);
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060016B5 RID: 5813 RVA: 0x000516DC File Offset: 0x0004F8DC
		private int TextLength
		{
			get
			{
				return this.field_3_text.Length;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060016B6 RID: 5814 RVA: 0x000516E9 File Offset: 0x0004F8E9
		// (set) Token: 0x060016B7 RID: 5815 RVA: 0x000516F4 File Offset: 0x0004F8F4
		public string Text
		{
			get
			{
				return this.field_3_text;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException("text must not be null");
				}
				this.field_2_hasMultibyte = StringUtil.HasMultibyte(value);
				this.field_3_text = value;
				if (this.DataSize > 8224)
				{
					throw new ArgumentException("Header/Footer string too long (limit is " + 8224 + " bytes)");
				}
			}
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x00051750 File Offset: 0x0004F950
		public override void Serialize(ILittleEndianOutput out1)
		{
			if (this.TextLength > 0)
			{
				out1.WriteShort(this.TextLength);
				out1.WriteByte(this.field_2_hasMultibyte ? 1 : 0);
				if (this.field_2_hasMultibyte)
				{
					StringUtil.PutUnicodeLE(this.field_3_text, out1);
					return;
				}
				StringUtil.PutCompressedUnicode(this.field_3_text, out1);
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060016B9 RID: 5817 RVA: 0x000517A5 File Offset: 0x0004F9A5
		protected override int DataSize
		{
			get
			{
				if (this.TextLength < 1)
				{
					return 0;
				}
				return 3 + this.TextLength * (this.field_2_hasMultibyte ? 2 : 1);
			}
		}

		// Token: 0x04000D70 RID: 3440
		private bool field_2_hasMultibyte;

		// Token: 0x04000D71 RID: 3441
		private string field_3_text;
	}
}
