using System;
using System.Data.SqlTypes;
using System.Diagnostics;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x02000234 RID: 564
	internal class TdsRecordBufferSetter : SmiRecordBuffer
	{
		// Token: 0x060022F0 RID: 8944 RVA: 0x000F2E64 File Offset: 0x000F2264
		internal TdsRecordBufferSetter(TdsParserStateObject stateObj, SmiMetaData md)
		{
			this._fieldSetters = new TdsValueSetter[md.FieldMetaData.Count];
			for (int i = 0; i < md.FieldMetaData.Count; i++)
			{
				this._fieldSetters[i] = new TdsValueSetter(stateObj, md.FieldMetaData[i]);
			}
			this._stateObj = stateObj;
			this._metaData = md;
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060022F1 RID: 8945 RVA: 0x000F2ECC File Offset: 0x000F22CC
		internal override bool CanGet
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060022F2 RID: 8946 RVA: 0x000F2EDC File Offset: 0x000F22DC
		internal override bool CanSet
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x000F2EEC File Offset: 0x000F22EC
		public override void Close(SmiEventSink eventSink)
		{
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x000F2EFC File Offset: 0x000F22FC
		public override void SetDBNull(SmiEventSink sink, int ordinal)
		{
			this._fieldSetters[ordinal].SetDBNull();
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x000F2F18 File Offset: 0x000F2318
		public override void SetBoolean(SmiEventSink sink, int ordinal, bool value)
		{
			this._fieldSetters[ordinal].SetBoolean(value);
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x000F2F34 File Offset: 0x000F2334
		public override void SetByte(SmiEventSink sink, int ordinal, byte value)
		{
			this._fieldSetters[ordinal].SetByte(value);
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x000F2F50 File Offset: 0x000F2350
		public override int SetBytes(SmiEventSink sink, int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			return this._fieldSetters[ordinal].SetBytes(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000F2F74 File Offset: 0x000F2374
		public override void SetBytesLength(SmiEventSink sink, int ordinal, long length)
		{
			this._fieldSetters[ordinal].SetBytesLength(length);
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x000F2F90 File Offset: 0x000F2390
		public override int SetChars(SmiEventSink sink, int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			return this._fieldSetters[ordinal].SetChars(fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x000F2FB4 File Offset: 0x000F23B4
		public override void SetCharsLength(SmiEventSink sink, int ordinal, long length)
		{
			this._fieldSetters[ordinal].SetCharsLength(length);
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x000F2FD0 File Offset: 0x000F23D0
		public override void SetString(SmiEventSink sink, int ordinal, string value, int offset, int length)
		{
			this._fieldSetters[ordinal].SetString(value, offset, length);
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x000F2FF0 File Offset: 0x000F23F0
		public override void SetInt16(SmiEventSink sink, int ordinal, short value)
		{
			this._fieldSetters[ordinal].SetInt16(value);
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x000F300C File Offset: 0x000F240C
		public override void SetInt32(SmiEventSink sink, int ordinal, int value)
		{
			this._fieldSetters[ordinal].SetInt32(value);
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x000F3028 File Offset: 0x000F2428
		public override void SetInt64(SmiEventSink sink, int ordinal, long value)
		{
			this._fieldSetters[ordinal].SetInt64(value);
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x000F3044 File Offset: 0x000F2444
		public override void SetSingle(SmiEventSink sink, int ordinal, float value)
		{
			this._fieldSetters[ordinal].SetSingle(value);
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x000F3060 File Offset: 0x000F2460
		public override void SetDouble(SmiEventSink sink, int ordinal, double value)
		{
			this._fieldSetters[ordinal].SetDouble(value);
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x000F307C File Offset: 0x000F247C
		public override void SetSqlDecimal(SmiEventSink sink, int ordinal, SqlDecimal value)
		{
			this._fieldSetters[ordinal].SetSqlDecimal(value);
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000F3098 File Offset: 0x000F2498
		public override void SetDateTime(SmiEventSink sink, int ordinal, DateTime value)
		{
			this._fieldSetters[ordinal].SetDateTime(value);
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x000F30B4 File Offset: 0x000F24B4
		public override void SetGuid(SmiEventSink sink, int ordinal, Guid value)
		{
			this._fieldSetters[ordinal].SetGuid(value);
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x000F30D0 File Offset: 0x000F24D0
		public override void SetTimeSpan(SmiEventSink sink, int ordinal, TimeSpan value)
		{
			this._fieldSetters[ordinal].SetTimeSpan(value);
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x000F30EC File Offset: 0x000F24EC
		public override void SetDateTimeOffset(SmiEventSink sink, int ordinal, DateTimeOffset value)
		{
			this._fieldSetters[ordinal].SetDateTimeOffset(value);
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x000F3108 File Offset: 0x000F2508
		public override void SetVariantMetaData(SmiEventSink sink, int ordinal, SmiMetaData metaData)
		{
			this._fieldSetters[ordinal].SetVariantType(metaData);
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x000F3124 File Offset: 0x000F2524
		internal override void NewElement(SmiEventSink sink)
		{
			this._stateObj.WriteByte(1);
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x000F3140 File Offset: 0x000F2540
		internal override void EndElements(SmiEventSink sink)
		{
			this._stateObj.WriteByte(0);
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x000F315C File Offset: 0x000F255C
		[Conditional("DEBUG")]
		private void CheckWritingToColumn(int ordinal)
		{
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x000F316C File Offset: 0x000F256C
		[Conditional("DEBUG")]
		private void SkipPossibleDefaultedColumns(int targetColumn)
		{
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x000F317C File Offset: 0x000F257C
		[Conditional("DEBUG")]
		internal void CheckSettingColumn(int ordinal)
		{
		}

		// Token: 0x0400152B RID: 5419
		private TdsValueSetter[] _fieldSetters;

		// Token: 0x0400152C RID: 5420
		private TdsParserStateObject _stateObj;

		// Token: 0x0400152D RID: 5421
		private SmiMetaData _metaData;
	}
}
