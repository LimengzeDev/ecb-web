using System;
using System.Data.SqlTypes;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000076 RID: 118
	internal sealed class MemoryRecordBuffer : SmiRecordBuffer
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x00048FC4 File Offset: 0x000483C4
		internal MemoryRecordBuffer(SmiMetaData[] metaData)
		{
			this._buffer = new SqlRecordBuffer[metaData.Length];
			for (int i = 0; i < this._buffer.Length; i++)
			{
				this._buffer[i] = new SqlRecordBuffer(metaData[i]);
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00049008 File Offset: 0x00048408
		public override bool IsDBNull(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].IsNull;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00049024 File Offset: 0x00048424
		public override SmiMetaData GetVariantType(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].VariantType;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00049040 File Offset: 0x00048440
		public override bool GetBoolean(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Boolean;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0004905C File Offset: 0x0004845C
		public override byte GetByte(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Byte;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00049078 File Offset: 0x00048478
		public override long GetBytesLength(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].BytesLength;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00049094 File Offset: 0x00048494
		public override int GetBytes(SmiEventSink sink, int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			return this._buffer[ordinal].GetBytes(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x000490B8 File Offset: 0x000484B8
		public override long GetCharsLength(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].CharsLength;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000490D4 File Offset: 0x000484D4
		public override int GetChars(SmiEventSink sink, int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			return this._buffer[ordinal].GetChars(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x000490F8 File Offset: 0x000484F8
		public override string GetString(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].String;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00049114 File Offset: 0x00048514
		public override short GetInt16(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Int16;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00049130 File Offset: 0x00048530
		public override int GetInt32(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Int32;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0004914C File Offset: 0x0004854C
		public override long GetInt64(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Int64;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00049168 File Offset: 0x00048568
		public override float GetSingle(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Single;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00049184 File Offset: 0x00048584
		public override double GetDouble(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Double;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x000491A0 File Offset: 0x000485A0
		public override SqlDecimal GetSqlDecimal(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].SqlDecimal;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x000491BC File Offset: 0x000485BC
		public override DateTime GetDateTime(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].DateTime;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x000491D8 File Offset: 0x000485D8
		public override Guid GetGuid(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].Guid;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x000491F4 File Offset: 0x000485F4
		public override TimeSpan GetTimeSpan(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].TimeSpan;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00049210 File Offset: 0x00048610
		public override DateTimeOffset GetDateTimeOffset(SmiEventSink sink, int ordinal)
		{
			return this._buffer[ordinal].DateTimeOffset;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0004922C File Offset: 0x0004862C
		public override void SetDBNull(SmiEventSink sink, int ordinal)
		{
			this._buffer[ordinal].SetNull();
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00049248 File Offset: 0x00048648
		public override void SetBoolean(SmiEventSink sink, int ordinal, bool value)
		{
			this._buffer[ordinal].Boolean = value;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00049264 File Offset: 0x00048664
		public override void SetByte(SmiEventSink sink, int ordinal, byte value)
		{
			this._buffer[ordinal].Byte = value;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00049280 File Offset: 0x00048680
		public override int SetBytes(SmiEventSink sink, int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			return this._buffer[ordinal].SetBytes(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x000492A4 File Offset: 0x000486A4
		public override void SetBytesLength(SmiEventSink sink, int ordinal, long length)
		{
			this._buffer[ordinal].BytesLength = length;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x000492C0 File Offset: 0x000486C0
		public override int SetChars(SmiEventSink sink, int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			return this._buffer[ordinal].SetChars(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x000492E4 File Offset: 0x000486E4
		public override void SetCharsLength(SmiEventSink sink, int ordinal, long length)
		{
			this._buffer[ordinal].CharsLength = length;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00049300 File Offset: 0x00048700
		public override void SetString(SmiEventSink sink, int ordinal, string value, int offset, int length)
		{
			this._buffer[ordinal].String = value.Substring(offset, length);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00049324 File Offset: 0x00048724
		public override void SetInt16(SmiEventSink sink, int ordinal, short value)
		{
			this._buffer[ordinal].Int16 = value;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00049340 File Offset: 0x00048740
		public override void SetInt32(SmiEventSink sink, int ordinal, int value)
		{
			this._buffer[ordinal].Int32 = value;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0004935C File Offset: 0x0004875C
		public override void SetInt64(SmiEventSink sink, int ordinal, long value)
		{
			this._buffer[ordinal].Int64 = value;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00049378 File Offset: 0x00048778
		public override void SetSingle(SmiEventSink sink, int ordinal, float value)
		{
			this._buffer[ordinal].Single = value;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00049394 File Offset: 0x00048794
		public override void SetDouble(SmiEventSink sink, int ordinal, double value)
		{
			this._buffer[ordinal].Double = value;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x000493B0 File Offset: 0x000487B0
		public override void SetSqlDecimal(SmiEventSink sink, int ordinal, SqlDecimal value)
		{
			this._buffer[ordinal].SqlDecimal = value;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000493CC File Offset: 0x000487CC
		public override void SetDateTime(SmiEventSink sink, int ordinal, DateTime value)
		{
			this._buffer[ordinal].DateTime = value;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000493E8 File Offset: 0x000487E8
		public override void SetGuid(SmiEventSink sink, int ordinal, Guid value)
		{
			this._buffer[ordinal].Guid = value;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00049404 File Offset: 0x00048804
		public override void SetTimeSpan(SmiEventSink sink, int ordinal, TimeSpan value)
		{
			this._buffer[ordinal].TimeSpan = value;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00049420 File Offset: 0x00048820
		public override void SetDateTimeOffset(SmiEventSink sink, int ordinal, DateTimeOffset value)
		{
			this._buffer[ordinal].DateTimeOffset = value;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0004943C File Offset: 0x0004883C
		public override void SetVariantMetaData(SmiEventSink sink, int ordinal, SmiMetaData metaData)
		{
			this._buffer[ordinal].VariantType = metaData;
		}

		// Token: 0x04000251 RID: 593
		private SqlRecordBuffer[] _buffer;
	}
}
