using System;
using System.Text;
using NPOI.HSSF.Record.Cont;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002B3 RID: 691
	[Serializable]
	public class StringRecord : ContinuableRecord
	{
		// Token: 0x06001A1B RID: 6683 RVA: 0x0005BD9F File Offset: 0x00059F9F
		public StringRecord()
		{
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x0005BDA8 File Offset: 0x00059FA8
		public StringRecord(RecordInputStream in1)
		{
			int requestedLength = (int)in1.ReadShort();
			this._is16bitUnicode = (in1.ReadByte() != 0);
			if (this._is16bitUnicode)
			{
				this._text = in1.ReadUnicodeLEString(requestedLength);
				return;
			}
			this._text = in1.ReadCompressedUnicode(requestedLength);
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x0005BDF7 File Offset: 0x00059FF7
		protected override void Serialize(ContinuableRecordOutput out1)
		{
			out1.WriteShort(this._text.Length);
			out1.WriteStringData(this._text);
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x0005BE16 File Offset: 0x0005A016
		public override short Sid
		{
			get
			{
				return 519;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001A1F RID: 6687 RVA: 0x0005BE1D File Offset: 0x0005A01D
		// (set) Token: 0x06001A20 RID: 6688 RVA: 0x0005BE25 File Offset: 0x0005A025
		public string String
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
				this._is16bitUnicode = StringUtil.HasMultibyte(value);
			}
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x0005BE3C File Offset: 0x0005A03C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[STRING]\n");
			stringBuilder.Append("    .string            = ").Append(this._text).Append("\n");
			stringBuilder.Append("[/STRING]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x0005BE90 File Offset: 0x0005A090
		public override object Clone()
		{
			return new StringRecord
			{
				_is16bitUnicode = this._is16bitUnicode,
				_text = this._text
			};
		}

		// Token: 0x04000F0E RID: 3854
		public const short sid = 519;

		// Token: 0x04000F0F RID: 3855
		private bool _is16bitUnicode;

		// Token: 0x04000F10 RID: 3856
		private string _text;
	}
}
