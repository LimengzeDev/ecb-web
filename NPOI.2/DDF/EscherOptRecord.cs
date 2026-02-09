using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x020001BF RID: 447
	public class EscherOptRecord : EscherRecord
	{
		// Token: 0x06001106 RID: 4358 RVA: 0x0002D578 File Offset: 0x0002B778
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int offset2 = offset + 8;
			EscherPropertyFactory escherPropertyFactory = new EscherPropertyFactory();
			this.properties = (ArrayList)escherPropertyFactory.CreateProperties(data, offset2, base.GetInstance());
			return num + 8;
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0002D5B4 File Offset: 0x0002B7B4
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			LittleEndian.PutInt(data, offset + 4, this.PropertiesSize);
			int num = offset + 8;
			foreach (object obj in this.properties)
			{
				EscherProperty escherProperty = (EscherProperty)obj;
				num += escherProperty.SerializeSimplePart(data, num);
			}
			foreach (object obj2 in this.properties)
			{
				EscherProperty escherProperty2 = (EscherProperty)obj2;
				num += escherProperty2.SerializeComplexPart(data, num);
			}
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return num - offset;
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0002D66E File Offset: 0x0002B86E
		public override int RecordSize
		{
			get
			{
				return 8 + this.PropertiesSize;
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0002D678 File Offset: 0x0002B878
		public override short Options
		{
			get
			{
				base.Options = (short)(this.properties.Count << 4 | 3);
				return base.Options;
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x0002D696 File Offset: 0x0002B896
		public override string RecordName
		{
			get
			{
				return "Opt";
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x0600110B RID: 4363 RVA: 0x0002D6A0 File Offset: 0x0002B8A0
		private int PropertiesSize
		{
			get
			{
				int num = 0;
				foreach (object obj in this.properties)
				{
					EscherProperty escherProperty = (EscherProperty)obj;
					num += escherProperty.PropertySize;
				}
				return num;
			}
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0002D6DC File Offset: 0x0002B8DC
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.properties)
			{
				stringBuilder.Append("    " + obj.ToString() + newLine);
			}
			return string.Concat(new object[]
			{
				"EscherOptRecord:",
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
				"  properties:",
				newLine,
				stringBuilder.ToString()
			});
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x0002D7CC File Offset: 0x0002B9CC
		public ArrayList EscherProperties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0002D7D4 File Offset: 0x0002B9D4
		public EscherProperty GetEscherProperty(int index)
		{
			return (EscherProperty)this.properties[index];
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x0002D7E7 File Offset: 0x0002B9E7
		public void AddEscherProperty(EscherProperty prop)
		{
			this.properties.Add(prop);
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0002D7F6 File Offset: 0x0002B9F6
		public void SortProperties()
		{
			this.properties.Sort(new EscherOptRecord.EscherPropertyComparator());
		}

		// Token: 0x04000762 RID: 1890
		public const short RECORD_ID = -4085;

		// Token: 0x04000763 RID: 1891
		public const string RECORD_DESCRIPTION = "msofbtOPT";

		// Token: 0x04000764 RID: 1892
		private ArrayList properties = new ArrayList();

		// Token: 0x020001C0 RID: 448
		private class EscherPropertyComparator : IComparer
		{
			// Token: 0x06001112 RID: 4370 RVA: 0x0002D81C File Offset: 0x0002BA1C
			public int Compare(object o1, object o2)
			{
				EscherProperty escherProperty = (EscherProperty)o1;
				EscherProperty escherProperty2 = (EscherProperty)o2;
				return escherProperty.PropertyNumber.CompareTo(escherProperty2.PropertyNumber);
			}
		}
	}
}
