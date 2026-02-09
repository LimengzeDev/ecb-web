using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x02000047 RID: 71
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	public sealed class DescriptorProto : GeneratedMessage<DescriptorProto, DescriptorProto.Builder>, IDescriptorProto<MessageOptions>
	{
		// Token: 0x06000530 RID: 1328 RVA: 0x0000D384 File Offset: 0x0000B584
		private DescriptorProto()
		{
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
		public static DescriptorProto DefaultInstance
		{
			get
			{
				return DescriptorProto.defaultInstance;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000D3E7 File Offset: 0x0000B5E7
		public override DescriptorProto DefaultInstanceForType
		{
			get
			{
				return DescriptorProto.DefaultInstance;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0000D3EE File Offset: 0x0000B5EE
		protected override DescriptorProto ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0000D3F1 File Offset: 0x0000B5F1
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto__Descriptor;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0000D3F8 File Offset: 0x0000B5F8
		protected override FieldAccessorTable<DescriptorProto, DescriptorProto.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto__FieldAccessorTable;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0000D3FF File Offset: 0x0000B5FF
		public bool HasName
		{
			get
			{
				return this.hasName;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0000D407 File Offset: 0x0000B607
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0000D40F File Offset: 0x0000B60F
		public IList<FieldDescriptorProto> FieldList
		{
			get
			{
				return this.field_;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0000D417 File Offset: 0x0000B617
		public int FieldCount
		{
			get
			{
				return this.field_.Count;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0000D424 File Offset: 0x0000B624
		public FieldDescriptorProto GetField(int index)
		{
			return this.field_[index];
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0000D432 File Offset: 0x0000B632
		public IList<FieldDescriptorProto> ExtensionList
		{
			get
			{
				return this.extension_;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0000D43A File Offset: 0x0000B63A
		public int ExtensionCount
		{
			get
			{
				return this.extension_.Count;
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0000D447 File Offset: 0x0000B647
		public FieldDescriptorProto GetExtension(int index)
		{
			return this.extension_[index];
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0000D455 File Offset: 0x0000B655
		public IList<DescriptorProto> NestedTypeList
		{
			get
			{
				return this.nestedType_;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0000D45D File Offset: 0x0000B65D
		public int NestedTypeCount
		{
			get
			{
				return this.nestedType_.Count;
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0000D46A File Offset: 0x0000B66A
		public DescriptorProto GetNestedType(int index)
		{
			return this.nestedType_[index];
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0000D478 File Offset: 0x0000B678
		public IList<EnumDescriptorProto> EnumTypeList
		{
			get
			{
				return this.enumType_;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0000D480 File Offset: 0x0000B680
		public int EnumTypeCount
		{
			get
			{
				return this.enumType_.Count;
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0000D48D File Offset: 0x0000B68D
		public EnumDescriptorProto GetEnumType(int index)
		{
			return this.enumType_[index];
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0000D49B File Offset: 0x0000B69B
		public IList<DescriptorProto.Types.ExtensionRange> ExtensionRangeList
		{
			get
			{
				return this.extensionRange_;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0000D4A3 File Offset: 0x0000B6A3
		public int ExtensionRangeCount
		{
			get
			{
				return this.extensionRange_.Count;
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0000D4B0 File Offset: 0x0000B6B0
		public DescriptorProto.Types.ExtensionRange GetExtensionRange(int index)
		{
			return this.extensionRange_[index];
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0000D4BE File Offset: 0x0000B6BE
		public bool HasOptions
		{
			get
			{
				return this.hasOptions;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0000D4C6 File Offset: 0x0000B6C6
		public MessageOptions Options
		{
			get
			{
				return this.options_ ?? MessageOptions.DefaultInstance;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
		public override bool IsInitialized
		{
			get
			{
				foreach (FieldDescriptorProto fieldDescriptorProto in this.FieldList)
				{
					if (!fieldDescriptorProto.IsInitialized)
					{
						return false;
					}
				}
				foreach (FieldDescriptorProto fieldDescriptorProto2 in this.ExtensionList)
				{
					if (!fieldDescriptorProto2.IsInitialized)
					{
						return false;
					}
				}
				foreach (DescriptorProto descriptorProto in this.NestedTypeList)
				{
					if (!descriptorProto.IsInitialized)
					{
						return false;
					}
				}
				foreach (EnumDescriptorProto enumDescriptorProto in this.EnumTypeList)
				{
					if (!enumDescriptorProto.IsInitialized)
					{
						return false;
					}
				}
				return !this.HasOptions || this.Options.IsInitialized;
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0000D628 File Offset: 0x0000B828
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] descriptorProtoFieldNames = DescriptorProto._descriptorProtoFieldNames;
			if (this.hasName)
			{
				output.WriteString(1, descriptorProtoFieldNames[4], this.Name);
			}
			if (this.field_.Count > 0)
			{
				output.WriteMessageArray<FieldDescriptorProto>(2, descriptorProtoFieldNames[3], this.field_);
			}
			if (this.nestedType_.Count > 0)
			{
				output.WriteMessageArray<DescriptorProto>(3, descriptorProtoFieldNames[5], this.nestedType_);
			}
			if (this.enumType_.Count > 0)
			{
				output.WriteMessageArray<EnumDescriptorProto>(4, descriptorProtoFieldNames[0], this.enumType_);
			}
			if (this.extensionRange_.Count > 0)
			{
				output.WriteMessageArray<DescriptorProto.Types.ExtensionRange>(5, descriptorProtoFieldNames[2], this.extensionRange_);
			}
			if (this.extension_.Count > 0)
			{
				output.WriteMessageArray<FieldDescriptorProto>(6, descriptorProtoFieldNames[1], this.extension_);
			}
			if (this.hasOptions)
			{
				output.WriteMessage(7, descriptorProtoFieldNames[6], this.Options);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0000D714 File Offset: 0x0000B914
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
				foreach (FieldDescriptorProto value in this.FieldList)
				{
					num += CodedOutputStream.ComputeMessageSize(2, value);
				}
				foreach (FieldDescriptorProto value2 in this.ExtensionList)
				{
					num += CodedOutputStream.ComputeMessageSize(6, value2);
				}
				foreach (DescriptorProto value3 in this.NestedTypeList)
				{
					num += CodedOutputStream.ComputeMessageSize(3, value3);
				}
				foreach (EnumDescriptorProto value4 in this.EnumTypeList)
				{
					num += CodedOutputStream.ComputeMessageSize(4, value4);
				}
				foreach (DescriptorProto.Types.ExtensionRange value5 in this.ExtensionRangeList)
				{
					num += CodedOutputStream.ComputeMessageSize(5, value5);
				}
				if (this.hasOptions)
				{
					num += CodedOutputStream.ComputeMessageSize(7, this.Options);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0000D8D0 File Offset: 0x0000BAD0
		public static DescriptorProto ParseFrom(ByteString data)
		{
			return DescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0000D8E2 File Offset: 0x0000BAE2
		public static DescriptorProto ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return DescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0000D8F5 File Offset: 0x0000BAF5
		public static DescriptorProto ParseFrom(byte[] data)
		{
			return DescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0000D907 File Offset: 0x0000BB07
		public static DescriptorProto ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return DescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0000D91A File Offset: 0x0000BB1A
		public static DescriptorProto ParseFrom(Stream input)
		{
			return DescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0000D92C File Offset: 0x0000BB2C
		public static DescriptorProto ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return DescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0000D93F File Offset: 0x0000BB3F
		public static DescriptorProto ParseDelimitedFrom(Stream input)
		{
			return DescriptorProto.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0000D951 File Offset: 0x0000BB51
		public static DescriptorProto ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return DescriptorProto.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0000D964 File Offset: 0x0000BB64
		public static DescriptorProto ParseFrom(ICodedInputStream input)
		{
			return DescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0000D976 File Offset: 0x0000BB76
		public static DescriptorProto ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return DescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0000D989 File Offset: 0x0000BB89
		private DescriptorProto MakeReadOnly()
		{
			this.field_.MakeReadOnly();
			this.extension_.MakeReadOnly();
			this.nestedType_.MakeReadOnly();
			this.enumType_.MakeReadOnly();
			this.extensionRange_.MakeReadOnly();
			return this;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0000D9C3 File Offset: 0x0000BBC3
		public static DescriptorProto.Builder CreateBuilder()
		{
			return new DescriptorProto.Builder();
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0000D9CA File Offset: 0x0000BBCA
		public override DescriptorProto.Builder ToBuilder()
		{
			return DescriptorProto.CreateBuilder(this);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0000D9D2 File Offset: 0x0000BBD2
		public override DescriptorProto.Builder CreateBuilderForType()
		{
			return new DescriptorProto.Builder();
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0000D9D9 File Offset: 0x0000BBD9
		public static DescriptorProto.Builder CreateBuilder(DescriptorProto prototype)
		{
			return new DescriptorProto.Builder(prototype);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0000DA04 File Offset: 0x0000BC04
		static DescriptorProto()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040000EE RID: 238
		public const int NameFieldNumber = 1;

		// Token: 0x040000EF RID: 239
		public const int FieldFieldNumber = 2;

		// Token: 0x040000F0 RID: 240
		public const int ExtensionFieldNumber = 6;

		// Token: 0x040000F1 RID: 241
		public const int NestedTypeFieldNumber = 3;

		// Token: 0x040000F2 RID: 242
		public const int EnumTypeFieldNumber = 4;

		// Token: 0x040000F3 RID: 243
		public const int ExtensionRangeFieldNumber = 5;

		// Token: 0x040000F4 RID: 244
		public const int OptionsFieldNumber = 7;

		// Token: 0x040000F5 RID: 245
		private static readonly DescriptorProto defaultInstance = new DescriptorProto().MakeReadOnly();

		// Token: 0x040000F6 RID: 246
		private static readonly string[] _descriptorProtoFieldNames = new string[]
		{
			"enum_type",
			"extension",
			"extension_range",
			"field",
			"name",
			"nested_type",
			"options"
		};

		// Token: 0x040000F7 RID: 247
		private static readonly uint[] _descriptorProtoFieldTags = new uint[]
		{
			34U,
			50U,
			42U,
			18U,
			10U,
			26U,
			58U
		};

		// Token: 0x040000F8 RID: 248
		private bool hasName;

		// Token: 0x040000F9 RID: 249
		private string name_ = "";

		// Token: 0x040000FA RID: 250
		private PopsicleList<FieldDescriptorProto> field_ = new PopsicleList<FieldDescriptorProto>();

		// Token: 0x040000FB RID: 251
		private PopsicleList<FieldDescriptorProto> extension_ = new PopsicleList<FieldDescriptorProto>();

		// Token: 0x040000FC RID: 252
		private PopsicleList<DescriptorProto> nestedType_ = new PopsicleList<DescriptorProto>();

		// Token: 0x040000FD RID: 253
		private PopsicleList<EnumDescriptorProto> enumType_ = new PopsicleList<EnumDescriptorProto>();

		// Token: 0x040000FE RID: 254
		private PopsicleList<DescriptorProto.Types.ExtensionRange> extensionRange_ = new PopsicleList<DescriptorProto.Types.ExtensionRange>();

		// Token: 0x040000FF RID: 255
		private bool hasOptions;

		// Token: 0x04000100 RID: 256
		private MessageOptions options_;

		// Token: 0x04000101 RID: 257
		private int memoizedSerializedSize = -1;

		// Token: 0x02000048 RID: 72
		[DebuggerNonUserCode]
		[CompilerGenerated]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		public static class Types
		{
			// Token: 0x02000049 RID: 73
			[GeneratedCode("ProtoGen", "2.4.1.473")]
			[DebuggerNonUserCode]
			[CompilerGenerated]
			public sealed class ExtensionRange : GeneratedMessage<DescriptorProto.Types.ExtensionRange, DescriptorProto.Types.ExtensionRange.Builder>
			{
				// Token: 0x0600055C RID: 1372 RVA: 0x0000DA87 File Offset: 0x0000BC87
				private ExtensionRange()
				{
				}

				// Token: 0x17000148 RID: 328
				// (get) Token: 0x0600055D RID: 1373 RVA: 0x0000DA96 File Offset: 0x0000BC96
				public static DescriptorProto.Types.ExtensionRange DefaultInstance
				{
					get
					{
						return DescriptorProto.Types.ExtensionRange.defaultInstance;
					}
				}

				// Token: 0x17000149 RID: 329
				// (get) Token: 0x0600055E RID: 1374 RVA: 0x0000DA9D File Offset: 0x0000BC9D
				public override DescriptorProto.Types.ExtensionRange DefaultInstanceForType
				{
					get
					{
						return DescriptorProto.Types.ExtensionRange.DefaultInstance;
					}
				}

				// Token: 0x1700014A RID: 330
				// (get) Token: 0x0600055F RID: 1375 RVA: 0x0000DAA4 File Offset: 0x0000BCA4
				protected override DescriptorProto.Types.ExtensionRange ThisMessage
				{
					get
					{
						return this;
					}
				}

				// Token: 0x1700014B RID: 331
				// (get) Token: 0x06000560 RID: 1376 RVA: 0x0000DAA7 File Offset: 0x0000BCA7
				public static MessageDescriptor Descriptor
				{
					get
					{
						return DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto_ExtensionRange__Descriptor;
					}
				}

				// Token: 0x1700014C RID: 332
				// (get) Token: 0x06000561 RID: 1377 RVA: 0x0000DAAE File Offset: 0x0000BCAE
				protected override FieldAccessorTable<DescriptorProto.Types.ExtensionRange, DescriptorProto.Types.ExtensionRange.Builder> InternalFieldAccessors
				{
					get
					{
						return DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto_ExtensionRange__FieldAccessorTable;
					}
				}

				// Token: 0x1700014D RID: 333
				// (get) Token: 0x06000562 RID: 1378 RVA: 0x0000DAB5 File Offset: 0x0000BCB5
				public bool HasStart
				{
					get
					{
						return this.hasStart;
					}
				}

				// Token: 0x1700014E RID: 334
				// (get) Token: 0x06000563 RID: 1379 RVA: 0x0000DABD File Offset: 0x0000BCBD
				public int Start
				{
					get
					{
						return this.start_;
					}
				}

				// Token: 0x1700014F RID: 335
				// (get) Token: 0x06000564 RID: 1380 RVA: 0x0000DAC5 File Offset: 0x0000BCC5
				public bool HasEnd
				{
					get
					{
						return this.hasEnd;
					}
				}

				// Token: 0x17000150 RID: 336
				// (get) Token: 0x06000565 RID: 1381 RVA: 0x0000DACD File Offset: 0x0000BCCD
				public int End
				{
					get
					{
						return this.end_;
					}
				}

				// Token: 0x17000151 RID: 337
				// (get) Token: 0x06000566 RID: 1382 RVA: 0x0000DAD5 File Offset: 0x0000BCD5
				public override bool IsInitialized
				{
					get
					{
						return true;
					}
				}

				// Token: 0x06000567 RID: 1383 RVA: 0x0000DAD8 File Offset: 0x0000BCD8
				public override void WriteTo(ICodedOutputStream output)
				{
					int serializedSize = this.SerializedSize;
					string[] extensionRangeFieldNames = DescriptorProto.Types.ExtensionRange._extensionRangeFieldNames;
					if (this.hasStart)
					{
						output.WriteInt32(1, extensionRangeFieldNames[1], this.Start);
					}
					if (this.hasEnd)
					{
						output.WriteInt32(2, extensionRangeFieldNames[0], this.End);
					}
					this.UnknownFields.WriteTo(output);
				}

				// Token: 0x17000152 RID: 338
				// (get) Token: 0x06000568 RID: 1384 RVA: 0x0000DB30 File Offset: 0x0000BD30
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
						if (this.hasStart)
						{
							num += CodedOutputStream.ComputeInt32Size(1, this.Start);
						}
						if (this.hasEnd)
						{
							num += CodedOutputStream.ComputeInt32Size(2, this.End);
						}
						num += this.UnknownFields.SerializedSize;
						this.memoizedSerializedSize = num;
						return num;
					}
				}

				// Token: 0x06000569 RID: 1385 RVA: 0x0000DB90 File Offset: 0x0000BD90
				public static DescriptorProto.Types.ExtensionRange ParseFrom(ByteString data)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeFrom(data).BuildParsed();
				}

				// Token: 0x0600056A RID: 1386 RVA: 0x0000DBA2 File Offset: 0x0000BDA2
				public static DescriptorProto.Types.ExtensionRange ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
				}

				// Token: 0x0600056B RID: 1387 RVA: 0x0000DBB5 File Offset: 0x0000BDB5
				public static DescriptorProto.Types.ExtensionRange ParseFrom(byte[] data)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeFrom(data).BuildParsed();
				}

				// Token: 0x0600056C RID: 1388 RVA: 0x0000DBC7 File Offset: 0x0000BDC7
				public static DescriptorProto.Types.ExtensionRange ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
				}

				// Token: 0x0600056D RID: 1389 RVA: 0x0000DBDA File Offset: 0x0000BDDA
				public static DescriptorProto.Types.ExtensionRange ParseFrom(Stream input)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeFrom(input).BuildParsed();
				}

				// Token: 0x0600056E RID: 1390 RVA: 0x0000DBEC File Offset: 0x0000BDEC
				public static DescriptorProto.Types.ExtensionRange ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
				}

				// Token: 0x0600056F RID: 1391 RVA: 0x0000DBFF File Offset: 0x0000BDFF
				public static DescriptorProto.Types.ExtensionRange ParseDelimitedFrom(Stream input)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
				}

				// Token: 0x06000570 RID: 1392 RVA: 0x0000DC11 File Offset: 0x0000BE11
				public static DescriptorProto.Types.ExtensionRange ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
				}

				// Token: 0x06000571 RID: 1393 RVA: 0x0000DC24 File Offset: 0x0000BE24
				public static DescriptorProto.Types.ExtensionRange ParseFrom(ICodedInputStream input)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeFrom(input).BuildParsed();
				}

				// Token: 0x06000572 RID: 1394 RVA: 0x0000DC36 File Offset: 0x0000BE36
				public static DescriptorProto.Types.ExtensionRange ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
				}

				// Token: 0x06000573 RID: 1395 RVA: 0x0000DC49 File Offset: 0x0000BE49
				private DescriptorProto.Types.ExtensionRange MakeReadOnly()
				{
					return this;
				}

				// Token: 0x06000574 RID: 1396 RVA: 0x0000DC4C File Offset: 0x0000BE4C
				public static DescriptorProto.Types.ExtensionRange.Builder CreateBuilder()
				{
					return new DescriptorProto.Types.ExtensionRange.Builder();
				}

				// Token: 0x06000575 RID: 1397 RVA: 0x0000DC53 File Offset: 0x0000BE53
				public override DescriptorProto.Types.ExtensionRange.Builder ToBuilder()
				{
					return DescriptorProto.Types.ExtensionRange.CreateBuilder(this);
				}

				// Token: 0x06000576 RID: 1398 RVA: 0x0000DC5B File Offset: 0x0000BE5B
				public override DescriptorProto.Types.ExtensionRange.Builder CreateBuilderForType()
				{
					return new DescriptorProto.Types.ExtensionRange.Builder();
				}

				// Token: 0x06000577 RID: 1399 RVA: 0x0000DC62 File Offset: 0x0000BE62
				public static DescriptorProto.Types.ExtensionRange.Builder CreateBuilder(DescriptorProto.Types.ExtensionRange prototype)
				{
					return new DescriptorProto.Types.ExtensionRange.Builder(prototype);
				}

				// Token: 0x06000578 RID: 1400 RVA: 0x0000DC6C File Offset: 0x0000BE6C
				static ExtensionRange()
				{
					object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
				}

				// Token: 0x04000102 RID: 258
				public const int StartFieldNumber = 1;

				// Token: 0x04000103 RID: 259
				public const int EndFieldNumber = 2;

				// Token: 0x04000104 RID: 260
				private static readonly DescriptorProto.Types.ExtensionRange defaultInstance = new DescriptorProto.Types.ExtensionRange().MakeReadOnly();

				// Token: 0x04000105 RID: 261
				private static readonly string[] _extensionRangeFieldNames = new string[]
				{
					"end",
					"start"
				};

				// Token: 0x04000106 RID: 262
				private static readonly uint[] _extensionRangeFieldTags = new uint[]
				{
					16U,
					8U
				};

				// Token: 0x04000107 RID: 263
				private bool hasStart;

				// Token: 0x04000108 RID: 264
				private int start_;

				// Token: 0x04000109 RID: 265
				private bool hasEnd;

				// Token: 0x0400010A RID: 266
				private int end_;

				// Token: 0x0400010B RID: 267
				private int memoizedSerializedSize = -1;

				// Token: 0x0200004A RID: 74
				[GeneratedCode("ProtoGen", "2.4.1.473")]
				[CompilerGenerated]
				[DebuggerNonUserCode]
				public sealed class Builder : GeneratedBuilder<DescriptorProto.Types.ExtensionRange, DescriptorProto.Types.ExtensionRange.Builder>
				{
					// Token: 0x17000153 RID: 339
					// (get) Token: 0x06000579 RID: 1401 RVA: 0x0000DCC7 File Offset: 0x0000BEC7
					protected override DescriptorProto.Types.ExtensionRange.Builder ThisBuilder
					{
						get
						{
							return this;
						}
					}

					// Token: 0x0600057A RID: 1402 RVA: 0x0000DCCA File Offset: 0x0000BECA
					public Builder()
					{
						this.result = DescriptorProto.Types.ExtensionRange.DefaultInstance;
						this.resultIsReadOnly = true;
					}

					// Token: 0x0600057B RID: 1403 RVA: 0x0000DCE4 File Offset: 0x0000BEE4
					internal Builder(DescriptorProto.Types.ExtensionRange cloneFrom)
					{
						this.result = cloneFrom;
						this.resultIsReadOnly = true;
					}

					// Token: 0x0600057C RID: 1404 RVA: 0x0000DCFC File Offset: 0x0000BEFC
					private DescriptorProto.Types.ExtensionRange PrepareBuilder()
					{
						if (this.resultIsReadOnly)
						{
							DescriptorProto.Types.ExtensionRange other = this.result;
							this.result = new DescriptorProto.Types.ExtensionRange();
							this.resultIsReadOnly = false;
							this.MergeFrom(other);
						}
						return this.result;
					}

					// Token: 0x17000154 RID: 340
					// (get) Token: 0x0600057D RID: 1405 RVA: 0x0000DD38 File Offset: 0x0000BF38
					public override bool IsInitialized
					{
						get
						{
							return this.result.IsInitialized;
						}
					}

					// Token: 0x17000155 RID: 341
					// (get) Token: 0x0600057E RID: 1406 RVA: 0x0000DD45 File Offset: 0x0000BF45
					protected override DescriptorProto.Types.ExtensionRange MessageBeingBuilt
					{
						get
						{
							return this.PrepareBuilder();
						}
					}

					// Token: 0x0600057F RID: 1407 RVA: 0x0000DD4D File Offset: 0x0000BF4D
					public override DescriptorProto.Types.ExtensionRange.Builder Clear()
					{
						this.result = DescriptorProto.Types.ExtensionRange.DefaultInstance;
						this.resultIsReadOnly = true;
						return this;
					}

					// Token: 0x06000580 RID: 1408 RVA: 0x0000DD62 File Offset: 0x0000BF62
					public override DescriptorProto.Types.ExtensionRange.Builder Clone()
					{
						if (this.resultIsReadOnly)
						{
							return new DescriptorProto.Types.ExtensionRange.Builder(this.result);
						}
						return new DescriptorProto.Types.ExtensionRange.Builder().MergeFrom(this.result);
					}

					// Token: 0x17000156 RID: 342
					// (get) Token: 0x06000581 RID: 1409 RVA: 0x0000DD88 File Offset: 0x0000BF88
					public override MessageDescriptor DescriptorForType
					{
						get
						{
							return DescriptorProto.Types.ExtensionRange.Descriptor;
						}
					}

					// Token: 0x17000157 RID: 343
					// (get) Token: 0x06000582 RID: 1410 RVA: 0x0000DD8F File Offset: 0x0000BF8F
					public override DescriptorProto.Types.ExtensionRange DefaultInstanceForType
					{
						get
						{
							return DescriptorProto.Types.ExtensionRange.DefaultInstance;
						}
					}

					// Token: 0x06000583 RID: 1411 RVA: 0x0000DD96 File Offset: 0x0000BF96
					public override DescriptorProto.Types.ExtensionRange BuildPartial()
					{
						if (this.resultIsReadOnly)
						{
							return this.result;
						}
						this.resultIsReadOnly = true;
						return this.result.MakeReadOnly();
					}

					// Token: 0x06000584 RID: 1412 RVA: 0x0000DDB9 File Offset: 0x0000BFB9
					public override DescriptorProto.Types.ExtensionRange.Builder MergeFrom(IMessage other)
					{
						if (other is DescriptorProto.Types.ExtensionRange)
						{
							return this.MergeFrom((DescriptorProto.Types.ExtensionRange)other);
						}
						base.MergeFrom(other);
						return this;
					}

					// Token: 0x06000585 RID: 1413 RVA: 0x0000DDDC File Offset: 0x0000BFDC
					public override DescriptorProto.Types.ExtensionRange.Builder MergeFrom(DescriptorProto.Types.ExtensionRange other)
					{
						if (other == DescriptorProto.Types.ExtensionRange.DefaultInstance)
						{
							return this;
						}
						this.PrepareBuilder();
						if (other.HasStart)
						{
							this.Start = other.Start;
						}
						if (other.HasEnd)
						{
							this.End = other.End;
						}
						this.MergeUnknownFields(other.UnknownFields);
						return this;
					}

					// Token: 0x06000586 RID: 1414 RVA: 0x0000DE30 File Offset: 0x0000C030
					public override DescriptorProto.Types.ExtensionRange.Builder MergeFrom(ICodedInputStream input)
					{
						return this.MergeFrom(input, ExtensionRegistry.Empty);
					}

					// Token: 0x06000587 RID: 1415 RVA: 0x0000DE40 File Offset: 0x0000C040
					public override DescriptorProto.Types.ExtensionRange.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
					{
						this.PrepareBuilder();
						UnknownFieldSet.Builder builder = null;
						uint num;
						string text;
						while (input.ReadTag(out num, out text))
						{
							if (num == 0U && text != null)
							{
								int num2 = Array.BinarySearch<string>(DescriptorProto.Types.ExtensionRange._extensionRangeFieldNames, text, StringComparer.Ordinal);
								if (num2 < 0)
								{
									if (builder == null)
									{
										builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
									}
									this.ParseUnknownField(input, builder, extensionRegistry, num, text);
									continue;
								}
								num = DescriptorProto.Types.ExtensionRange._extensionRangeFieldTags[num2];
							}
							uint num3 = num;
							if (num3 == 0U)
							{
								throw InvalidProtocolBufferException.InvalidTag();
							}
							if (num3 != 8U)
							{
								if (num3 != 16U)
								{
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
								else
								{
									this.result.hasEnd = input.ReadInt32(ref this.result.end_);
								}
							}
							else
							{
								this.result.hasStart = input.ReadInt32(ref this.result.start_);
							}
						}
						if (builder != null)
						{
							this.UnknownFields = builder.Build();
						}
						return this;
					}

					// Token: 0x17000158 RID: 344
					// (get) Token: 0x06000588 RID: 1416 RVA: 0x0000DF4A File Offset: 0x0000C14A
					public bool HasStart
					{
						get
						{
							return this.result.hasStart;
						}
					}

					// Token: 0x17000159 RID: 345
					// (get) Token: 0x06000589 RID: 1417 RVA: 0x0000DF57 File Offset: 0x0000C157
					// (set) Token: 0x0600058A RID: 1418 RVA: 0x0000DF64 File Offset: 0x0000C164
					public int Start
					{
						get
						{
							return this.result.Start;
						}
						set
						{
							this.SetStart(value);
						}
					}

					// Token: 0x0600058B RID: 1419 RVA: 0x0000DF6E File Offset: 0x0000C16E
					public DescriptorProto.Types.ExtensionRange.Builder SetStart(int value)
					{
						this.PrepareBuilder();
						this.result.hasStart = true;
						this.result.start_ = value;
						return this;
					}

					// Token: 0x0600058C RID: 1420 RVA: 0x0000DF90 File Offset: 0x0000C190
					public DescriptorProto.Types.ExtensionRange.Builder ClearStart()
					{
						this.PrepareBuilder();
						this.result.hasStart = false;
						this.result.start_ = 0;
						return this;
					}

					// Token: 0x1700015A RID: 346
					// (get) Token: 0x0600058D RID: 1421 RVA: 0x0000DFB2 File Offset: 0x0000C1B2
					public bool HasEnd
					{
						get
						{
							return this.result.hasEnd;
						}
					}

					// Token: 0x1700015B RID: 347
					// (get) Token: 0x0600058E RID: 1422 RVA: 0x0000DFBF File Offset: 0x0000C1BF
					// (set) Token: 0x0600058F RID: 1423 RVA: 0x0000DFCC File Offset: 0x0000C1CC
					public int End
					{
						get
						{
							return this.result.End;
						}
						set
						{
							this.SetEnd(value);
						}
					}

					// Token: 0x06000590 RID: 1424 RVA: 0x0000DFD6 File Offset: 0x0000C1D6
					public DescriptorProto.Types.ExtensionRange.Builder SetEnd(int value)
					{
						this.PrepareBuilder();
						this.result.hasEnd = true;
						this.result.end_ = value;
						return this;
					}

					// Token: 0x06000591 RID: 1425 RVA: 0x0000DFF8 File Offset: 0x0000C1F8
					public DescriptorProto.Types.ExtensionRange.Builder ClearEnd()
					{
						this.PrepareBuilder();
						this.result.hasEnd = false;
						this.result.end_ = 0;
						return this;
					}

					// Token: 0x0400010C RID: 268
					private bool resultIsReadOnly;

					// Token: 0x0400010D RID: 269
					private DescriptorProto.Types.ExtensionRange result;
				}
			}
		}

		// Token: 0x0200004B RID: 75
		[DebuggerNonUserCode]
		[CompilerGenerated]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		public sealed class Builder : GeneratedBuilder<DescriptorProto, DescriptorProto.Builder>
		{
			// Token: 0x1700015C RID: 348
			// (get) Token: 0x06000592 RID: 1426 RVA: 0x0000E01A File Offset: 0x0000C21A
			protected override DescriptorProto.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000593 RID: 1427 RVA: 0x0000E01D File Offset: 0x0000C21D
			public Builder()
			{
				this.result = DescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000594 RID: 1428 RVA: 0x0000E037 File Offset: 0x0000C237
			internal Builder(DescriptorProto cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000595 RID: 1429 RVA: 0x0000E050 File Offset: 0x0000C250
			private DescriptorProto PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					DescriptorProto other = this.result;
					this.result = new DescriptorProto();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x1700015D RID: 349
			// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000E08C File Offset: 0x0000C28C
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x06000597 RID: 1431 RVA: 0x0000E099 File Offset: 0x0000C299
			protected override DescriptorProto MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000598 RID: 1432 RVA: 0x0000E0A1 File Offset: 0x0000C2A1
			public override DescriptorProto.Builder Clear()
			{
				this.result = DescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x06000599 RID: 1433 RVA: 0x0000E0B6 File Offset: 0x0000C2B6
			public override DescriptorProto.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new DescriptorProto.Builder(this.result);
				}
				return new DescriptorProto.Builder().MergeFrom(this.result);
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x0600059A RID: 1434 RVA: 0x0000E0DC File Offset: 0x0000C2DC
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return DescriptorProto.Descriptor;
				}
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x0600059B RID: 1435 RVA: 0x0000E0E3 File Offset: 0x0000C2E3
			public override DescriptorProto DefaultInstanceForType
			{
				get
				{
					return DescriptorProto.DefaultInstance;
				}
			}

			// Token: 0x0600059C RID: 1436 RVA: 0x0000E0EA File Offset: 0x0000C2EA
			public override DescriptorProto BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x0600059D RID: 1437 RVA: 0x0000E10D File Offset: 0x0000C30D
			public override DescriptorProto.Builder MergeFrom(IMessage other)
			{
				if (other is DescriptorProto)
				{
					return this.MergeFrom((DescriptorProto)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x0600059E RID: 1438 RVA: 0x0000E130 File Offset: 0x0000C330
			public override DescriptorProto.Builder MergeFrom(DescriptorProto other)
			{
				if (other == DescriptorProto.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasName)
				{
					this.Name = other.Name;
				}
				if (other.field_.Count != 0)
				{
					this.result.field_.Add(other.field_);
				}
				if (other.extension_.Count != 0)
				{
					this.result.extension_.Add(other.extension_);
				}
				if (other.nestedType_.Count != 0)
				{
					this.result.nestedType_.Add(other.nestedType_);
				}
				if (other.enumType_.Count != 0)
				{
					this.result.enumType_.Add(other.enumType_);
				}
				if (other.extensionRange_.Count != 0)
				{
					this.result.extensionRange_.Add(other.extensionRange_);
				}
				if (other.HasOptions)
				{
					this.MergeOptions(other.Options);
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x0600059F RID: 1439 RVA: 0x0000E234 File Offset: 0x0000C434
			public override DescriptorProto.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x060005A0 RID: 1440 RVA: 0x0000E244 File Offset: 0x0000C444
			public override DescriptorProto.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(DescriptorProto._descriptorProtoFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = DescriptorProto._descriptorProtoFieldTags[num2];
					}
					uint num3 = num;
					if (num3 <= 26U)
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
								input.ReadMessageArray<FieldDescriptorProto>(num, text, this.result.field_, FieldDescriptorProto.DefaultInstance, extensionRegistry);
								continue;
							}
							if (num3 == 26U)
							{
								input.ReadMessageArray<DescriptorProto>(num, text, this.result.nestedType_, DescriptorProto.DefaultInstance, extensionRegistry);
								continue;
							}
						}
					}
					else if (num3 <= 42U)
					{
						if (num3 == 34U)
						{
							input.ReadMessageArray<EnumDescriptorProto>(num, text, this.result.enumType_, EnumDescriptorProto.DefaultInstance, extensionRegistry);
							continue;
						}
						if (num3 == 42U)
						{
							input.ReadMessageArray<DescriptorProto.Types.ExtensionRange>(num, text, this.result.extensionRange_, DescriptorProto.Types.ExtensionRange.DefaultInstance, extensionRegistry);
							continue;
						}
					}
					else
					{
						if (num3 == 50U)
						{
							input.ReadMessageArray<FieldDescriptorProto>(num, text, this.result.extension_, FieldDescriptorProto.DefaultInstance, extensionRegistry);
							continue;
						}
						if (num3 == 58U)
						{
							MessageOptions.Builder builder2 = MessageOptions.CreateBuilder();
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

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0000E449 File Offset: 0x0000C649
			public bool HasName
			{
				get
				{
					return this.result.hasName;
				}
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0000E456 File Offset: 0x0000C656
			// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0000E463 File Offset: 0x0000C663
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

			// Token: 0x060005A4 RID: 1444 RVA: 0x0000E46D File Offset: 0x0000C66D
			public DescriptorProto.Builder SetName(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasName = true;
				this.result.name_ = value;
				return this;
			}

			// Token: 0x060005A5 RID: 1445 RVA: 0x0000E49A File Offset: 0x0000C69A
			public DescriptorProto.Builder ClearName()
			{
				this.PrepareBuilder();
				this.result.hasName = false;
				this.result.name_ = "";
				return this;
			}

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0000E4C0 File Offset: 0x0000C6C0
			public IPopsicleList<FieldDescriptorProto> FieldList
			{
				get
				{
					return this.PrepareBuilder().field_;
				}
			}

			// Token: 0x17000164 RID: 356
			// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0000E4CD File Offset: 0x0000C6CD
			public int FieldCount
			{
				get
				{
					return this.result.FieldCount;
				}
			}

			// Token: 0x060005A8 RID: 1448 RVA: 0x0000E4DA File Offset: 0x0000C6DA
			public FieldDescriptorProto GetField(int index)
			{
				return this.result.GetField(index);
			}

			// Token: 0x060005A9 RID: 1449 RVA: 0x0000E4E8 File Offset: 0x0000C6E8
			public DescriptorProto.Builder SetField(int index, FieldDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.field_[index] = value;
				return this;
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x0000E50F File Offset: 0x0000C70F
			public DescriptorProto.Builder SetField(int index, FieldDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.field_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060005AB RID: 1451 RVA: 0x0000E53B File Offset: 0x0000C73B
			public DescriptorProto.Builder AddField(FieldDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.field_.Add(value);
				return this;
			}

			// Token: 0x060005AC RID: 1452 RVA: 0x0000E561 File Offset: 0x0000C761
			public DescriptorProto.Builder AddField(FieldDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.field_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060005AD RID: 1453 RVA: 0x0000E58C File Offset: 0x0000C78C
			public DescriptorProto.Builder AddRangeField(IEnumerable<FieldDescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.field_.Add(values);
				return this;
			}

			// Token: 0x060005AE RID: 1454 RVA: 0x0000E5A7 File Offset: 0x0000C7A7
			public DescriptorProto.Builder ClearField()
			{
				this.PrepareBuilder();
				this.result.field_.Clear();
				return this;
			}

			// Token: 0x17000165 RID: 357
			// (get) Token: 0x060005AF RID: 1455 RVA: 0x0000E5C1 File Offset: 0x0000C7C1
			public IPopsicleList<FieldDescriptorProto> ExtensionList
			{
				get
				{
					return this.PrepareBuilder().extension_;
				}
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0000E5CE File Offset: 0x0000C7CE
			public int ExtensionCount
			{
				get
				{
					return this.result.ExtensionCount;
				}
			}

			// Token: 0x060005B1 RID: 1457 RVA: 0x0000E5DB File Offset: 0x0000C7DB
			public FieldDescriptorProto GetExtension(int index)
			{
				return this.result.GetExtension(index);
			}

			// Token: 0x060005B2 RID: 1458 RVA: 0x0000E5E9 File Offset: 0x0000C7E9
			public DescriptorProto.Builder SetExtension(int index, FieldDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.extension_[index] = value;
				return this;
			}

			// Token: 0x060005B3 RID: 1459 RVA: 0x0000E610 File Offset: 0x0000C810
			public DescriptorProto.Builder SetExtension(int index, FieldDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.extension_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060005B4 RID: 1460 RVA: 0x0000E63C File Offset: 0x0000C83C
			public DescriptorProto.Builder AddExtension(FieldDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.extension_.Add(value);
				return this;
			}

			// Token: 0x060005B5 RID: 1461 RVA: 0x0000E662 File Offset: 0x0000C862
			public DescriptorProto.Builder AddExtension(FieldDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.extension_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060005B6 RID: 1462 RVA: 0x0000E68D File Offset: 0x0000C88D
			public DescriptorProto.Builder AddRangeExtension(IEnumerable<FieldDescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.extension_.Add(values);
				return this;
			}

			// Token: 0x060005B7 RID: 1463 RVA: 0x0000E6A8 File Offset: 0x0000C8A8
			public DescriptorProto.Builder ClearExtension()
			{
				this.PrepareBuilder();
				this.result.extension_.Clear();
				return this;
			}

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0000E6C2 File Offset: 0x0000C8C2
			public IPopsicleList<DescriptorProto> NestedTypeList
			{
				get
				{
					return this.PrepareBuilder().nestedType_;
				}
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0000E6CF File Offset: 0x0000C8CF
			public int NestedTypeCount
			{
				get
				{
					return this.result.NestedTypeCount;
				}
			}

			// Token: 0x060005BA RID: 1466 RVA: 0x0000E6DC File Offset: 0x0000C8DC
			public DescriptorProto GetNestedType(int index)
			{
				return this.result.GetNestedType(index);
			}

			// Token: 0x060005BB RID: 1467 RVA: 0x0000E6EA File Offset: 0x0000C8EA
			public DescriptorProto.Builder SetNestedType(int index, DescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.nestedType_[index] = value;
				return this;
			}

			// Token: 0x060005BC RID: 1468 RVA: 0x0000E711 File Offset: 0x0000C911
			public DescriptorProto.Builder SetNestedType(int index, DescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.nestedType_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060005BD RID: 1469 RVA: 0x0000E73D File Offset: 0x0000C93D
			public DescriptorProto.Builder AddNestedType(DescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.nestedType_.Add(value);
				return this;
			}

			// Token: 0x060005BE RID: 1470 RVA: 0x0000E763 File Offset: 0x0000C963
			public DescriptorProto.Builder AddNestedType(DescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.nestedType_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060005BF RID: 1471 RVA: 0x0000E78E File Offset: 0x0000C98E
			public DescriptorProto.Builder AddRangeNestedType(IEnumerable<DescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.nestedType_.Add(values);
				return this;
			}

			// Token: 0x060005C0 RID: 1472 RVA: 0x0000E7A9 File Offset: 0x0000C9A9
			public DescriptorProto.Builder ClearNestedType()
			{
				this.PrepareBuilder();
				this.result.nestedType_.Clear();
				return this;
			}

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0000E7C3 File Offset: 0x0000C9C3
			public IPopsicleList<EnumDescriptorProto> EnumTypeList
			{
				get
				{
					return this.PrepareBuilder().enumType_;
				}
			}

			// Token: 0x1700016A RID: 362
			// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0000E7D0 File Offset: 0x0000C9D0
			public int EnumTypeCount
			{
				get
				{
					return this.result.EnumTypeCount;
				}
			}

			// Token: 0x060005C3 RID: 1475 RVA: 0x0000E7DD File Offset: 0x0000C9DD
			public EnumDescriptorProto GetEnumType(int index)
			{
				return this.result.GetEnumType(index);
			}

			// Token: 0x060005C4 RID: 1476 RVA: 0x0000E7EB File Offset: 0x0000C9EB
			public DescriptorProto.Builder SetEnumType(int index, EnumDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.enumType_[index] = value;
				return this;
			}

			// Token: 0x060005C5 RID: 1477 RVA: 0x0000E812 File Offset: 0x0000CA12
			public DescriptorProto.Builder SetEnumType(int index, EnumDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.enumType_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060005C6 RID: 1478 RVA: 0x0000E83E File Offset: 0x0000CA3E
			public DescriptorProto.Builder AddEnumType(EnumDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.enumType_.Add(value);
				return this;
			}

			// Token: 0x060005C7 RID: 1479 RVA: 0x0000E864 File Offset: 0x0000CA64
			public DescriptorProto.Builder AddEnumType(EnumDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.enumType_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060005C8 RID: 1480 RVA: 0x0000E88F File Offset: 0x0000CA8F
			public DescriptorProto.Builder AddRangeEnumType(IEnumerable<EnumDescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.enumType_.Add(values);
				return this;
			}

			// Token: 0x060005C9 RID: 1481 RVA: 0x0000E8AA File Offset: 0x0000CAAA
			public DescriptorProto.Builder ClearEnumType()
			{
				this.PrepareBuilder();
				this.result.enumType_.Clear();
				return this;
			}

			// Token: 0x1700016B RID: 363
			// (get) Token: 0x060005CA RID: 1482 RVA: 0x0000E8C4 File Offset: 0x0000CAC4
			public IPopsicleList<DescriptorProto.Types.ExtensionRange> ExtensionRangeList
			{
				get
				{
					return this.PrepareBuilder().extensionRange_;
				}
			}

			// Token: 0x1700016C RID: 364
			// (get) Token: 0x060005CB RID: 1483 RVA: 0x0000E8D1 File Offset: 0x0000CAD1
			public int ExtensionRangeCount
			{
				get
				{
					return this.result.ExtensionRangeCount;
				}
			}

			// Token: 0x060005CC RID: 1484 RVA: 0x0000E8DE File Offset: 0x0000CADE
			public DescriptorProto.Types.ExtensionRange GetExtensionRange(int index)
			{
				return this.result.GetExtensionRange(index);
			}

			// Token: 0x060005CD RID: 1485 RVA: 0x0000E8EC File Offset: 0x0000CAEC
			public DescriptorProto.Builder SetExtensionRange(int index, DescriptorProto.Types.ExtensionRange value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.extensionRange_[index] = value;
				return this;
			}

			// Token: 0x060005CE RID: 1486 RVA: 0x0000E913 File Offset: 0x0000CB13
			public DescriptorProto.Builder SetExtensionRange(int index, DescriptorProto.Types.ExtensionRange.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.extensionRange_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060005CF RID: 1487 RVA: 0x0000E93F File Offset: 0x0000CB3F
			public DescriptorProto.Builder AddExtensionRange(DescriptorProto.Types.ExtensionRange value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.extensionRange_.Add(value);
				return this;
			}

			// Token: 0x060005D0 RID: 1488 RVA: 0x0000E965 File Offset: 0x0000CB65
			public DescriptorProto.Builder AddExtensionRange(DescriptorProto.Types.ExtensionRange.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.extensionRange_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060005D1 RID: 1489 RVA: 0x0000E990 File Offset: 0x0000CB90
			public DescriptorProto.Builder AddRangeExtensionRange(IEnumerable<DescriptorProto.Types.ExtensionRange> values)
			{
				this.PrepareBuilder();
				this.result.extensionRange_.Add(values);
				return this;
			}

			// Token: 0x060005D2 RID: 1490 RVA: 0x0000E9AB File Offset: 0x0000CBAB
			public DescriptorProto.Builder ClearExtensionRange()
			{
				this.PrepareBuilder();
				this.result.extensionRange_.Clear();
				return this;
			}

			// Token: 0x1700016D RID: 365
			// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0000E9C5 File Offset: 0x0000CBC5
			public bool HasOptions
			{
				get
				{
					return this.result.hasOptions;
				}
			}

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0000E9D2 File Offset: 0x0000CBD2
			// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0000E9DF File Offset: 0x0000CBDF
			public MessageOptions Options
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

			// Token: 0x060005D6 RID: 1494 RVA: 0x0000E9E9 File Offset: 0x0000CBE9
			public DescriptorProto.Builder SetOptions(MessageOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = value;
				return this;
			}

			// Token: 0x060005D7 RID: 1495 RVA: 0x0000EA16 File Offset: 0x0000CC16
			public DescriptorProto.Builder SetOptions(MessageOptions.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = builderForValue.Build();
				return this;
			}

			// Token: 0x060005D8 RID: 1496 RVA: 0x0000EA48 File Offset: 0x0000CC48
			public DescriptorProto.Builder MergeOptions(MessageOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				if (this.result.hasOptions && this.result.options_ != MessageOptions.DefaultInstance)
				{
					this.result.options_ = MessageOptions.CreateBuilder(this.result.options_).MergeFrom(value).BuildPartial();
				}
				else
				{
					this.result.options_ = value;
				}
				this.result.hasOptions = true;
				return this;
			}

			// Token: 0x060005D9 RID: 1497 RVA: 0x0000EAC7 File Offset: 0x0000CCC7
			public DescriptorProto.Builder ClearOptions()
			{
				this.PrepareBuilder();
				this.result.hasOptions = false;
				this.result.options_ = null;
				return this;
			}

			// Token: 0x0400010E RID: 270
			private bool resultIsReadOnly;

			// Token: 0x0400010F RID: 271
			private DescriptorProto result;
		}
	}
}
