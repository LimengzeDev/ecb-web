using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000128 RID: 296
	public class EscherContainerRecord : EscherRecord
	{
		// Token: 0x060007F4 RID: 2036 RVA: 0x0001CA04 File Offset: 0x0001AC04
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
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
				this.AddChildRecord(escherRecord);
				if (offset >= data.Length && num > 0)
				{
					this._remainingLength = num;
					EscherContainerRecord.log.Log(5, "Not enough Escher data: " + num + " bytes remaining but no space left");
				}
			}
			return num2;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0001CA88 File Offset: 0x0001AC88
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
			num += this._remainingLength;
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

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0001CB54 File Offset: 0x0001AD54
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

		// Token: 0x060007F7 RID: 2039 RVA: 0x0001CB98 File Offset: 0x0001AD98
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

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0001CBD8 File Offset: 0x0001ADD8
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x0001CBE5 File Offset: 0x0001ADE5
		public override List<EscherRecord> ChildRecords
		{
			get
			{
				return new List<EscherRecord>(this._childRecords);
			}
			set
			{
				if (value == this._childRecords)
				{
					throw new InvalidOperationException("Child records private data member has escaped");
				}
				this._childRecords.Clear();
				this._childRecords.AddRange(value);
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0001CC12 File Offset: 0x0001AE12
		public bool RemoveChildRecord(EscherRecord toBeRemoved)
		{
			return this._childRecords.Remove(toBeRemoved);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0001CC20 File Offset: 0x0001AE20
		public List<EscherRecord>.Enumerator GetChildIterator()
		{
			return this._childRecords.GetEnumerator();
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x0001CC30 File Offset: 0x0001AE30
		public IList<EscherContainerRecord> ChildContainers
		{
			get
			{
				IList<EscherContainerRecord> list = new List<EscherContainerRecord>();
				foreach (object obj in this.ChildRecords)
				{
					EscherRecord escherRecord = (EscherRecord)obj;
					if (escherRecord is EscherContainerRecord)
					{
						list.Add((EscherContainerRecord)escherRecord);
					}
				}
				return list;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0001CC80 File Offset: 0x0001AE80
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

		// Token: 0x060007FE RID: 2046 RVA: 0x0001CCF4 File Offset: 0x0001AEF4
		public override void Display(int indent)
		{
			base.Display(indent);
			foreach (object obj in this._childRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				escherRecord.Display(indent + 1);
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0001CD38 File Offset: 0x0001AF38
		public void AddChildRecord(EscherRecord record)
		{
			this._childRecords.Add(record);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0001CD48 File Offset: 0x0001AF48
		public void AddChildBefore(EscherRecord record, int insertBeforeRecordId)
		{
			for (int i = 0; i < this._childRecords.Count; i++)
			{
				EscherRecord escherRecord = this._childRecords[i];
				if ((int)escherRecord.RecordId == insertBeforeRecordId)
				{
					this._childRecords.Insert(i++, record);
				}
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0001CD94 File Offset: 0x0001AF94
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ChildRecords.Count > 0)
			{
				stringBuilder.Append("  children: " + newLine);
				int num = 0;
				foreach (object obj in this.ChildRecords)
				{
					EscherRecord escherRecord = (EscherRecord)obj;
					stringBuilder.Append(string.Concat(new object[]
					{
						"    Child ",
						num,
						":",
						newLine
					}));
					string text = escherRecord.ToString();
					text = text.Replace("\n", "\n    ");
					stringBuilder.Append("    ");
					stringBuilder.Append(text);
					stringBuilder.Append(newLine);
					num++;
				}
			}
			return string.Concat(new object[]
			{
				base.GetType().Name,
				" (",
				this.RecordName,
				"):",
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
				stringBuilder.ToString()
			});
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0001CF60 File Offset: 0x0001B160
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(this.RecordName, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance)));
			foreach (EscherRecord escherRecord in this._childRecords)
			{
				stringBuilder.Append(escherRecord.ToXml(tab + "\t"));
			}
			stringBuilder.Append(tab).Append("</").Append(this.RecordName).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0001D014 File Offset: 0x0001B214
		public EscherRecord GetChildById(short recordId)
		{
			foreach (object obj in this._childRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (escherRecord.RecordId == recordId)
				{
					return escherRecord;
				}
			}
			return null;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0001D054 File Offset: 0x0001B254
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

		// Token: 0x04000508 RID: 1288
		public const short DGG_CONTAINER = -4096;

		// Token: 0x04000509 RID: 1289
		public const short BSTORE_CONTAINER = -4095;

		// Token: 0x0400050A RID: 1290
		public const short DG_CONTAINER = -4094;

		// Token: 0x0400050B RID: 1291
		public const short SPGR_CONTAINER = -4093;

		// Token: 0x0400050C RID: 1292
		public const short SP_CONTAINER = -4092;

		// Token: 0x0400050D RID: 1293
		public const short SOLVER_CONTAINER = -4091;

		// Token: 0x0400050E RID: 1294
		private static POILogger log = POILogFactory.GetLogger(typeof(EscherContainerRecord));

		// Token: 0x0400050F RID: 1295
		private int _remainingLength;

		// Token: 0x04000510 RID: 1296
		private List<EscherRecord> _childRecords = new List<EscherRecord>();
	}
}
