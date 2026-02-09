using System;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000086 RID: 134
	public enum FieldType
	{
		// Token: 0x04000245 RID: 581
		[FieldMapping(MappedType.Double, WireFormat.WireType.Fixed64)]
		Double,
		// Token: 0x04000246 RID: 582
		[FieldMapping(MappedType.Single, WireFormat.WireType.Fixed32)]
		Float,
		// Token: 0x04000247 RID: 583
		[FieldMapping(MappedType.Int64, WireFormat.WireType.Varint)]
		Int64,
		// Token: 0x04000248 RID: 584
		[FieldMapping(MappedType.UInt64, WireFormat.WireType.Varint)]
		UInt64,
		// Token: 0x04000249 RID: 585
		[FieldMapping(MappedType.Int32, WireFormat.WireType.Varint)]
		Int32,
		// Token: 0x0400024A RID: 586
		[FieldMapping(MappedType.UInt64, WireFormat.WireType.Fixed64)]
		Fixed64,
		// Token: 0x0400024B RID: 587
		[FieldMapping(MappedType.UInt32, WireFormat.WireType.Fixed32)]
		Fixed32,
		// Token: 0x0400024C RID: 588
		[FieldMapping(MappedType.Boolean, WireFormat.WireType.Varint)]
		Bool,
		// Token: 0x0400024D RID: 589
		[FieldMapping(MappedType.String, WireFormat.WireType.LengthDelimited)]
		String,
		// Token: 0x0400024E RID: 590
		[FieldMapping(MappedType.Message, WireFormat.WireType.StartGroup)]
		Group,
		// Token: 0x0400024F RID: 591
		[FieldMapping(MappedType.Message, WireFormat.WireType.LengthDelimited)]
		Message,
		// Token: 0x04000250 RID: 592
		[FieldMapping(MappedType.ByteString, WireFormat.WireType.LengthDelimited)]
		Bytes,
		// Token: 0x04000251 RID: 593
		[FieldMapping(MappedType.UInt32, WireFormat.WireType.Varint)]
		UInt32,
		// Token: 0x04000252 RID: 594
		[FieldMapping(MappedType.Int32, WireFormat.WireType.Fixed32)]
		SFixed32,
		// Token: 0x04000253 RID: 595
		[FieldMapping(MappedType.Int64, WireFormat.WireType.Fixed64)]
		SFixed64,
		// Token: 0x04000254 RID: 596
		[FieldMapping(MappedType.Int32, WireFormat.WireType.Varint)]
		SInt32,
		// Token: 0x04000255 RID: 597
		[FieldMapping(MappedType.Int64, WireFormat.WireType.Varint)]
		SInt64,
		// Token: 0x04000256 RID: 598
		[FieldMapping(MappedType.Enum, WireFormat.WireType.Varint)]
		Enum
	}
}
