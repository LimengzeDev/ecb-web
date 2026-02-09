using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x020002AD RID: 685
	public class EscherContainerRecord : EscherRecord
	{
		// Token: 0x060018F1 RID: 6385 RVA: 0x00045C88 File Offset: 0x00043E88
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = 8;
			offset += 8;
			while (num > 0 && offset < data.Length)
			{
				EscherRecord escherRecord = recordFactory.CreateRecord(data, offset);
				int num3 = escherRecord.FillFields(data, offset, recordFactory);
				num2 += num3;
				offset += num3;
				num -= num3;
				this.ChildRecords.Add(escherRecord);
				if (offset >= data.Length && num > 0)
				{
					Console.WriteLine("WARNING: " + num + " bytes remaining but no space left");
				}
			}
			return num2;
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x00045D04 File Offset: 0x00043F04
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int num = 0;
			foreach (object obj in this.ChildRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				num += escherRecord.RecordSize;
			}
			LittleEndian.PutInt(data, offset + 4, num);
			int num2 = offset + 8;
			foreach (object obj2 in this.ChildRecords)
			{
				EscherRecord escherRecord2 = (EscherRecord)obj2;
				num2 += escherRecord2.Serialize(num2, data, listener);
			}
			listener.AfterRecordSerialize(num2, this.RecordId, num2 - offset, this);
			return num2 - offset;
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060018F3 RID: 6387 RVA: 0x00045DC0 File Offset: 0x00043FC0
		public override int RecordSize
		{
			get
			{
				int num = 0;
				foreach (object obj in this.ChildRecords)
				{
					EscherRecord escherRecord = (EscherRecord)obj;
					num += escherRecord.RecordSize;
				}
				return 8 + num;
			}
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x00045E00 File Offset: 0x00044000
		public bool HasChildOfType(short recordId)
		{
			foreach (object obj in this.ChildRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (escherRecord.RecordId == recordId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x00045E3B File Offset: 0x0004403B
		// (set) Token: 0x060018F6 RID: 6390 RVA: 0x00045E43 File Offset: 0x00044043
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

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x00045E4C File Offset: 0x0004404C
		public IList ChildContainers
		{
			get
			{
				IList list = new ArrayList();
				foreach (object obj in this.ChildRecords)
				{
					EscherRecord escherRecord = (EscherRecord)obj;
					if (escherRecord is EscherContainerRecord)
					{
						list.Add(escherRecord);
					}
				}
				return list;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x00045E94 File Offset: 0x00044094
		public override string RecordName
		{
			get
			{
				switch (this.RecordId)
				{
				case -4096:
					return "DggContainer";
				case -4095:
					return "BStoreContainer";
				case -4094:
					return "DgContainer";
				case -4093:
					return "SpgrContainer";
				case -4092:
					return "SpContainer";
				case -4091:
					return "SolverContainer";
				default:
					return "Container 0x" + HexDump.ToHex(this.RecordId);
				}
			}
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x00045F08 File Offset: 0x00044108
		public override void Display(int indent)
		{
			base.Display(indent);
			foreach (object obj in this.childRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				escherRecord.Display(indent + 1);
			}
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x00045F47 File Offset: 0x00044147
		public void AddChildRecord(EscherRecord record)
		{
			this.childRecords.Add(record);
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x00045F56 File Offset: 0x00044156
		public override string ToString()
		{
			return this.ToString("");
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x00045F64 File Offset: 0x00044164
		public string ToString(string indent)
		{
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ChildRecords.Count > 0)
			{
				stringBuilder.Append("  children: " + newLine);
				int num = 0;
				IEnumerator enumerator = this.ChildRecords.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = indent + "   ";
					EscherRecord escherRecord = (EscherRecord)enumerator.Current;
					stringBuilder.Append(string.Concat(new object[]
					{
						text,
						"Child ",
						num,
						":",
						newLine
					}));
					if (escherRecord is EscherContainerRecord)
					{
						EscherContainerRecord escherContainerRecord = (EscherContainerRecord)escherRecord;
						stringBuilder.Append(escherContainerRecord.ToString(text));
					}
					else
					{
						stringBuilder.Append(escherRecord.ToString());
					}
					num++;
				}
			}
			return string.Concat(new object[]
			{
				indent,
				base.GetType().Name,
				" (",
				this.RecordName,
				"):",
				newLine,
				indent,
				"  isContainer: ",
				base.IsContainerRecord,
				newLine,
				indent,
				"  options: 0x",
				HexDump.ToHex(this.Options),
				newLine,
				indent,
				"  recordId: 0x",
				HexDump.ToHex(this.RecordId),
				newLine,
				indent,
				"  numchildren: ",
				this.ChildRecords.Count,
				newLine,
				indent,
				stringBuilder.ToString()
			});
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x0004613C File Offset: 0x0004433C
		public EscherSpRecord GetChildById(short recordId)
		{
			foreach (object obj in this.childRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (escherRecord.RecordId == recordId)
				{
					return (EscherSpRecord)escherRecord;
				}
			}
			return null;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0004617C File Offset: 0x0004437C
		public void GetRecordsById(short recordId, ref ArrayList out1)
		{
			foreach (object obj in this.ChildRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (escherRecord is EscherContainerRecord)
				{
					EscherContainerRecord escherContainerRecord = (EscherContainerRecord)escherRecord;
					escherContainerRecord.GetRecordsById(recordId, ref out1);
				}
				else if (escherRecord.RecordId == recordId)
				{
					out1.Add(obj);
				}
			}
		}

		// Token: 0x04000BD8 RID: 3032
		public const short DGG_CONTAINER = -4096;

		// Token: 0x04000BD9 RID: 3033
		public const short BSTORE_CONTAINER = -4095;

		// Token: 0x04000BDA RID: 3034
		public const short DG_CONTAINER = -4094;

		// Token: 0x04000BDB RID: 3035
		public const short SPGR_CONTAINER = -4093;

		// Token: 0x04000BDC RID: 3036
		public const short SP_CONTAINER = -4092;

		// Token: 0x04000BDD RID: 3037
		public const short SOLVER_CONTAINER = -4091;

		// Token: 0x04000BDE RID: 3038
		private IList childRecords = new ArrayList();
	}
}
