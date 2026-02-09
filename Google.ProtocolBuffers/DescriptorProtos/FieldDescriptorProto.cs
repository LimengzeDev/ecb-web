using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x0200004C RID: 76
	[DebuggerNonUserCode]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[CompilerGenerated]
	public sealed class FieldDescriptorProto : GeneratedMessage<FieldDescriptorProto, FieldDescriptorProto.Builder>, IDescriptorProto<FieldOptions>
	{
		// Token: 0x060005DA RID: 1498 RVA: 0x0000EAEC File Offset: 0x0000CCEC
		private FieldDescriptorProto()
		{
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x0000EB40 File Offset: 0x0000CD40
		public static FieldDescriptorProto DefaultInstance
		{
			get
			{
				return FieldDescriptorProto.defaultInstance;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0000EB47 File Offset: 0x0000CD47
		public override FieldDescriptorProto DefaultInstanceForType
		{
			get
			{
				return FieldDescriptorProto.DefaultInstance;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x0000EB4E File Offset: 0x0000CD4E
		protected override FieldDescriptorProto ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0000EB51 File Offset: 0x0000CD51
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FieldDescriptorProto__Descriptor;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0000EB58 File Offset: 0x0000CD58
		protected override FieldAccessorTable<FieldDescriptorProto, FieldDescriptorProto.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FieldDescriptorProto__FieldAccessorTable;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0000EB5F File Offset: 0x0000CD5F
		public bool HasName
		{
			get
			{
				return this.hasName;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0000EB67 File Offset: 0x0000CD67
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0000EB6F File Offset: 0x0000CD6F
		public bool HasNumber
		{
			get
			{
				return this.hasNumber;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0000EB77 File Offset: 0x0000CD77
		public int Number
		{
			get
			{
				return this.number_;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0000EB7F File Offset: 0x0000CD7F
		public bool HasLabel
		{
			get
			{
				return this.hasLabel;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0000EB87 File Offset: 0x0000CD87
		public FieldDescriptorProto.Types.Label Label
		{
			get
			{
				return this.label_;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0000EB8F File Offset: 0x0000CD8F
		public bool HasType
		{
			get
			{
				return this.hasType;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0000EB97 File Offset: 0x0000CD97
		public FieldDescriptorProto.Types.Type Type
		{
			get
			{
				return this.type_;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0000EB9F File Offset: 0x0000CD9F
		public bool HasTypeName
		{
			get
			{
				return this.hasTypeName;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x0000EBA7 File Offset: 0x0000CDA7
		public string TypeName
		{
			get
			{
				return this.typeName_;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0000EBAF File Offset: 0x0000CDAF
		public bool HasExtendee
		{
			get
			{
				return this.hasExtendee;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x0000EBB7 File Offset: 0x0000CDB7
		public string Extendee
		{
			get
			{
				return this.extendee_;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0000EBBF File Offset: 0x0000CDBF
		public bool HasDefaultValue
		{
			get
			{
				return this.hasDefaultValue;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0000EBC7 File Offset: 0x0000CDC7
		public string DefaultValue
		{
			get
			{
				return this.defaultValue_;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0000EBCF File Offset: 0x0000CDCF
		public bool HasOptions
		{
			get
			{
				return this.hasOptions;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0000EBD7 File Offset: 0x0000CDD7
		public FieldOptions Options
		{
			get
			{
				return this.options_ ?? FieldOptions.DefaultInstance;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0000EBE8 File Offset: 0x0000CDE8
		public override bool IsInitialized
		{
			get
			{
				return !this.HasOptions || this.Options.IsInitialized;
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0000EC04 File Offset: 0x0000CE04
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] fieldDescriptorProtoFieldNames = FieldDescriptorProto._fieldDescriptorProtoFieldNames;
			if (this.hasName)
			{
				output.WriteString(1, fieldDescriptorProtoFieldNames[3], this.Name);
			}
			if (this.hasExtendee)
			{
				output.WriteString(2, fieldDescriptorProtoFieldNames[1], this.Extendee);
			}
			if (this.hasNumber)
			{
				output.WriteInt32(3, fieldDescriptorProtoFieldNames[4], this.Number);
			}
			if (this.hasLabel)
			{
				output.WriteEnum(4, fieldDescriptorProtoFieldNames[2], (int)this.Label, this.Label);
			}
			if (this.hasType)
			{
				output.WriteEnum(5, fieldDescriptorProtoFieldNames[6], (int)this.Type, this.Type);
			}
			if (this.hasTypeName)
			{
				output.WriteString(6, fieldDescriptorProtoFieldNames[7], this.TypeName);
			}
			if (this.hasDefaultValue)
			{
				output.WriteString(7, fieldDescriptorProtoFieldNames[0], this.DefaultValue);
			}
			if (this.hasOptions)
			{
				output.WriteMessage(8, fieldDescriptorProtoFieldNames[5], this.Options);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0000ED00 File Offset: 0x0000CF00
		public override int SerializedSize
		{
			get
			{
				int num = this.memoizedSerializedSize;
				if (num != -1)
				{
					return num;
				}
				num = 0;
				if (this.hasName)
				{
					num += CodedOutputStream.ComputeStringSize(1, this.Name);
				}
				if (this.hasNumber)
				{
					num += CodedOutputStream.ComputeInt32Size(3, this.Number);
				}
				if (this.hasLabel)
				{
					num += CodedOutputStream.ComputeEnumSize(4, (int)this.Label);
				}
				if (this.hasType)
				{
					num += CodedOutputStream.ComputeEnumSize(5, (int)this.Type);
				}
				if (this.hasTypeName)
				{
					num += CodedOutputStream.ComputeStringSize(6, this.TypeName);
				}
				if (this.hasExtendee)
				{
					num += CodedOutputStream.ComputeStringSize(2, this.Extendee);
				}
				if (this.hasDefaultValue)
				{
					num += CodedOutputStream.ComputeStringSize(7, this.DefaultValue);
				}
				if (this.hasOptions)
				{
					num += CodedOutputStream.ComputeMessageSize(8, this.Options);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0000EDEA File Offset: 0x0000CFEA
		public static FieldDescriptorProto ParseFrom(ByteString data)
		{
			return FieldDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0000EDFC File Offset: 0x0000CFFC
		public static FieldDescriptorProto ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return FieldDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0000EE0F File Offset: 0x0000D00F
		public static FieldDescriptorProto ParseFrom(byte[] data)
		{
			return FieldDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0000EE21 File Offset: 0x0000D021
		public static FieldDescriptorProto ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return FieldDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0000EE34 File Offset: 0x0000D034
		public static FieldDescriptorProto ParseFrom(Stream input)
		{
			return FieldDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0000EE46 File Offset: 0x0000D046
		public static FieldDescriptorProto ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FieldDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0000EE59 File Offset: 0x0000D059
		public static FieldDescriptorProto ParseDelimitedFrom(Stream input)
		{
			return FieldDescriptorProto.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0000EE6B File Offset: 0x0000D06B
		public static FieldDescriptorProto ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FieldDescriptorProto.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0000EE7E File Offset: 0x0000D07E
		public static FieldDescriptorProto ParseFrom(ICodedInputStream input)
		{
			return FieldDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0000EE90 File Offset: 0x0000D090
		public static FieldDescriptorProto ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return FieldDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0000EEA3 File Offset: 0x0000D0A3
		private FieldDescriptorProto MakeReadOnly()
		{
			return this;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0000EEA6 File Offset: 0x0000D0A6
		public static FieldDescriptorProto.Builder CreateBuilder()
		{
			return new FieldDescriptorProto.Builder();
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0000EEAD File Offset: 0x0000D0AD
		public override FieldDescriptorProto.Builder ToBuilder()
		{
			return FieldDescriptorProto.CreateBuilder(this);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0000EEB5 File Offset: 0x0000D0B5
		public override FieldDescriptorProto.Builder CreateBuilderForType()
		{
			return new FieldDescriptorProto.Builder();
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0000EEBC File Offset: 0x0000D0BC
		public static FieldDescriptorProto.Builder CreateBuilder(FieldDescriptorProto prototype)
		{
			return new FieldDescriptorProto.Builder(prototype);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0000EEE8 File Offset: 0x0000D0E8
		static FieldDescriptorProto()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x04000110 RID: 272
		public const int NameFieldNumber = 1;

		// Token: 0x04000111 RID: 273
		public const int NumberFieldNumber = 3;

		// Token: 0x04000112 RID: 274
		public const int LabelFieldNumber = 4;

		// Token: 0x04000113 RID: 275
		public const int TypeFieldNumber = 5;

		// Token: 0x04000114 RID: 276
		public const int TypeNameFieldNumber = 6;

		// Token: 0x04000115 RID: 277
		public const int ExtendeeFieldNumber = 2;

		// Token: 0x04000116 RID: 278
		public const int DefaultValueFieldNumber = 7;

		// Token: 0x04000117 RID: 279
		public const int OptionsFieldNumber = 8;

		// Token: 0x04000118 RID: 280
		private static readonly FieldDescriptorProto defaultInstance = new FieldDescriptorProto().MakeReadOnly();

		// Token: 0x04000119 RID: 281
		private static readonly string[] _fieldDescriptorProtoFieldNames = new string[]
		{
			"default_value",
			"extendee",
			"label",
			"name",
			"number",
			"options",
			"type",
			"type_name"
		};

		// Token: 0x0400011A RID: 282
		private static readonly uint[] _fieldDescriptorProtoFieldTags = new uint[]
		{
			58U,
			18U,
			32U,
			10U,
			24U,
			66U,
			40U,
			50U
		};

		// Token: 0x0400011B RID: 283
		private bool hasName;

		// Token: 0x0400011C RID: 284
		private string name_ = "";

		// Token: 0x0400011D RID: 285
		private bool hasNumber;

		// Token: 0x0400011E RID: 286
		private int number_;

		// Token: 0x0400011F RID: 287
		private bool hasLabel;

		// Token: 0x04000120 RID: 288
		private FieldDescriptorProto.Types.Label label_ = FieldDescriptorProto.Types.Label.LABEL_OPTIONAL;

		// Token: 0x04000121 RID: 289
		private bool hasType;

		// Token: 0x04000122 RID: 290
		private FieldDescriptorProto.Types.Type type_ = FieldDescriptorProto.Types.Type.TYPE_DOUBLE;

		// Token: 0x04000123 RID: 291
		private bool hasTypeName;

		// Token: 0x04000124 RID: 292
		private string typeName_ = "";

		// Token: 0x04000125 RID: 293
		private bool hasExtendee;

		// Token: 0x04000126 RID: 294
		private string extendee_ = "";

		// Token: 0x04000127 RID: 295
		private bool hasDefaultValue;

		// Token: 0x04000128 RID: 296
		private string defaultValue_ = "";

		// Token: 0x04000129 RID: 297
		private bool hasOptions;

		// Token: 0x0400012A RID: 298
		private FieldOptions options_;

		// Token: 0x0400012B RID: 299
		private int memoizedSerializedSize = -1;

		// Token: 0x0200004D RID: 77
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public static class Types
		{
			// Token: 0x0200004E RID: 78
			[GeneratedCode("ProtoGen", "2.4.1.473")]
			[CompilerGenerated]
			public enum Type
			{
				// Token: 0x0400012D RID: 301
				TYPE_DOUBLE = 1,
				// Token: 0x0400012E RID: 302
				TYPE_FLOAT,
				// Token: 0x0400012F RID: 303
				TYPE_INT64,
				// Token: 0x04000130 RID: 304
				TYPE_UINT64,
				// Token: 0x04000131 RID: 305
				TYPE_INT32,
				// Token: 0x04000132 RID: 306
				TYPE_FIXED64,
				// Token: 0x04000133 RID: 307
				TYPE_FIXED32,
				// Token: 0x04000134 RID: 308
				TYPE_BOOL,
				// Token: 0x04000135 RID: 309
				TYPE_STRING,
				// Token: 0x04000136 RID: 310
				TYPE_GROUP,
				// Token: 0x04000137 RID: 311
				TYPE_MESSAGE,
				// Token: 0x04000138 RID: 312
				TYPE_BYTES,
				// Token: 0x04000139 RID: 313
				TYPE_UINT32,
				// Token: 0x0400013A RID: 314
				TYPE_ENUM,
				// Token: 0x0400013B RID: 315
				TYPE_SFIXED32,
				// Token: 0x0400013C RID: 316
				TYPE_SFIXED64,
				// Token: 0x0400013D RID: 317
				TYPE_SINT32,
				// Token: 0x0400013E RID: 318
				TYPE_SINT64
			}

			// Token: 0x0200004F RID: 79
			[GeneratedCode("ProtoGen", "2.4.1.473")]
			[CompilerGenerated]
			public enum Label
			{
				// Token: 0x04000140 RID: 320
				LABEL_OPTIONAL = 1,
				// Token: 0x04000141 RID: 321
				LABEL_REQUIRED,
				// Token: 0x04000142 RID: 322
				LABEL_REPEATED
			}
		}

		// Token: 0x02000050 RID: 80
		[CompilerGenerated]
		[DebuggerNonUserCode]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		public sealed class Builder : GeneratedBuilder<FieldDescriptorProto, FieldDescriptorProto.Builder>
		{
			// Token: 0x17000186 RID: 390
			// (get) Token: 0x06000603 RID: 1539 RVA: 0x0000EF73 File Offset: 0x0000D173
			protected override FieldDescriptorProto.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000604 RID: 1540 RVA: 0x0000EF76 File Offset: 0x0000D176
			public Builder()
			{
				this.result = FieldDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000605 RID: 1541 RVA: 0x0000EF90 File Offset: 0x0000D190
			internal Builder(FieldDescriptorProto cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000606 RID: 1542 RVA: 0x0000EFA8 File Offset: 0x0000D1A8
			private FieldDescriptorProto PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					FieldDescriptorProto other = this.result;
					this.result = new FieldDescriptorProto();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x17000187 RID: 391
			// (get) Token: 0x06000607 RID: 1543 RVA: 0x0000EFE4 File Offset: 0x0000D1E4
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x17000188 RID: 392
			// (get) Token: 0x06000608 RID: 1544 RVA: 0x0000EFF1 File Offset: 0x0000D1F1
			protected override FieldDescriptorProto MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000609 RID: 1545 RVA: 0x0000EFF9 File Offset: 0x0000D1F9
			public override FieldDescriptorProto.Builder Clear()
			{
				this.result = FieldDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x0600060A RID: 1546 RVA: 0x0000F00E File Offset: 0x0000D20E
			public override FieldDescriptorProto.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new FieldDescriptorProto.Builder(this.result);
				}
				return new FieldDescriptorProto.Builder().MergeFrom(this.result);
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x0600060B RID: 1547 RVA: 0x0000F034 File Offset: 0x0000D234
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return FieldDescriptorProto.Descriptor;
				}
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x0600060C RID: 1548 RVA: 0x0000F03B File Offset: 0x0000D23B
			public override FieldDescriptorProto DefaultInstanceForType
			{
				get
				{
					return FieldDescriptorProto.DefaultInstance;
				}
			}

			// Token: 0x0600060D RID: 1549 RVA: 0x0000F042 File Offset: 0x0000D242
			public override FieldDescriptorProto BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x0600060E RID: 1550 RVA: 0x0000F065 File Offset: 0x0000D265
			public override FieldDescriptorProto.Builder MergeFrom(IMessage other)
			{
				if (other is FieldDescriptorProto)
				{
					return this.MergeFrom((FieldDescriptorProto)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x0600060F RID: 1551 RVA: 0x0000F088 File Offset: 0x0000D288
			public override FieldDescriptorProto.Builder MergeFrom(FieldDescriptorProto other)
			{
				if (other == FieldDescriptorProto.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasName)
				{
					this.Name = other.Name;
				}
				if (other.HasNumber)
				{
					this.Number = other.Number;
				}
				if (other.HasLabel)
				{
					this.Label = other.Label;
				}
				if (other.HasType)
				{
					this.Type = other.Type;
				}
				if (other.HasTypeName)
				{
					this.TypeName = other.TypeName;
				}
				if (other.HasExtendee)
				{
					this.Extendee = other.Extendee;
				}
				if (other.HasDefaultValue)
				{
					this.DefaultValue = other.DefaultValue;
				}
				if (other.HasOptions)
				{
					this.MergeOptions(other.Options);
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x06000610 RID: 1552 RVA: 0x0000F155 File Offset: 0x0000D355
			public override FieldDescriptorProto.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x06000611 RID: 1553 RVA: 0x0000F164 File Offset: 0x0000D364
			public override FieldDescriptorProto.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(FieldDescriptorProto._fieldDescriptorProtoFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = FieldDescriptorProto._fieldDescriptorProtoFieldTags[num2];
					}
					uint num3 = num;
					if (num3 <= 24U)
					{
						if (num3 <= 10U)
						{
							if (num3 == 0U)
							{
								throw InvalidProtocolBufferException.InvalidTag();
							}
							if (num3 == 10U)
							{
								this.result.hasName = input.ReadString(ref this.result.name_);
								continue;
							}
						}
						else
						{
							if (num3 == 18U)
							{
								this.result.hasExtendee = input.ReadString(ref this.result.extendee_);
								continue;
							}
							if (num3 == 24U)
							{
								this.result.hasNumber = input.ReadInt32(ref this.result.number_);
								continue;
							}
						}
					}
					else if (num3 <= 40U)
					{
						if (num3 != 32U)
						{
							if (num3 == 40U)
							{
								object obj;
								if (input.ReadEnum<FieldDescriptorProto.Types.Type>(ref this.result.type_, out obj))
								{
									this.result.hasType = true;
									continue;
								}
								if (obj is int)
								{
									if (builder == null)
									{
										builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
									}
									builder.MergeVarintField(5, (ulong)((long)((int)obj)));
									continue;
								}
								continue;
							}
						}
						else
						{
							object obj2;
							if (input.ReadEnum<FieldDescriptorProto.Types.Label>(ref this.result.label_, out obj2))
							{
								this.result.hasLabel = true;
								continue;
							}
							if (obj2 is int)
							{
								if (builder == null)
								{
									builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
								}
								builder.MergeVarintField(4, (ulong)((long)((int)obj2)));
								continue;
							}
							continue;
						}
					}
					else
					{
						if (num3 == 50U)
						{
							this.result.hasTypeName = input.ReadString(ref this.result.typeName_);
							continue;
						}
						if (num3 == 58U)
						{
							this.result.hasDefaultValue = input.ReadString(ref this.result.defaultValue_);
							continue;
						}
						if (num3 == 66U)
						{
							FieldOptions.Builder builder2 = FieldOptions.CreateBuilder();
							if (this.result.hasOptions)
							{
								builder2.MergeFrom(this.Options);
							}
							input.ReadMessage(builder2, extensionRegistry);
							this.Options = builder2.BuildPartial();
							continue;
						}
					}
					if (WireFormat.IsEndGroupTag(num))
					{
						if (builder != null)
						{
							this.UnknownFields = builder.Build();
						}
						return this;
					}
					if (builder == null)
					{
						builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
					}
					this.ParseUnknownField(input, builder, extensionRegistry, num, text);
				}
				if (builder != null)
				{
					this.UnknownFields = builder.Build();
				}
				return this;
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x06000612 RID: 1554 RVA: 0x0000F40C File Offset: 0x0000D60C
			public bool HasName
			{
				get
				{
					return this.result.hasName;
				}
			}

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x06000613 RID: 1555 RVA: 0x0000F419 File Offset: 0x0000D619
			// (set) Token: 0x06000614 RID: 1556 RVA: 0x0000F426 File Offset: 0x0000D626
			public string Name
			{
				get
				{
					return this.result.Name;
				}
				set
				{
					this.SetName(value);
				}
			}

			// Token: 0x06000615 RID: 1557 RVA: 0x0000F430 File Offset: 0x0000D630
			public FieldDescriptorProto.Builder SetName(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasName = true;
				this.result.name_ = value;
				return this;
			}

			// Token: 0x06000616 RID: 1558 RVA: 0x0000F45D File Offset: 0x0000D65D
			public FieldDescriptorProto.Builder ClearName()
			{
				this.PrepareBuilder();
				this.result.hasName = false;
				this.result.name_ = "";
				return this;
			}

			// Token: 0x1700018D RID: 397
			// (get) Token: 0x06000617 RID: 1559 RVA: 0x0000F483 File Offset: 0x0000D683
			public bool HasNumber
			{
				get
				{
					return this.result.hasNumber;
				}
			}

			// Token: 0x1700018E RID: 398
			// (get) Token: 0x06000618 RID: 1560 RVA: 0x0000F490 File Offset: 0x0000D690
			// (set) Token: 0x06000619 RID: 1561 RVA: 0x0000F49D File Offset: 0x0000D69D
			public int Number
			{
				get
				{
					return this.result.Number;
				}
				set
				{
					this.SetNumber(value);
				}
			}

			// Token: 0x0600061A RID: 1562 RVA: 0x0000F4A7 File Offset: 0x0000D6A7
			public FieldDescriptorProto.Builder SetNumber(int value)
			{
				this.PrepareBuilder();
				this.result.hasNumber = true;
				this.result.number_ = value;
				return this;
			}

			// Token: 0x0600061B RID: 1563 RVA: 0x0000F4C9 File Offset: 0x0000D6C9
			public FieldDescriptorProto.Builder ClearNumber()
			{
				this.PrepareBuilder();
				this.result.hasNumber = false;
				this.result.number_ = 0;
				return this;
			}

			// Token: 0x1700018F RID: 399
			// (get) Token: 0x0600061C RID: 1564 RVA: 0x0000F4EB File Offset: 0x0000D6EB
			public bool HasLabel
			{
				get
				{
					return this.result.hasLabel;
				}
			}

			// Token: 0x17000190 RID: 400
			// (get) Token: 0x0600061D RID: 1565 RVA: 0x0000F4F8 File Offset: 0x0000D6F8
			// (set) Token: 0x0600061E RID: 1566 RVA: 0x0000F505 File Offset: 0x0000D705
			public FieldDescriptorProto.Types.Label Label
			{
				get
				{
					return this.result.Label;
				}
				set
				{
					this.SetLabel(value);
				}
			}

			// Token: 0x0600061F RID: 1567 RVA: 0x0000F50F File Offset: 0x0000D70F
			public FieldDescriptorProto.Builder SetLabel(FieldDescriptorProto.Types.Label value)
			{
				this.PrepareBuilder();
				this.result.hasLabel = true;
				this.result.label_ = value;
				return this;
			}

			// Token: 0x06000620 RID: 1568 RVA: 0x0000F531 File Offset: 0x0000D731
			public FieldDescriptorProto.Builder ClearLabel()
			{
				this.PrepareBuilder();
				this.result.hasLabel = false;
				this.result.label_ = FieldDescriptorProto.Types.Label.LABEL_OPTIONAL;
				return this;
			}

			// Token: 0x17000191 RID: 401
			// (get) Token: 0x06000621 RID: 1569 RVA: 0x0000F553 File Offset: 0x0000D753
			public bool HasType
			{
				get
				{
					return this.result.hasType;
				}
			}

			// Token: 0x17000192 RID: 402
			// (get) Token: 0x06000622 RID: 1570 RVA: 0x0000F560 File Offset: 0x0000D760
			// (set) Token: 0x06000623 RID: 1571 RVA: 0x0000F56D File Offset: 0x0000D76D
			public FieldDescriptorProto.Types.Type Type
			{
				get
				{
					return this.result.Type;
				}
				set
				{
					this.SetType(value);
				}
			}

			// Token: 0x06000624 RID: 1572 RVA: 0x0000F577 File Offset: 0x0000D777
			public FieldDescriptorProto.Builder SetType(FieldDescriptorProto.Types.Type value)
			{
				this.PrepareBuilder();
				this.result.hasType = true;
				this.result.type_ = value;
				return this;
			}

			// Token: 0x06000625 RID: 1573 RVA: 0x0000F599 File Offset: 0x0000D799
			public FieldDescriptorProto.Builder ClearType()
			{
				this.PrepareBuilder();
				this.result.hasType = false;
				this.result.type_ = FieldDescriptorProto.Types.Type.TYPE_DOUBLE;
				return this;
			}

			// Token: 0x17000193 RID: 403
			// (get) Token: 0x06000626 RID: 1574 RVA: 0x0000F5BB File Offset: 0x0000D7BB
			public bool HasTypeName
			{
				get
				{
					return this.result.hasTypeName;
				}
			}

			// Token: 0x17000194 RID: 404
			// (get) Token: 0x06000627 RID: 1575 RVA: 0x0000F5C8 File Offset: 0x0000D7C8
			// (set) Token: 0x06000628 RID: 1576 RVA: 0x0000F5D5 File Offset: 0x0000D7D5
			public string TypeName
			{
				get
				{
					return this.result.TypeName;
				}
				set
				{
					this.SetTypeName(value);
				}
			}

			// Token: 0x06000629 RID: 1577 RVA: 0x0000F5DF File Offset: 0x0000D7DF
			public FieldDescriptorProto.Builder SetTypeName(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasTypeName = true;
				this.result.typeName_ = value;
				return this;
			}

			// Token: 0x0600062A RID: 1578 RVA: 0x0000F60C File Offset: 0x0000D80C
			public FieldDescriptorProto.Builder ClearTypeName()
			{
				this.PrepareBuilder();
				this.result.hasTypeName = false;
				this.result.typeName_ = "";
				return this;
			}

			// Token: 0x17000195 RID: 405
			// (get) Token: 0x0600062B RID: 1579 RVA: 0x0000F632 File Offset: 0x0000D832
			public bool HasExtendee
			{
				get
				{
					return this.result.hasExtendee;
				}
			}

			// Token: 0x17000196 RID: 406
			// (get) Token: 0x0600062C RID: 1580 RVA: 0x0000F63F File Offset: 0x0000D83F
			// (set) Token: 0x0600062D RID: 1581 RVA: 0x0000F64C File Offset: 0x0000D84C
			public string Extendee
			{
				get
				{
					return this.result.Extendee;
				}
				set
				{
					this.SetExtendee(value);
				}
			}

			// Token: 0x0600062E RID: 1582 RVA: 0x0000F656 File Offset: 0x0000D856
			public FieldDescriptorProto.Builder SetExtendee(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasExtendee = true;
				this.result.extendee_ = value;
				return this;
			}

			// Token: 0x0600062F RID: 1583 RVA: 0x0000F683 File Offset: 0x0000D883
			public FieldDescriptorProto.Builder ClearExtendee()
			{
				this.PrepareBuilder();
				this.result.hasExtendee = false;
				this.result.extendee_ = "";
				return this;
			}

			// Token: 0x17000197 RID: 407
			// (get) Token: 0x06000630 RID: 1584 RVA: 0x0000F6A9 File Offset: 0x0000D8A9
			public bool HasDefaultValue
			{
				get
				{
					return this.result.hasDefaultValue;
				}
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x06000631 RID: 1585 RVA: 0x0000F6B6 File Offset: 0x0000D8B6
			// (set) Token: 0x06000632 RID: 1586 RVA: 0x0000F6C3 File Offset: 0x0000D8C3
			public string DefaultValue
			{
				get
				{
					return this.result.DefaultValue;
				}
				set
				{
					this.SetDefaultValue(value);
				}
			}

			// Token: 0x06000633 RID: 1587 RVA: 0x0000F6CD File Offset: 0x0000D8CD
			public FieldDescriptorProto.Builder SetDefaultValue(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasDefaultValue = true;
				this.result.defaultValue_ = value;
				return this;
			}

			// Token: 0x06000634 RID: 1588 RVA: 0x0000F6FA File Offset: 0x0000D8FA
			public FieldDescriptorProto.Builder ClearDefaultValue()
			{
				this.PrepareBuilder();
				this.result.hasDefaultValue = false;
				this.result.defaultValue_ = "";
				return this;
			}

			// Token: 0x17000199 RID: 409
			// (get) Token: 0x06000635 RID: 1589 RVA: 0x0000F720 File Offset: 0x0000D920
			public bool HasOptions
			{
				get
				{
					return this.result.hasOptions;
				}
			}

			// Token: 0x1700019A RID: 410
			// (get) Token: 0x06000636 RID: 1590 RVA: 0x0000F72D File Offset: 0x0000D92D
			// (set) Token: 0x06000637 RID: 1591 RVA: 0x0000F73A File Offset: 0x0000D93A
			public FieldOptions Options
			{
				get
				{
					return this.result.Options;
				}
				set
				{
					this.SetOptions(value);
				}
			}

			// Token: 0x06000638 RID: 1592 RVA: 0x0000F744 File Offset: 0x0000D944
			public FieldDescriptorProto.Builder SetOptions(FieldOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = value;
				return this;
			}

			// Token: 0x06000639 RID: 1593 RVA: 0x0000F771 File Offset: 0x0000D971
			public FieldDescriptorProto.Builder SetOptions(FieldOptions.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = builderForValue.Build();
				return this;
			}

			// Token: 0x0600063A RID: 1594 RVA: 0x0000F7A4 File Offset: 0x0000D9A4
			public FieldDescriptorProto.Builder MergeOptions(FieldOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				if (this.result.hasOptions && this.result.options_ != FieldOptions.DefaultInstance)
				{
					this.result.options_ = FieldOptions.CreateBuilder(this.result.options_).MergeFrom(value).BuildPartial();
				}
				else
				{
					this.result.options_ = value;
				}
				this.result.hasOptions = true;
				return this;
			}

			// Token: 0x0600063B RID: 1595 RVA: 0x0000F823 File Offset: 0x0000DA23
			public FieldDescriptorProto.Builder ClearOptions()
			{
				this.PrepareBuilder();
				this.result.hasOptions = false;
				this.result.options_ = null;
				return this;
			}

			// Token: 0x04000143 RID: 323
			private bool resultIsReadOnly;

			// Token: 0x04000144 RID: 324
			private FieldDescriptorProto result;
		}
	}
}
