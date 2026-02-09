using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000282 RID: 642
	public class UnknownEscherRecord : EscherRecord
	{
		// Token: 0x06001746 RID: 5958 RVA: 0x0003FDC8 File Offset: 0x0003DFC8
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int i = base.ReadHeader(data, offset);
			if (base.IsContainerRecord)
			{
				int num = 0;
				this.thedata = new byte[0];
				offset += 8;
				num += 8;
				while (i > 0)
				{
					EscherRecord escherRecord = recordFactory.CreateRecord(data, offset);
					int num2 = escherRecord.FillFields(data, offset, recordFactory);
					num += num2;
					offset += num2;
					i -= num2;
					this.ChildRecords.Add(escherRecord);
				}
				return num;
			}
			this.thedata = new byte[i];
			Array.Copy(data, offset + 8, this.thedata, 0, i);
			return i + 8;
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x0003FE54 File Offset: 0x0003E054
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int num = this.thedata.Length;
			foreach (object obj in this.ChildRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				num += escherRecord.RecordSize;
			}
			LittleEndian.PutInt(data, offset + 4, num);
			Array.Copy(this.thedata, 0, data, offset + 8, this.thedata.Length);
			int num2 = offset + 8 + this.thedata.Length;
			foreach (object obj2 in this.ChildRecords)
			{
				EscherRecord escherRecord2 = (EscherRecord)obj2;
				num2 += escherRecord2.Serialize(num2, data);
			}
			listener.AfterRecordSerialize(num2, this.RecordId, num2 - offset, this);
			return num2 - offset;
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x0003FF34 File Offset: 0x0003E134
		public byte[] Data
		{
			get
			{
				return this.thedata;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001749 RID: 5961 RVA: 0x0003FF3C File Offset: 0x0003E13C
		public override int RecordSize
		{
			get
			{
				return 8 + this.thedata.Length;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x0003FF48 File Offset: 0x0003E148
		// (set) Token: 0x0600174B RID: 5963 RVA: 0x0003FF50 File Offset: 0x0003E150
		public override IList ChildRecords
		{
			get
			{
				return this.childRecords;
			}
			set
			{
				this.childRecords = value;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x0600174C RID: 5964 RVA: 0x0003FF59 File Offset: 0x0003E159
		public override string RecordName
		{
			get
			{
				return "Unknown 0x" + HexDump.ToHex(this.RecordId);
			}
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x0003FF70 File Offset: 0x0003E170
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
				if (this.thedata.Length != 0)
				{
					text = string.Concat(new object[]
					{
						"  Extra Data(",
						this.thedata.Length,
						"):",
						newLine
					});
					text += HexDump.Dump(this.thedata, 0L, 0);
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
				text,
				stringBuilder.ToString()
			});
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x0004011C File Offset: 0x0003E31C
		public void AddChildRecord(EscherRecord childRecord)
		{
			this.ChildRecords.Add(childRecord);
		}

		// Token: 0x04000A26 RID: 2598
		private static byte[] NO_BYTES = new byte[0];

		// Token: 0x04000A27 RID: 2599
		private byte[] thedata = UnknownEscherRecord.NO_BYTES;

		// Token: 0x04000A28 RID: 2600
		private IList childRecords = new ArrayList();
	}
}
