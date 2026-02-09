using System;
using System.Collections;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200001A RID: 26
	public interface ICodedOutputStream
	{
		// Token: 0x0600011F RID: 287
		void WriteMessageStart();

		// Token: 0x06000120 RID: 288
		void WriteMessageEnd();

		// Token: 0x06000121 RID: 289
		void Flush();

		// Token: 0x06000122 RID: 290
		[Obsolete]
		void WriteUnknownGroup(int fieldNumber, IMessageLite value);

		// Token: 0x06000123 RID: 291
		void WriteUnknownBytes(int fieldNumber, ByteString value);

		// Token: 0x06000124 RID: 292
		[CLSCompliant(false)]
		void WriteUnknownField(int fieldNumber, WireFormat.WireType wireType, ulong value);

		// Token: 0x06000125 RID: 293
		void WriteMessageSetExtension(int fieldNumber, string fieldName, IMessageLite value);

		// Token: 0x06000126 RID: 294
		void WriteMessageSetExtension(int fieldNumber, string fieldName, ByteString value);

		// Token: 0x06000127 RID: 295
		void WriteField(FieldType fieldType, int fieldNumber, string fieldName, object value);

		// Token: 0x06000128 RID: 296
		void WriteDouble(int fieldNumber, string fieldName, double value);

		// Token: 0x06000129 RID: 297
		void WriteFloat(int fieldNumber, string fieldName, float value);

		// Token: 0x0600012A RID: 298
		[CLSCompliant(false)]
		void WriteUInt64(int fieldNumber, string fieldName, ulong value);

		// Token: 0x0600012B RID: 299
		void WriteInt64(int fieldNumber, string fieldName, long value);

		// Token: 0x0600012C RID: 300
		void WriteInt32(int fieldNumber, string fieldName, int value);

		// Token: 0x0600012D RID: 301
		[CLSCompliant(false)]
		void WriteFixed64(int fieldNumber, string fieldName, ulong value);

		// Token: 0x0600012E RID: 302
		[CLSCompliant(false)]
		void WriteFixed32(int fieldNumber, string fieldName, uint value);

		// Token: 0x0600012F RID: 303
		void WriteBool(int fieldNumber, string fieldName, bool value);

		// Token: 0x06000130 RID: 304
		void WriteString(int fieldNumber, string fieldName, string value);

		// Token: 0x06000131 RID: 305
		void WriteGroup(int fieldNumber, string fieldName, IMessageLite value);

		// Token: 0x06000132 RID: 306
		void WriteMessage(int fieldNumber, string fieldName, IMessageLite value);

		// Token: 0x06000133 RID: 307
		void WriteBytes(int fieldNumber, string fieldName, ByteString value);

		// Token: 0x06000134 RID: 308
		[CLSCompliant(false)]
		void WriteUInt32(int fieldNumber, string fieldName, uint value);

		// Token: 0x06000135 RID: 309
		void WriteEnum(int fieldNumber, string fieldName, int value, object rawValue);

		// Token: 0x06000136 RID: 310
		void WriteSFixed32(int fieldNumber, string fieldName, int value);

		// Token: 0x06000137 RID: 311
		void WriteSFixed64(int fieldNumber, string fieldName, long value);

		// Token: 0x06000138 RID: 312
		void WriteSInt32(int fieldNumber, string fieldName, int value);

		// Token: 0x06000139 RID: 313
		void WriteSInt64(int fieldNumber, string fieldName, long value);

		// Token: 0x0600013A RID: 314
		void WriteArray(FieldType fieldType, int fieldNumber, string fieldName, IEnumerable list);

		// Token: 0x0600013B RID: 315
		void WriteGroupArray<T>(int fieldNumber, string fieldName, IEnumerable<T> list) where T : IMessageLite;

		// Token: 0x0600013C RID: 316
		void WriteMessageArray<T>(int fieldNumber, string fieldName, IEnumerable<T> list) where T : IMessageLite;

		// Token: 0x0600013D RID: 317
		void WriteStringArray(int fieldNumber, string fieldName, IEnumerable<string> list);

		// Token: 0x0600013E RID: 318
		void WriteBytesArray(int fieldNumber, string fieldName, IEnumerable<ByteString> list);

		// Token: 0x0600013F RID: 319
		void WriteBoolArray(int fieldNumber, string fieldName, IEnumerable<bool> list);

		// Token: 0x06000140 RID: 320
		void WriteInt32Array(int fieldNumber, string fieldName, IEnumerable<int> list);

		// Token: 0x06000141 RID: 321
		void WriteSInt32Array(int fieldNumber, string fieldName, IEnumerable<int> list);

		// Token: 0x06000142 RID: 322
		void WriteUInt32Array(int fieldNumber, string fieldName, IEnumerable<uint> list);

		// Token: 0x06000143 RID: 323
		void WriteFixed32Array(int fieldNumber, string fieldName, IEnumerable<uint> list);

		// Token: 0x06000144 RID: 324
		void WriteSFixed32Array(int fieldNumber, string fieldName, IEnumerable<int> list);

		// Token: 0x06000145 RID: 325
		void WriteInt64Array(int fieldNumber, string fieldName, IEnumerable<long> list);

		// Token: 0x06000146 RID: 326
		void WriteSInt64Array(int fieldNumber, string fieldName, IEnumerable<long> list);

		// Token: 0x06000147 RID: 327
		void WriteUInt64Array(int fieldNumber, string fieldName, IEnumerable<ulong> list);

		// Token: 0x06000148 RID: 328
		void WriteFixed64Array(int fieldNumber, string fieldName, IEnumerable<ulong> list);

		// Token: 0x06000149 RID: 329
		void WriteSFixed64Array(int fieldNumber, string fieldName, IEnumerable<long> list);

		// Token: 0x0600014A RID: 330
		void WriteDoubleArray(int fieldNumber, string fieldName, IEnumerable<double> list);

		// Token: 0x0600014B RID: 331
		void WriteFloatArray(int fieldNumber, string fieldName, IEnumerable<float> list);

		// Token: 0x0600014C RID: 332
		[CLSCompliant(false)]
		void WriteEnumArray<T>(int fieldNumber, string fieldName, IEnumerable<T> list) where T : struct, IComparable, IFormattable, IConvertible;

		// Token: 0x0600014D RID: 333
		void WritePackedArray(FieldType fieldType, int fieldNumber, string fieldName, IEnumerable list);

		// Token: 0x0600014E RID: 334
		void WritePackedBoolArray(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<bool> list);

		// Token: 0x0600014F RID: 335
		void WritePackedInt32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<int> list);

		// Token: 0x06000150 RID: 336
		void WritePackedSInt32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<int> list);

		// Token: 0x06000151 RID: 337
		void WritePackedUInt32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<uint> list);

		// Token: 0x06000152 RID: 338
		void WritePackedFixed32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<uint> list);

		// Token: 0x06000153 RID: 339
		void WritePackedSFixed32Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<int> list);

		// Token: 0x06000154 RID: 340
		void WritePackedInt64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<long> list);

		// Token: 0x06000155 RID: 341
		void WritePackedSInt64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<long> list);

		// Token: 0x06000156 RID: 342
		void WritePackedUInt64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<ulong> list);

		// Token: 0x06000157 RID: 343
		void WritePackedFixed64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<ulong> list);

		// Token: 0x06000158 RID: 344
		void WritePackedSFixed64Array(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<long> list);

		// Token: 0x06000159 RID: 345
		void WritePackedDoubleArray(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<double> list);

		// Token: 0x0600015A RID: 346
		void WritePackedFloatArray(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<float> list);

		// Token: 0x0600015B RID: 347
		[CLSCompliant(false)]
		void WritePackedEnumArray<T>(int fieldNumber, string fieldName, int calculatedSize, IEnumerable<T> list) where T : struct, IComparable, IFormattable, IConvertible;
	}
}
