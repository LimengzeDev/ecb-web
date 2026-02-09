using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000BE RID: 190
	public class ObjRecord : Record
	{
		// Token: 0x06000649 RID: 1609 RVA: 0x0000E330 File Offset: 0x0000C530
		public ObjRecord()
		{
			this.subrecords = new List<SubRecord>(2);
			this._uninterpretedData = null;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0000E34C File Offset: 0x0000C54C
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
			MemoryStream @is = new MemoryStream(array);
			LittleEndianInputStream littleEndianInputStream = new LittleEndianInputStream(@is);
			CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)SubRecord.CreateSubRecord(littleEndianInputStream, CommonObjectType.GROUP);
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
				this._isPaddedToQuadByteMultiple = (array.Length % ObjRecord.MAX_PAD_ALIGNMENT == 0);
				if (num >= (this._isPaddedToQuadByteMultiple ? ObjRecord.MAX_PAD_ALIGNMENT : ObjRecord.NORMAL_PAD_ALIGNMENT))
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

		// Token: 0x0600064B RID: 1611 RVA: 0x0000E470 File Offset: 0x0000C670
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

		// Token: 0x0600064C RID: 1612 RVA: 0x0000E498 File Offset: 0x0000C698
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

		// Token: 0x0600064D RID: 1613 RVA: 0x0000E504 File Offset: 0x0000C704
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

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x0000E590 File Offset: 0x0000C790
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
					while (num % ObjRecord.MAX_PAD_ALIGNMENT != 0)
					{
						num++;
					}
				}
				else
				{
					while (num % ObjRecord.NORMAL_PAD_ALIGNMENT != 0)
					{
						num++;
					}
				}
				return num + 4;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0000E60B File Offset: 0x0000C80B
		public override short Sid
		{
			get
			{
				return 93;
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0000E60F File Offset: 0x0000C80F
		public IList GetSubRecords()
		{
			return this.subrecords;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0000E617 File Offset: 0x0000C817
		public void ClearSubRecords()
		{
			this.subrecords.Clear();
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0000E624 File Offset: 0x0000C824
		public void AddSubRecord(int index, SubRecord element)
		{
			this.subrecords.Insert(index, element);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0000E633 File Offset: 0x0000C833
		public void AddSubRecord(SubRecord o)
		{
			this.subrecords.Add(o);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0000E644 File Offset: 0x0000C844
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

		// Token: 0x040002C2 RID: 706
		public const short sid = 93;

		// Token: 0x040002C3 RID: 707
		private static int NORMAL_PAD_ALIGNMENT = 2;

		// Token: 0x040002C4 RID: 708
		private static int MAX_PAD_ALIGNMENT = 4;

		// Token: 0x040002C5 RID: 709
		private List<SubRecord> subrecords;

		// Token: 0x040002C6 RID: 710
		private byte[] _uninterpretedData;

		// Token: 0x040002C7 RID: 711
		private bool _isPaddedToQuadByteMultiple;
	}
}
