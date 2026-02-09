using System;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000004 RID: 4
	public abstract class AbstractEscherOptRecord : EscherRecord
	{
		// Token: 0x06000023 RID: 35 RVA: 0x000024C4 File Offset: 0x000006C4
		public void AddEscherProperty(EscherProperty prop)
		{
			this.properties.Add(prop);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000024D4 File Offset: 0x000006D4
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			short numProperties = EscherRecord.ReadInstance(data, offset);
			int offset2 = offset + 8;
			EscherPropertyFactory escherPropertyFactory = new EscherPropertyFactory();
			this.properties = escherPropertyFactory.CreateProperties(data, offset2, numProperties);
			return num + 8;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000025 RID: 37 RVA: 0x0000250E File Offset: 0x0000070E
		public List<EscherProperty> EscherProperties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002516 File Offset: 0x00000716
		public EscherProperty GetEscherProperty(int index)
		{
			return this.properties[index];
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002524 File Offset: 0x00000724
		private int PropertiesSize
		{
			get
			{
				int num = 0;
				foreach (EscherProperty escherProperty in this.properties)
				{
					num += escherProperty.PropertySize;
				}
				return num;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000257C File Offset: 0x0000077C
		public override int RecordSize
		{
			get
			{
				return 8 + this.PropertiesSize;
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002588 File Offset: 0x00000788
		public EscherProperty Lookup(int propId)
		{
			foreach (EscherProperty escherProperty in this.properties)
			{
				if ((int)escherProperty.PropertyNumber == propId)
				{
					return escherProperty;
				}
			}
			return null;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000025E4 File Offset: 0x000007E4
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			LittleEndian.PutInt(data, offset + 4, this.PropertiesSize);
			int num = offset + 8;
			foreach (EscherProperty escherProperty in this.properties)
			{
				num += escherProperty.SerializeSimplePart(data, num);
			}
			foreach (EscherProperty escherProperty2 in this.properties)
			{
				num += escherProperty2.SerializeComplexPart(data, num);
			}
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return num - offset;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000026D4 File Offset: 0x000008D4
		public void SortProperties()
		{
			this.properties.Sort(new AbstractEscherOptRecord.EscherPropertyComparer());
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000026E8 File Offset: 0x000008E8
		public void SetEscherProperty(EscherProperty value)
		{
			List<EscherProperty> list = new List<EscherProperty>();
			foreach (EscherProperty escherProperty in this.properties)
			{
				if (escherProperty.Id == value.Id)
				{
					list.Add(escherProperty);
				}
			}
			foreach (EscherProperty item in list)
			{
				this.EscherProperties.Remove(item);
			}
			this.properties.Add(value);
			this.SortProperties();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000278C File Offset: 0x0000098C
		public void RemoveEscherProperty(int num)
		{
			List<EscherProperty> list = new List<EscherProperty>();
			foreach (EscherProperty escherProperty in this.EscherProperties)
			{
				if ((int)escherProperty.PropertyNumber == num)
				{
					list.Add(escherProperty);
				}
			}
			foreach (EscherProperty item in list)
			{
				this.EscherProperties.Remove(item);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000281C File Offset: 0x00000A1C
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(":");
			stringBuilder.Append(newLine);
			stringBuilder.Append("  isContainer: ");
			stringBuilder.Append(base.IsContainerRecord);
			stringBuilder.Append(newLine);
			stringBuilder.Append("  version: 0x");
			stringBuilder.Append(HexDump.ToHex(this.Version));
			stringBuilder.Append(newLine);
			stringBuilder.Append("  instance: 0x");
			stringBuilder.Append(HexDump.ToHex(this.Instance));
			stringBuilder.Append(newLine);
			stringBuilder.Append("  recordId: 0x");
			stringBuilder.Append(HexDump.ToHex(this.RecordId));
			stringBuilder.Append(newLine);
			stringBuilder.Append("  numchildren: ");
			stringBuilder.Append(this.ChildRecords.Count);
			stringBuilder.Append(newLine);
			stringBuilder.Append("  properties:");
			stringBuilder.Append(newLine);
			foreach (EscherProperty escherProperty in this.properties)
			{
				stringBuilder.Append("    " + escherProperty.ToString() + newLine);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002988 File Offset: 0x00000B88
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance)));
			foreach (EscherProperty escherProperty in this.EscherProperties)
			{
				stringBuilder.Append(escherProperty.ToXml(tab + "\t"));
			}
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000008 RID: 8
		protected List<EscherProperty> properties = new List<EscherProperty>();

		// Token: 0x02000005 RID: 5
		internal class EscherPropertyComparer : IComparer<EscherProperty>
		{
			// Token: 0x06000031 RID: 49 RVA: 0x00002A78 File Offset: 0x00000C78
			public int Compare(EscherProperty p1, EscherProperty p2)
			{
				short propertyNumber = p1.PropertyNumber;
				short propertyNumber2 = p2.PropertyNumber;
				if (propertyNumber < propertyNumber2)
				{
					return -1;
				}
				if (propertyNumber != propertyNumber2)
				{
					return 1;
				}
				return 0;
			}
		}
	}
}
