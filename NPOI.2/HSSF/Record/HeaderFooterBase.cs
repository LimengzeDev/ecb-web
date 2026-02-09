using System;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024F RID: 591
	public abstract class HeaderFooterBase : StandardRecord
	{
		// Token: 0x060015F6 RID: 5622 RVA: 0x0003BB84 File Offset: 0x00039D84
		protected HeaderFooterBase(string text)
		{
			this.Text = text;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x0003BB94 File Offset: 0x00039D94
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

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060015F8 RID: 5624 RVA: 0x0003BBF8 File Offset: 0x00039DF8
		private int TextLength
		{
			get
			{
				return this.field_3_text.Length;
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x0003BC05 File Offset: 0x00039E05
		// (set) Token: 0x060015FA RID: 5626 RVA: 0x0003BC10 File Offset: 0x00039E10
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
				if (this.DataSize > (int)RecordInputStream.MAX_RECORD_DATA_SIZE)
				{
					throw new ArgumentException("Header/Footer string too long (limit is " + RecordInputStream.MAX_RECORD_DATA_SIZE + " bytes)");
				}
			}
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x0003BC6C File Offset: 0x00039E6C
		public override void Serialize(LittleEndianOutput out1)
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

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x0003BCC1 File Offset: 0x00039EC1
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

		// Token: 0x040009C6 RID: 2502
		private bool field_2_hasMultibyte;

		// Token: 0x040009C7 RID: 2503
		private string field_3_text;
	}
}
