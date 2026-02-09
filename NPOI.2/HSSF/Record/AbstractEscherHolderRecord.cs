using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.DDF;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000095 RID: 149
	public abstract class AbstractEscherHolderRecord : Record
	{
		// Token: 0x06000455 RID: 1109 RVA: 0x0000AD08 File Offset: 0x00008F08
		static AbstractEscherHolderRecord()
		{
			try
			{
				AbstractEscherHolderRecord.DESERIALISE = (Environment.GetEnvironmentVariable("poi.deserialize.escher") != null);
			}
			catch (Exception)
			{
				AbstractEscherHolderRecord.DESERIALISE = false;
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0000AD48 File Offset: 0x00008F48
		public AbstractEscherHolderRecord()
		{
			this.escherRecords = new ArrayList();
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0000AD5C File Offset: 0x00008F5C
		public AbstractEscherHolderRecord(RecordInputStream in1)
		{
			this.escherRecords = new ArrayList();
			if (!AbstractEscherHolderRecord.DESERIALISE)
			{
				this.rawData = in1.ReadRemainder();
				return;
			}
			byte[] array = in1.ReadAllContinuedRemainder();
			this.ConvertToEscherRecords(0, array.Length, array);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000ADA0 File Offset: 0x00008FA0
		protected void ConvertRawBytesToEscherRecords()
		{
			this.ConvertToEscherRecords(0, this.rawData.Length, this.rawData);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000ADB8 File Offset: 0x00008FB8
		private void ConvertToEscherRecords(int offset, int size, byte[] data)
		{
			EscherRecordFactory escherRecordFactory = new DefaultEscherRecordFactory();
			int num;
			for (int i = offset; i < offset + size; i += num)
			{
				EscherRecord escherRecord = escherRecordFactory.CreateRecord(data, i);
				num = escherRecord.FillFields(data, i, escherRecordFactory);
				this.escherRecords.Add(escherRecord);
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0000ADFC File Offset: 0x00008FFC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string newLine = Environment.NewLine;
			stringBuilder.Append(string.Concat(new object[]
			{
				'[',
				this.RecordName,
				']',
				newLine
			}));
			if (this.escherRecords.Count == 0)
			{
				stringBuilder.Append("No Escher Records Decoded" + newLine);
			}
			foreach (object obj in this.escherRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				stringBuilder.Append(escherRecord.ToString());
			}
			stringBuilder.Append(string.Concat(new object[]
			{
				"[/",
				this.RecordName,
				']',
				newLine
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600045B RID: 1115
		protected abstract string RecordName { get; }

		// Token: 0x0600045C RID: 1116 RVA: 0x0000AEE0 File Offset: 0x000090E0
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, this.Sid);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			if (this.escherRecords.Count == 0 && this.rawData != null)
			{
				LittleEndian.PutShort(data, offset, this.Sid);
				LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
				Array.Copy(this.rawData, 0, data, 4 + offset, this.rawData.Length);
				return this.rawData.Length + 4;
			}
			LittleEndian.PutShort(data, offset, this.Sid);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			int num = offset + 4;
			foreach (object obj in this.escherRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				num += escherRecord.Serialize(num, data);
			}
			return this.RecordSize;
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000AFBC File Offset: 0x000091BC
		public override int RecordSize
		{
			get
			{
				if (this.escherRecords.Count == 0 && this.rawData != null)
				{
					return this.rawData.Length + 4;
				}
				int num = 4;
				foreach (object obj in this.escherRecords)
				{
					EscherRecord escherRecord = (EscherRecord)obj;
					num += escherRecord.RecordSize;
				}
				return num;
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0000B017 File Offset: 0x00009217
		public override object Clone()
		{
			return this.CloneViaReserialise();
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0000B020 File Offset: 0x00009220
		public override Record CloneViaReserialise()
		{
			byte[] buffer = this.Serialize();
			RecordInputStream recordInputStream = new RecordInputStream(new MemoryStream(buffer));
			recordInputStream.NextRecord();
			Record[] array = RecordFactory.CreateRecord(recordInputStream);
			if (array.Length != 1)
			{
				throw new InvalidOperationException("Re-serialised a record to Clone it, but got " + array.Length + " records back!");
			}
			return array[0];
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0000B073 File Offset: 0x00009273
		public void AddEscherRecord(int index, EscherRecord element)
		{
			this.escherRecords.Insert(index, element);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0000B082 File Offset: 0x00009282
		public int AddEscherRecord(EscherRecord element)
		{
			return this.escherRecords.Add(element);
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0000B090 File Offset: 0x00009290
		public IList EscherRecords
		{
			get
			{
				return this.escherRecords;
			}
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0000B098 File Offset: 0x00009298
		public void ClearEscherRecords()
		{
			this.escherRecords.Clear();
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0000B0A8 File Offset: 0x000092A8
		public EscherContainerRecord GetEscherContainer()
		{
			foreach (object obj in this.escherRecords)
			{
				if (obj is EscherContainerRecord)
				{
					return (EscherContainerRecord)obj;
				}
			}
			return null;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0000B0E2 File Offset: 0x000092E2
		public EscherRecord FindFirstWithId(short id)
		{
			return this.FindFirstWithId(id, this.EscherRecords);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0000B0F4 File Offset: 0x000092F4
		private EscherRecord FindFirstWithId(short id, IList records)
		{
			foreach (object obj in records)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (escherRecord.RecordId == id)
				{
					return escherRecord;
				}
			}
			foreach (object obj2 in records)
			{
				EscherRecord escherRecord2 = (EscherRecord)obj2;
				if (escherRecord2.IsContainerRecord)
				{
					EscherRecord escherRecord3 = this.FindFirstWithId(id, escherRecord2.ChildRecords);
					if (escherRecord3 != null)
					{
						return escherRecord3;
					}
				}
			}
			return null;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0000B165 File Offset: 0x00009365
		public EscherRecord GetEscherRecord(int index)
		{
			return (EscherRecord)this.escherRecords[index];
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0000B178 File Offset: 0x00009378
		public void Join(AbstractEscherHolderRecord record)
		{
			int num = this.rawData.Length + record.RawData.Length;
			byte[] destinationArray = new byte[num];
			Array.Copy(this.rawData, 0, destinationArray, 0, this.rawData.Length);
			Array.Copy(record.RawData, 0, destinationArray, this.rawData.Length, record.RawData.Length);
			this.rawData = destinationArray;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0000B1D8 File Offset: 0x000093D8
		public void ProcessContinueRecord(byte[] record)
		{
			int num = this.rawData.Length + record.Length;
			byte[] destinationArray = new byte[num];
			Array.Copy(this.rawData, 0, destinationArray, 0, this.rawData.Length);
			Array.Copy(record, 0, destinationArray, this.rawData.Length, record.Length);
			this.rawData = destinationArray;
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0000B229 File Offset: 0x00009429
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x0000B231 File Offset: 0x00009431
		public byte[] RawData
		{
			get
			{
				return this.rawData;
			}
			set
			{
				this.rawData = value;
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0000B23A File Offset: 0x0000943A
		public void Decode()
		{
			this.ConvertToEscherRecords(0, this.rawData.Length, this.rawData);
		}

		// Token: 0x040001F8 RID: 504
		private static bool DESERIALISE;

		// Token: 0x040001F9 RID: 505
		private IList escherRecords;

		// Token: 0x040001FA RID: 506
		private byte[] rawData;
	}
}
