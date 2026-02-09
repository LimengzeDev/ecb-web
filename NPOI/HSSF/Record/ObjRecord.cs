using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000286 RID: 646
	public class ObjRecord : Record
	{
		// Token: 0x0600184E RID: 6222 RVA: 0x00055AEC File Offset: 0x00053CEC
		public ObjRecord()
		{
			this.subrecords = new List<SubRecord>(2);
			this._uninterpretedData = null;
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x00055B08 File Offset: 0x00053D08
		public ObjRecord(RecordInputStream in1)
		{
			byte[] array = in1.ReadRemainder();
			if (LittleEndian.GetUShort(array, 0) != 21)
			{
				this._uninterpretedData = array;
				this.subrecords = null;
				return;
			}
			this.subrecords = new List<SubRecord>();
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				LittleEndianInputStream littleEndianInputStream = new LittleEndianInputStream(memoryStream);
				CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)SubRecord.CreateSubRecord(littleEndianInputStream, CommonObjectType.Group);
				this.subrecords.Add(commonObjectDataSubRecord);
				SubRecord subRecord;
				do
				{
					subRecord = SubRecord.CreateSubRecord(littleEndianInputStream, commonObjectDataSubRecord.ObjectType);
					this.subrecords.Add(subRecord);
				}
				while (!subRecord.IsTerminating);
				int num = littleEndianInputStream.Available();
				if (num > 0)
				{
					this._isPaddedToQuadByteMultiple = (array.Length % 4 == 0);
					if (num >= (this._isPaddedToQuadByteMultiple ? 4 : 2))
					{
						if (!ObjRecord.CanPaddingBeDiscarded(array, num))
						{
							string exception = string.Concat(new object[]
							{
								"Leftover ",
								num,
								" bytes in subrecord data ",
								HexDump.ToHex(array)
							});
							throw new RecordFormatException(exception);
						}
						this._isPaddedToQuadByteMultiple = false;
					}
				}
				else
				{
					this._isPaddedToQuadByteMultiple = false;
				}
				this._uninterpretedData = null;
			}
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x00055C3C File Offset: 0x00053E3C
		private static bool CanPaddingBeDiscarded(byte[] data, int nRemainingBytes)
		{
			for (int i = data.Length - nRemainingBytes; i < data.Length; i++)
			{
				if (data[i] != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x00055C64 File Offset: 0x00053E64
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[OBJ]\n");
			for (int i = 0; i < this.subrecords.Count; i++)
			{
				SubRecord subRecord = this.subrecords[i];
				stringBuilder.Append("SUBRECORD: ").Append(subRecord.ToString());
			}
			stringBuilder.Append("[/OBJ]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x00055CD0 File Offset: 0x00053ED0
		public override int Serialize(int offset, byte[] data)
		{
			int recordSize = this.RecordSize;
			int num = recordSize - 4;
			LittleEndianByteArrayOutputStream littleEndianByteArrayOutputStream = new LittleEndianByteArrayOutputStream(data, offset, recordSize);
			littleEndianByteArrayOutputStream.WriteShort(93);
			littleEndianByteArrayOutputStream.WriteShort(num);
			if (this._uninterpretedData == null)
			{
				for (int i = 0; i < this.subrecords.Count; i++)
				{
					SubRecord subRecord = this.subrecords[i];
					subRecord.Serialize(littleEndianByteArrayOutputStream);
				}
				int num2 = offset + num;
				while (littleEndianByteArrayOutputStream.WriteIndex < num2)
				{
					littleEndianByteArrayOutputStream.WriteByte(0);
				}
			}
			else
			{
				littleEndianByteArrayOutputStream.Write(this._uninterpretedData);
			}
			return recordSize;
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x00055D5C File Offset: 0x00053F5C
		public override int RecordSize
		{
			get
			{
				if (this._uninterpretedData != null)
				{
					return this._uninterpretedData.Length + 4;
				}
				int num = 0;
				for (int i = this.subrecords.Count - 1; i >= 0; i--)
				{
					SubRecord subRecord = this.subrecords[i];
					num += subRecord.DataSize + 4;
				}
				if (this._isPaddedToQuadByteMultiple)
				{
					while (num % 4 != 0)
					{
						num++;
					}
				}
				else
				{
					while (num % 2 != 0)
					{
						num++;
					}
				}
				return num + 4;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001854 RID: 6228 RVA: 0x00055DCF File Offset: 0x00053FCF
		public override short Sid
		{
			get
			{
				return 93;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001855 RID: 6229 RVA: 0x00055DD3 File Offset: 0x00053FD3
		public List<SubRecord> SubRecords
		{
			get
			{
				return this.subrecords;
			}
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x00055DDB File Offset: 0x00053FDB
		public void ClearSubRecords()
		{
			this.subrecords.Clear();
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00055DE8 File Offset: 0x00053FE8
		public void AddSubRecord(int index, SubRecord element)
		{
			this.subrecords.Insert(index, element);
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x00055DF7 File Offset: 0x00053FF7
		public void AddSubRecord(SubRecord o)
		{
			this.subrecords.Add(o);
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x00055E08 File Offset: 0x00054008
		public override object Clone()
		{
			ObjRecord objRecord = new ObjRecord();
			for (int i = 0; i < this.subrecords.Count; i++)
			{
				SubRecord subRecord = this.subrecords[i];
				objRecord.AddSubRecord((SubRecord)subRecord.Clone());
			}
			return objRecord;
		}

		// Token: 0x04000E26 RID: 3622
		private const int NORMAL_PAD_ALIGNMENT = 2;

		// Token: 0x04000E27 RID: 3623
		private const int MAX_PAD_ALIGNMENT = 4;

		// Token: 0x04000E28 RID: 3624
		public const short sid = 93;

		// Token: 0x04000E29 RID: 3625
		private List<SubRecord> subrecords;

		// Token: 0x04000E2A RID: 3626
		private byte[] _uninterpretedData;

		// Token: 0x04000E2B RID: 3627
		private bool _isPaddedToQuadByteMultiple;
	}
}
