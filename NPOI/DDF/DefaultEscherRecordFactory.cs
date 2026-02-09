using System;
using System.Collections.Generic;
using System.Reflection;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200011B RID: 283
	public class DefaultEscherRecordFactory : IEscherRecordFactory
	{
		// Token: 0x0600074A RID: 1866 RVA: 0x00019AF4 File Offset: 0x00017CF4
		public virtual EscherRecord CreateRecord(byte[] data, int offset)
		{
			short @short = LittleEndian.GetShort(data, offset);
			short short2 = LittleEndian.GetShort(data, offset + 2);
			if (DefaultEscherRecordFactory.IsContainer(@short, short2))
			{
				return new EscherContainerRecord
				{
					RecordId = short2,
					Options = @short
				};
			}
			if (short2 >= -4072 && short2 <= -3817)
			{
				EscherBlipRecord escherBlipRecord;
				if (short2 == -4065 || short2 == -4067 || short2 == -4066)
				{
					escherBlipRecord = new EscherBitmapBlip();
				}
				else if (short2 == -4070 || short2 == -4069 || short2 == -4068)
				{
					escherBlipRecord = new EscherMetafileBlip();
				}
				else
				{
					escherBlipRecord = new EscherBlipRecord();
				}
				escherBlipRecord.RecordId = short2;
				escherBlipRecord.Options = @short;
				return escherBlipRecord;
			}
			ConstructorInfo constructorInfo = null;
			if (DefaultEscherRecordFactory.recordsMap.ContainsKey(short2))
			{
				constructorInfo = DefaultEscherRecordFactory.recordsMap[short2];
			}
			EscherRecord escherRecord = null;
			if (constructorInfo == null)
			{
				return new UnknownEscherRecord();
			}
			try
			{
				escherRecord = (EscherRecord)constructorInfo.Invoke(new object[0]);
			}
			catch (Exception)
			{
				return new UnknownEscherRecord();
			}
			escherRecord.RecordId = short2;
			escherRecord.Options = @short;
			return escherRecord;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00019C10 File Offset: 0x00017E10
		private static Dictionary<short, ConstructorInfo> RecordsToMap(Type[] records)
		{
			Dictionary<short, ConstructorInfo> dictionary = new Dictionary<short, ConstructorInfo>();
			Type[] types = new Type[0];
			foreach (Type type in records)
			{
				short key = 0;
				try
				{
					key = (short)type.GetField("RECORD_ID").GetValue(null);
				}
				catch (Exception)
				{
					throw new RecordFormatException("Unable to determine record types");
				}
				ConstructorInfo constructor;
				try
				{
					constructor = type.GetConstructor(types);
				}
				catch (Exception e)
				{
					throw new RuntimeException(e);
				}
				dictionary.Add(key, constructor);
			}
			return dictionary;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00019CA4 File Offset: 0x00017EA4
		public static bool IsContainer(short options, short recordId)
		{
			return (recordId >= -4096 && recordId <= -4091) || (recordId != -4083 && (options & 15) == 15);
		}

		// Token: 0x040004C6 RID: 1222
		private static Type[] escherRecordClasses = new Type[]
		{
			typeof(EscherBSERecord),
			typeof(EscherOptRecord),
			typeof(EscherTertiaryOptRecord),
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

		// Token: 0x040004C7 RID: 1223
		private static Dictionary<short, ConstructorInfo> recordsMap = DefaultEscherRecordFactory.RecordsToMap(DefaultEscherRecordFactory.escherRecordClasses);
	}
}
