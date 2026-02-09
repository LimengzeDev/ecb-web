using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200013B RID: 315
	public class EscherTextboxRecord : EscherRecord
	{
		// Token: 0x060008B5 RID: 2229 RVA: 0x000235F4 File Offset: 0x000217F4
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			this._thedata = new byte[num];
			Array.Copy(data, offset + 8, this._thedata, 0, num);
			return num + 8;
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0002362C File Offset: 0x0002182C
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int value = this._thedata.Length;
			LittleEndian.PutInt(data, offset + 4, value);
			Array.Copy(this._thedata, 0, data, offset + 8, this._thedata.Length);
			int num = offset + 8 + this._thedata.Length;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			int num2 = num - offset;
			if (num2 != this.RecordSize)
			{
				throw new RecordFormatException(num2 + " bytes written but RecordSize reports " + this.RecordSize);
			}
			return num2;
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x000236DB File Offset: 0x000218DB
		public byte[] Data
		{
			get
			{
				return this._thedata;
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x000236E3 File Offset: 0x000218E3
		public void SetData(byte[] b, int start, int length)
		{
			this._thedata = new byte[length];
			Array.Copy(b, start, this._thedata, 0, length);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00023700 File Offset: 0x00021900
		public void SetData(byte[] b)
		{
			this.SetData(b, 0, b.Length);
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x0002370D File Offset: 0x0002190D
		public override int RecordSize
		{
			get
			{
				return 8 + this._thedata.Length;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x00023719 File Offset: 0x00021919
		public override string RecordName
		{
			get
			{
				return "ClientTextbox";
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00023720 File Offset: 0x00021920
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			string text = "";
			try
			{
				if (this._thedata.Length != 0)
				{
					text = "  Extra Data:" + newLine;
					text += HexDump.Dump(this._thedata, 0L, 0);
				}
			}
			catch (Exception)
			{
				text = "Error!!";
			}
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  isContainer: ",
				base.IsContainerRecord,
				newLine,
				"  options: 0x",
				HexDump.ToHex(this.Options),
				newLine,
				"  recordId: 0x",
				HexDump.ToHex(this.RecordId),
				newLine,
				"  numchildren: ",
				this.ChildRecords.Count,
				newLine,
				text
			});
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00023820 File Offset: 0x00021A20
		public override string ToXml(string tab)
		{
			string text = "";
			try
			{
				if (this._thedata.Length != 0)
				{
					text += HexDump.Dump(this._thedata, 0L, 0);
				}
			}
			catch (Exception)
			{
				text = "Error!!";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<ExtraData>").Append(text).Append("</ExtraData>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0400069C RID: 1692
		public const short RECORD_ID = -4083;

		// Token: 0x0400069D RID: 1693
		public const string RECORD_DESCRIPTION = "msofbtClientTextbox";

		// Token: 0x0400069E RID: 1694
		private static readonly byte[] NO_BYTES = new byte[0];

		// Token: 0x0400069F RID: 1695
		private byte[] _thedata = EscherTextboxRecord.NO_BYTES;
	}
}
