using System;
using System.Collections.Generic;
using System.Text;
using NPOI.DDF;
using NPOI.HSSF.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200019A RID: 410
	public abstract class AbstractEscherHolderRecord : Record
	{
		// Token: 0x06000D44 RID: 3396 RVA: 0x00034039 File Offset: 0x00032239
		public AbstractEscherHolderRecord()
		{
			this.escherRecords = new List<EscherRecord>();
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00034058 File Offset: 0x00032258
		public AbstractEscherHolderRecord(RecordInputStream in1)
		{
			this.escherRecords = new List<EscherRecord>();
			if (!AbstractEscherHolderRecord.DESERIALISE)
			{
				this.rawDataContainer.Concatenate(in1.ReadRemainder());
				return;
			}
			byte[] array = in1.ReadAllContinuedRemainder();
			this.ConvertToEscherRecords(0, array.Length, array);
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x000340AC File Offset: 0x000322AC
		protected void ConvertRawBytesToEscherRecords()
		{
			if (!AbstractEscherHolderRecord.DESERIALISE)
			{
				byte[] rawData = this.RawData;
				this.ConvertToEscherRecords(0, rawData.Length, rawData);
			}
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x000340D4 File Offset: 0x000322D4
		private void ConvertToEscherRecords(int offset, int size, byte[] data)
		{
			this.escherRecords.Clear();
			IEscherRecordFactory escherRecordFactory = new DefaultEscherRecordFactory();
			int num;
			for (int i = offset; i < offset + size; i += num)
			{
				EscherRecord escherRecord = escherRecordFactory.CreateRecord(data, i);
				num = escherRecord.FillFields(data, i, escherRecordFactory);
				this.escherRecords.Add(escherRecord);
			}
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x00034120 File Offset: 0x00032320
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
			foreach (EscherRecord escherRecord in this.escherRecords)
			{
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

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000D49 RID: 3401
		protected abstract string RecordName { get; }

		// Token: 0x06000D4A RID: 3402 RVA: 0x0003421C File Offset: 0x0003241C
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, this.Sid);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			byte[] rawData = this.RawData;
			if (this.escherRecords.Count == 0 && rawData != null)
			{
				LittleEndian.PutShort(data, offset, this.Sid);
				LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
				Array.Copy(rawData, 0, data, 4 + offset, rawData.Length);
				return rawData.Length + 4;
			}
			LittleEndian.PutShort(data, offset, this.Sid);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			int num = offset + 4;
			foreach (EscherRecord escherRecord in this.escherRecords)
			{
				num += escherRecord.Serialize(num, data, new NullEscherSerializationListener());
			}
			return this.RecordSize;
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0003430C File Offset: 0x0003250C
		public override int RecordSize
		{
			get
			{
				byte[] rawData = this.RawData;
				if (this.escherRecords.Count == 0 && rawData != null)
				{
					return rawData.Length + 4;
				}
				int num = 4;
				foreach (EscherRecord escherRecord in this.escherRecords)
				{
					num += escherRecord.RecordSize;
				}
				return num;
			}
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00034384 File Offset: 0x00032584
		public override object Clone()
		{
			return base.CloneViaReserialise();
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0003438C File Offset: 0x0003258C
		public void AddEscherRecord(int index, EscherRecord element)
		{
			this.escherRecords.Insert(index, element);
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0003439B File Offset: 0x0003259B
		public bool AddEscherRecord(EscherRecord element)
		{
			this.escherRecords.Add(element);
			return true;
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x000343AA File Offset: 0x000325AA
		public List<EscherRecord> EscherRecords
		{
			get
			{
				return this.escherRecords;
			}
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x000343B2 File Offset: 0x000325B2
		public void ClearEscherRecords()
		{
			this.escherRecords.Clear();
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x000343C0 File Offset: 0x000325C0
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

		// Token: 0x06000D52 RID: 3410 RVA: 0x000343FF File Offset: 0x000325FF
		public EscherRecord FindFirstWithId(short id)
		{
			return this.FindFirstWithId(id, this.EscherRecords);
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00034410 File Offset: 0x00032610
		private EscherRecord FindFirstWithId(short id, List<EscherRecord> records)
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

		// Token: 0x06000D54 RID: 3412 RVA: 0x0003448B File Offset: 0x0003268B
		public EscherRecord GetEscherRecord(int index)
		{
			return this.escherRecords[index];
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00034499 File Offset: 0x00032699
		public void Join(AbstractEscherHolderRecord record)
		{
			this.rawDataContainer.Concatenate(record.RawData);
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x000344AC File Offset: 0x000326AC
		public void ProcessContinueRecord(byte[] record)
		{
			this.rawDataContainer.Concatenate(record);
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x000344BA File Offset: 0x000326BA
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x000344C7 File Offset: 0x000326C7
		public byte[] RawData
		{
			get
			{
				return this.rawDataContainer.ToArray();
			}
			set
			{
				this.rawDataContainer.Clear();
				this.rawDataContainer.Concatenate(value);
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x000344E0 File Offset: 0x000326E0
		public void Decode()
		{
			if (this.escherRecords == null || this.escherRecords.Count == 0)
			{
				byte[] rawData = this.RawData;
				this.ConvertToEscherRecords(0, rawData.Length, rawData);
			}
		}

		// Token: 0x0400081C RID: 2076
		private static bool DESERIALISE = false;

		// Token: 0x0400081D RID: 2077
		private List<EscherRecord> escherRecords;

		// Token: 0x0400081E RID: 2078
		private LazilyConcatenatedByteArray rawDataContainer = new LazilyConcatenatedByteArray();
	}
}
