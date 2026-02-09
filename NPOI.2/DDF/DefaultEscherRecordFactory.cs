using System;
using System.Collections;
using NPOI.HSSF.Record;

namespace NPOI.DDF
{
	// Token: 0x0200018D RID: 397
	public class DefaultEscherRecordFactory : EscherRecordFactory
	{
		// Token: 0x06000EC2 RID: 3778 RVA: 0x00026BE0 File Offset: 0x00024DE0
		public virtual EscherRecord CreateRecord(byte[] data, int offset)
		{
			EscherRecord.EscherRecordHeader escherRecordHeader = EscherRecord.EscherRecordHeader.ReadHeader(data, offset);
			if ((escherRecordHeader.Options & 15) == 15 && escherRecordHeader.RecordId != EscherTextboxRecord.RECORD_ID)
			{
				return new EscherContainerRecord
				{
					RecordId = escherRecordHeader.RecordId,
					Options = escherRecordHeader.Options
				};
			}
			if (escherRecordHeader.RecordId >= -4072 && escherRecordHeader.RecordId <= -3817)
			{
				EscherBlipRecord escherBlipRecord;
				if (escherRecordHeader.RecordId == -4065 || escherRecordHeader.RecordId == -4067 || escherRecordHeader.RecordId == -4066)
				{
					escherBlipRecord = new EscherBitmapBlip();
				}
				else if (escherRecordHeader.RecordId == -4070 || escherRecordHeader.RecordId == -4069 || escherRecordHeader.RecordId == -4068)
				{
					escherBlipRecord = new EscherMetafileBlip();
				}
				else
				{
					escherBlipRecord = new EscherBlipRecord();
				}
				escherBlipRecord.RecordId = escherRecordHeader.RecordId;
				escherBlipRecord.Options = escherRecordHeader.Options;
				return escherBlipRecord;
			}
			Type type = (Type)DefaultEscherRecordFactory.recordsMap[escherRecordHeader.RecordId];
			EscherRecord escherRecord = null;
			if (type != null)
			{
				try
				{
					escherRecord = (EscherRecord)Activator.CreateInstance(type);
					escherRecord.RecordId = escherRecordHeader.RecordId;
					escherRecord.Options = escherRecordHeader.Options;
				}
				catch (Exception)
				{
					escherRecord = null;
				}
			}
			if (escherRecord != null)
			{
				return escherRecord;
			}
			return new UnknownEscherRecord();
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00026D38 File Offset: 0x00024F38
		private static Hashtable RecordsToMap(Type[] records)
		{
			Hashtable hashtable = new Hashtable();
			for (int i = 0; i < records.Length; i++)
			{
				Type type = null;
				short num = 0;
				type = records[i];
				try
				{
					num = (short)type.GetField("RECORD_ID").GetValue(null);
				}
				catch (Exception)
				{
					throw new RecordFormatException("Unable to determine record types");
				}
				hashtable[num] = type;
			}
			return hashtable;
		}

		// Token: 0x040005E9 RID: 1513
		private static Type[] escherRecordClasses = new Type[]
		{
			typeof(EscherBSERecord),
			typeof(EscherOptRecord),
			typeof(EscherClientAnchorRecord),
			typeof(EscherDgRecord),
			typeof(EscherSpgrRecord),
			typeof(EscherSpRecord),
			typeof(EscherClientDataRecord),
			typeof(EscherDggRecord),
			typeof(EscherSplitMenuColorsRecord),
			typeof(EscherChildAnchorRecord),
			typeof(EscherTextboxRecord)
		};

		// Token: 0x040005EA RID: 1514
		private static Hashtable recordsMap = DefaultEscherRecordFactory.RecordsToMap(DefaultEscherRecordFactory.escherRecordClasses);
	}
}
