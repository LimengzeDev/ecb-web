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
	// Token: 0x02000051 RID: 81
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public sealed class EnumDescriptorProto : GeneratedMessage<EnumDescriptorProto, EnumDescriptorProto.Builder>, IDescriptorProto<EnumOptions>
	{
		// Token: 0x0600063C RID: 1596 RVA: 0x0000F845 File Offset: 0x0000DA45
		private EnumDescriptorProto()
		{
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0000F86A File Offset: 0x0000DA6A
		public static EnumDescriptorProto DefaultInstance
		{
			get
			{
				return EnumDescriptorProto.defaultInstance;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0000F871 File Offset: 0x0000DA71
		public override EnumDescriptorProto DefaultInstanceForType
		{
			get
			{
				return EnumDescriptorProto.DefaultInstance;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0000F878 File Offset: 0x0000DA78
		protected override EnumDescriptorProto ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0000F87B File Offset: 0x0000DA7B
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_EnumDescriptorProto__Descriptor;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0000F882 File Offset: 0x0000DA82
		protected override FieldAccessorTable<EnumDescriptorProto, EnumDescriptorProto.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_EnumDescriptorProto__FieldAccessorTable;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0000F889 File Offset: 0x0000DA89
		public bool HasName
		{
			get
			{
				return this.hasName;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0000F891 File Offset: 0x0000DA91
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0000F899 File Offset: 0x0000DA99
		public IList<EnumValueDescriptorProto> ValueList
		{
			get
			{
				return this.value_;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0000F8A1 File Offset: 0x0000DAA1
		public int ValueCount
		{
			get
			{
				return this.value_.Count;
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0000F8AE File Offset: 0x0000DAAE
		public EnumValueDescriptorProto GetValue(int index)
		{
			return this.value_[index];
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0000F8BC File Offset: 0x0000DABC
		public bool HasOptions
		{
			get
			{
				return this.hasOptions;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0000F8C4 File Offset: 0x0000DAC4
		public EnumOptions Options
		{
			get
			{
				return this.options_ ?? EnumOptions.DefaultInstance;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000F8D8 File Offset: 0x0000DAD8
		public override bool IsInitialized
		{
			get
			{
				foreach (EnumValueDescriptorProto enumValueDescriptorProto in this.ValueList)
				{
					if (!enumValueDescriptorProto.IsInitialized)
					{
						return false;
					}
				}
				return !this.HasOptions || this.Options.IsInitialized;
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0000F944 File Offset: 0x0000DB44
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] enumDescriptorProtoFieldNames = EnumDescriptorProto._enumDescriptorProtoFieldNames;
			if (this.hasName)
			{
				output.WriteString(1, enumDescriptorProtoFieldNames[0], this.Name);
			}
			if (this.value_.Count > 0)
			{
				output.WriteMessageArray<EnumValueDescriptorProto>(2, enumDescriptorProtoFieldNames[2], this.value_);
			}
			if (this.hasOptions)
			{
				output.WriteMessage(3, enumDescriptorProtoFieldNames[1], this.Options);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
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
				foreach (EnumValueDescriptorProto value in this.ValueList)
				{
					num += CodedOutputStream.ComputeMessageSize(2, value);
				}
				if (this.hasOptions)
				{
					num += CodedOutputStream.ComputeMessageSize(3, this.Options);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0000FA5C File Offset: 0x0000DC5C
		public static EnumDescriptorProto ParseFrom(ByteString data)
		{
			return EnumDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0000FA6E File Offset: 0x0000DC6E
		public static EnumDescriptorProto ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return EnumDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0000FA81 File Offset: 0x0000DC81
		public static EnumDescriptorProto ParseFrom(byte[] data)
		{
			return EnumDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0000FA93 File Offset: 0x0000DC93
		public static EnumDescriptorProto ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return EnumDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0000FAA6 File Offset: 0x0000DCA6
		public static EnumDescriptorProto ParseFrom(Stream input)
		{
			return EnumDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0000FAB8 File Offset: 0x0000DCB8
		public static EnumDescriptorProto ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return EnumDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0000FACB File Offset: 0x0000DCCB
		public static EnumDescriptorProto ParseDelimitedFrom(Stream input)
		{
			return EnumDescriptorProto.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0000FADD File Offset: 0x0000DCDD
		public static EnumDescriptorProto ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return EnumDescriptorProto.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		public static EnumDescriptorProto ParseFrom(ICodedInputStream input)
		{
			return EnumDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0000FB02 File Offset: 0x0000DD02
		public static EnumDescriptorProto ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return EnumDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0000FB15 File Offset: 0x0000DD15
		private EnumDescriptorProto MakeReadOnly()
		{
			this.value_.MakeReadOnly();
			return this;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0000FB23 File Offset: 0x0000DD23
		public static EnumDescriptorProto.Builder CreateBuilder()
		{
			return new EnumDescriptorProto.Builder();
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0000FB2A File Offset: 0x0000DD2A
		public override EnumDescriptorProto.Builder ToBuilder()
		{
			return EnumDescriptorProto.CreateBuilder(this);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0000FB32 File Offset: 0x0000DD32
		public override EnumDescriptorProto.Builder CreateBuilderForType()
		{
			return new EnumDescriptorProto.Builder();
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0000FB39 File Offset: 0x0000DD39
		public static EnumDescriptorProto.Builder CreateBuilder(EnumDescriptorProto prototype)
		{
			return new EnumDescriptorProto.Builder(prototype);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0000FB54 File Offset: 0x0000DD54
		static EnumDescriptorProto()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x04000145 RID: 325
		public const int NameFieldNumber = 1;

		// Token: 0x04000146 RID: 326
		public const int ValueFieldNumber = 2;

		// Token: 0x04000147 RID: 327
		public const int OptionsFieldNumber = 3;

		// Token: 0x04000148 RID: 328
		private static readonly EnumDescriptorProto defaultInstance = new EnumDescriptorProto().MakeReadOnly();

		// Token: 0x04000149 RID: 329
		private static readonly string[] _enumDescriptorProtoFieldNames = new string[]
		{
			"name",
			"options",
			"value"
		};

		// Token: 0x0400014A RID: 330
		private static readonly uint[] _enumDescriptorProtoFieldTags = new uint[]
		{
			10U,
			26U,
			18U
		};

		// Token: 0x0400014B RID: 331
		private bool hasName;

		// Token: 0x0400014C RID: 332
		private string name_ = "";

		// Token: 0x0400014D RID: 333
		private PopsicleList<EnumValueDescriptorProto> value_ = new PopsicleList<EnumValueDescriptorProto>();

		// Token: 0x0400014E RID: 334
		private bool hasOptions;

		// Token: 0x0400014F RID: 335
		private EnumOptions options_;

		// Token: 0x04000150 RID: 336
		private int memoizedSerializedSize = -1;

		// Token: 0x02000052 RID: 82
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public sealed class Builder : GeneratedBuilder<EnumDescriptorProto, EnumDescriptorProto.Builder>
		{
			// Token: 0x170001A8 RID: 424
			// (get) Token: 0x0600065C RID: 1628 RVA: 0x0000FBB7 File Offset: 0x0000DDB7
			protected override EnumDescriptorProto.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x0600065D RID: 1629 RVA: 0x0000FBBA File Offset: 0x0000DDBA
			public Builder()
			{
				this.result = EnumDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x0600065E RID: 1630 RVA: 0x0000FBD4 File Offset: 0x0000DDD4
			internal Builder(EnumDescriptorProto cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x0600065F RID: 1631 RVA: 0x0000FBEC File Offset: 0x0000DDEC
			private EnumDescriptorProto PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					EnumDescriptorProto other = this.result;
					this.result = new EnumDescriptorProto();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170001A9 RID: 425
			// (get) Token: 0x06000660 RID: 1632 RVA: 0x0000FC28 File Offset: 0x0000DE28
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170001AA RID: 426
			// (get) Token: 0x06000661 RID: 1633 RVA: 0x0000FC35 File Offset: 0x0000DE35
			protected override EnumDescriptorProto MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000662 RID: 1634 RVA: 0x0000FC3D File Offset: 0x0000DE3D
			public override EnumDescriptorProto.Builder Clear()
			{
				this.result = EnumDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x06000663 RID: 1635 RVA: 0x0000FC52 File Offset: 0x0000DE52
			public override EnumDescriptorProto.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new EnumDescriptorProto.Builder(this.result);
				}
				return new EnumDescriptorProto.Builder().MergeFrom(this.result);
			}

			// Token: 0x170001AB RID: 427
			// (get) Token: 0x06000664 RID: 1636 RVA: 0x0000FC78 File Offset: 0x0000DE78
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return EnumDescriptorProto.Descriptor;
				}
			}

			// Token: 0x170001AC RID: 428
			// (get) Token: 0x06000665 RID: 1637 RVA: 0x0000FC7F File Offset: 0x0000DE7F
			public override EnumDescriptorProto DefaultInstanceForType
			{
				get
				{
					return EnumDescriptorProto.DefaultInstance;
				}
			}

			// Token: 0x06000666 RID: 1638 RVA: 0x0000FC86 File Offset: 0x0000DE86
			public override EnumDescriptorProto BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x06000667 RID: 1639 RVA: 0x0000FCA9 File Offset: 0x0000DEA9
			public override EnumDescriptorProto.Builder MergeFrom(IMessage other)
			{
				if (other is EnumDescriptorProto)
				{
					return this.MergeFrom((EnumDescriptorProto)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x06000668 RID: 1640 RVA: 0x0000FCCC File Offset: 0x0000DECC
			public override EnumDescriptorProto.Builder MergeFrom(EnumDescriptorProto other)
			{
				if (other == EnumDescriptorProto.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasName)
				{
					this.Name = other.Name;
				}
				if (other.value_.Count != 0)
				{
					this.result.value_.Add(other.value_);
				}
				if (other.HasOptions)
				{
					this.MergeOptions(other.Options);
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x06000669 RID: 1641 RVA: 0x0000FD44 File Offset: 0x0000DF44
			public override EnumDescriptorProto.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x0600066A RID: 1642 RVA: 0x0000FD54 File Offset: 0x0000DF54
			public override EnumDescriptorProto.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(EnumDescriptorProto._enumDescriptorProtoFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = EnumDescriptorProto._enumDescriptorProtoFieldTags[num2];
					}
					uint num3 = num;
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
							input.ReadMessageArray<EnumValueDescriptorProto>(num, text, this.result.value_, EnumValueDescriptorProto.DefaultInstance, extensionRegistry);
							continue;
						}
						if (num3 == 26U)
						{
							EnumOptions.Builder builder2 = EnumOptions.CreateBuilder();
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

			// Token: 0x170001AD RID: 429
			// (get) Token: 0x0600066B RID: 1643 RVA: 0x0000FEA4 File Offset: 0x0000E0A4
			public bool HasName
			{
				get
				{
					return this.result.hasName;
				}
			}

			// Token: 0x170001AE RID: 430
			// (get) Token: 0x0600066C RID: 1644 RVA: 0x0000FEB1 File Offset: 0x0000E0B1
			// (set) Token: 0x0600066D RID: 1645 RVA: 0x0000FEBE File Offset: 0x0000E0BE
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

			// Token: 0x0600066E RID: 1646 RVA: 0x0000FEC8 File Offset: 0x0000E0C8
			public EnumDescriptorProto.Builder SetName(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasName = true;
				this.result.name_ = value;
				return this;
			}

			// Token: 0x0600066F RID: 1647 RVA: 0x0000FEF5 File Offset: 0x0000E0F5
			public EnumDescriptorProto.Builder ClearName()
			{
				this.PrepareBuilder();
				this.result.hasName = false;
				this.result.name_ = "";
				return this;
			}

			// Token: 0x170001AF RID: 431
			// (get) Token: 0x06000670 RID: 1648 RVA: 0x0000FF1B File Offset: 0x0000E11B
			public IPopsicleList<EnumValueDescriptorProto> ValueList
			{
				get
				{
					return this.PrepareBuilder().value_;
				}
			}

			// Token: 0x170001B0 RID: 432
			// (get) Token: 0x06000671 RID: 1649 RVA: 0x0000FF28 File Offset: 0x0000E128
			public int ValueCount
			{
				get
				{
					return this.result.ValueCount;
				}
			}

			// Token: 0x06000672 RID: 1650 RVA: 0x0000FF35 File Offset: 0x0000E135
			public EnumValueDescriptorProto GetValue(int index)
			{
				return this.result.GetValue(index);
			}

			// Token: 0x06000673 RID: 1651 RVA: 0x0000FF43 File Offset: 0x0000E143
			public EnumDescriptorProto.Builder SetValue(int index, EnumValueDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.value_[index] = value;
				return this;
			}

			// Token: 0x06000674 RID: 1652 RVA: 0x0000FF6A File Offset: 0x0000E16A
			public EnumDescriptorProto.Builder SetValue(int index, EnumValueDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.value_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x06000675 RID: 1653 RVA: 0x0000FF96 File Offset: 0x0000E196
			public EnumDescriptorProto.Builder AddValue(EnumValueDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.value_.Add(value);
				return this;
			}

			// Token: 0x06000676 RID: 1654 RVA: 0x0000FFBC File Offset: 0x0000E1BC
			public EnumDescriptorProto.Builder AddValue(EnumValueDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.value_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x06000677 RID: 1655 RVA: 0x0000FFE7 File Offset: 0x0000E1E7
			public EnumDescriptorProto.Builder AddRangeValue(IEnumerable<EnumValueDescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.value_.Add(values);
				return this;
			}

			// Token: 0x06000678 RID: 1656 RVA: 0x00010002 File Offset: 0x0000E202
			public EnumDescriptorProto.Builder ClearValue()
			{
				this.PrepareBuilder();
				this.result.value_.Clear();
				return this;
			}

			// Token: 0x170001B1 RID: 433
			// (get) Token: 0x06000679 RID: 1657 RVA: 0x0001001C File Offset: 0x0000E21C
			public bool HasOptions
			{
				get
				{
					return this.result.hasOptions;
				}
			}

			// Token: 0x170001B2 RID: 434
			// (get) Token: 0x0600067A RID: 1658 RVA: 0x00010029 File Offset: 0x0000E229
			// (set) Token: 0x0600067B RID: 1659 RVA: 0x00010036 File Offset: 0x0000E236
			public EnumOptions Options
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

			// Token: 0x0600067C RID: 1660 RVA: 0x00010040 File Offset: 0x0000E240
			public EnumDescriptorProto.Builder SetOptions(EnumOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = value;
				return this;
			}

			// Token: 0x0600067D RID: 1661 RVA: 0x0001006D File Offset: 0x0000E26D
			public EnumDescriptorProto.Builder SetOptions(EnumOptions.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = builderForValue.Build();
				return this;
			}

			// Token: 0x0600067E RID: 1662 RVA: 0x000100A0 File Offset: 0x0000E2A0
			public EnumDescriptorProto.Builder MergeOptions(EnumOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				if (this.result.hasOptions && this.result.options_ != EnumOptions.DefaultInstance)
				{
					this.result.options_ = EnumOptions.CreateBuilder(this.result.options_).MergeFrom(value).BuildPartial();
				}
				else
				{
					this.result.options_ = value;
				}
				this.result.hasOptions = true;
				return this;
			}

			// Token: 0x0600067F RID: 1663 RVA: 0x0001011F File Offset: 0x0000E31F
			public EnumDescriptorProto.Builder ClearOptions()
			{
				this.PrepareBuilder();
				this.result.hasOptions = false;
				this.result.options_ = null;
				return this;
			}

			// Token: 0x04000151 RID: 337
			private bool resultIsReadOnly;

			// Token: 0x04000152 RID: 338
			private EnumDescriptorProto result;
		}
	}
}
