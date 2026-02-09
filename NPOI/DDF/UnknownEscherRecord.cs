using System;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200013D RID: 317
	public class UnknownEscherRecord : EscherRecord
	{
		// Token: 0x060008C4 RID: 2244 RVA: 0x0002395C File Offset: 0x00021B5C
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int i = base.ReadHeader(data, offset);
			int num = data.Length - (offset + 8);
			if (i > num)
			{
				i = num;
			}
			if (base.IsContainerRecord)
			{
				int num2 = 0;
				this._thedata = new byte[0];
				offset += 8;
				num2 += 8;
				while (i > 0)
				{
					EscherRecord escherRecord = recordFactory.CreateRecord(data, offset);
					int num3 = escherRecord.FillFields(data, offset, recordFactory);
					num2 += num3;
					offset += num3;
					i -= num3;
					this.ChildRecords.Add(escherRecord);
				}
				return num2;
			}
			this._thedata = new byte[i];
			Array.Copy(data, offset + 8, this._thedata, 0, i);
			return i + 8;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x000239F8 File Offset: 0x00021BF8
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int num = this._thedata.Length;
			foreach (object obj in this.ChildRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				num += escherRecord.RecordSize;
			}
			LittleEndian.PutInt(data, offset + 4, num);
			Array.Copy(this._thedata, 0, data, offset + 8, this._thedata.Length);
			int num2 = offset + 8 + this._thedata.Length;
			foreach (object obj2 in this.ChildRecords)
			{
				EscherRecord escherRecord2 = (EscherRecord)obj2;
				num2 += escherRecord2.Serialize(num2, data);
			}
			listener.AfterRecordSerialize(num2, this.RecordId, num2 - offset, this);
			return num2 - offset;
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00023AE2 File Offset: 0x00021CE2
		public byte[] Data
		{
			get
			{
				return this._thedata;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00023AEA File Offset: 0x00021CEA
		public override int RecordSize
		{
			get
			{
				return 8 + this._thedata.Length;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x00023AF6 File Offset: 0x00021CF6
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x00023AFE File Offset: 0x00021CFE
		public override List<EscherRecord> ChildRecords
		{
			get
			{
				return this._childRecords;
			}
			set
			{
				this._childRecords = value;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x00023B07 File Offset: 0x00021D07
		public override string RecordName
		{
			get
			{
				return "Unknown 0x" + HexDump.ToHex(this.RecordId);
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00023B20 File Offset: 0x00021D20
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ChildRecords.Count > 0)
			{
				stringBuilder.Append("  children: " + newLine);
				foreach (object obj in this.ChildRecords)
				{
					EscherRecord escherRecord = (EscherRecord)obj;
					stringBuilder.Append(escherRecord.ToString());
					stringBuilder.Append(newLine);
				}
			}
			string text = "";
			try
			{
				if (this._thedata.Length != 0)
				{
					text = string.Concat(new object[]
					{
						"  Extra Data(",
						this._thedata.Length,
						"):",
						newLine
					});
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
				"  version: 0x",
				HexDump.ToHex(this.Version),
				newLine,
				"  instance: 0x",
				HexDump.ToHex(this.Instance),
				newLine,
				"  recordId: 0x",
				HexDump.ToHex(this.RecordId),
				newLine,
				"  numchildren: ",
				this.ChildRecords.Count,
				newLine,
				text,
				stringBuilder.ToString()
			});
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00023CF0 File Offset: 0x00021EF0
		public override string ToXml(string tab)
		{
			string value = HexDump.ToHex(this._thedata, 32);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<IsContainer>").Append(base.IsContainerRecord).Append("</IsContainer>\n").Append(tab).Append("\t").Append("<Numchildren>").Append(HexDump.ToHex(this._childRecords.Count)).Append("</Numchildren>\n");
			foreach (EscherRecord escherRecord in this._childRecords)
			{
				stringBuilder.Append(escherRecord.ToXml(tab + "\t"));
			}
			stringBuilder.Append(value).Append("\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00023E36 File Offset: 0x00022036
		public void AddChildRecord(EscherRecord childRecord)
		{
			this.ChildRecords.Add(childRecord);
		}

		// Token: 0x040006A0 RID: 1696
		private static byte[] NO_BYTES = new byte[0];

		// Token: 0x040006A1 RID: 1697
		private byte[] _thedata = UnknownEscherRecord.NO_BYTES;

		// Token: 0x040006A2 RID: 1698
		private List<EscherRecord> _childRecords = new List<EscherRecord>();
	}
}
