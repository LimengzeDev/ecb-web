using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x02000053 RID: 83
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	public sealed class EnumValueDescriptorProto : GeneratedMessage<EnumValueDescriptorProto, EnumValueDescriptorProto.Builder>, IDescriptorProto<EnumValueOptions>
	{
		// Token: 0x06000680 RID: 1664 RVA: 0x00010141 File Offset: 0x0000E341
		private EnumValueDescriptorProto()
		{
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0001015B File Offset: 0x0000E35B
		public static EnumValueDescriptorProto DefaultInstance
		{
			get
			{
				return EnumValueDescriptorProto.defaultInstance;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00010162 File Offset: 0x0000E362
		public override EnumValueDescriptorProto DefaultInstanceForType
		{
			get
			{
				return EnumValueDescriptorProto.DefaultInstance;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00010169 File Offset: 0x0000E369
		protected override EnumValueDescriptorProto ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0001016C File Offset: 0x0000E36C
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_EnumValueDescriptorProto__Descriptor;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00010173 File Offset: 0x0000E373
		protected override FieldAccessorTable<EnumValueDescriptorProto, EnumValueDescriptorProto.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_EnumValueDescriptorProto__FieldAccessorTable;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0001017A File Offset: 0x0000E37A
		public bool HasName
		{
			get
			{
				return this.hasName;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00010182 File Offset: 0x0000E382
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001018A File Offset: 0x0000E38A
		public bool HasNumber
		{
			get
			{
				return this.hasNumber;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00010192 File Offset: 0x0000E392
		public int Number
		{
			get
			{
				return this.number_;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x0001019A File Offset: 0x0000E39A
		public bool HasOptions
		{
			get
			{
				return this.hasOptions;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x000101A2 File Offset: 0x0000E3A2
		public EnumValueOptions Options
		{
			get
			{
				return this.options_ ?? EnumValueOptions.DefaultInstance;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x000101B3 File Offset: 0x0000E3B3
		public override bool IsInitialized
		{
			get
			{
				return !this.HasOptions || this.Options.IsInitialized;
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000101D0 File Offset: 0x0000E3D0
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] enumValueDescriptorProtoFieldNames = EnumValueDescriptorProto._enumValueDescriptorProtoFieldNames;
			if (this.hasName)
			{
				output.WriteString(1, enumValueDescriptorProtoFieldNames[0], this.Name);
			}
			if (this.hasNumber)
			{
				output.WriteInt32(2, enumValueDescriptorProtoFieldNames[1], this.Number);
			}
			if (this.hasOptions)
			{
				output.WriteMessage(3, enumValueDescriptorProtoFieldNames[2], this.Options);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00010240 File Offset: 0x0000E440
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
					num += CodedOutputStream.ComputeInt32Size(2, this.Number);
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

		// Token: 0x0600068F RID: 1679 RVA: 0x000102B7 File Offset: 0x0000E4B7
		public static EnumValueDescriptorProto ParseFrom(ByteString data)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x000102C9 File Offset: 0x0000E4C9
		public static EnumValueDescriptorProto ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000102DC File Offset: 0x0000E4DC
		public static EnumValueDescriptorProto ParseFrom(byte[] data)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000102EE File Offset: 0x0000E4EE
		public static EnumValueDescriptorProto ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00010301 File Offset: 0x0000E501
		public static EnumValueDescriptorProto ParseFrom(Stream input)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00010313 File Offset: 0x0000E513
		public static EnumValueDescriptorProto ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00010326 File Offset: 0x0000E526
		public static EnumValueDescriptorProto ParseDelimitedFrom(Stream input)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00010338 File Offset: 0x0000E538
		public static EnumValueDescriptorProto ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001034B File Offset: 0x0000E54B
		public static EnumValueDescriptorProto ParseFrom(ICodedInputStream input)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001035D File Offset: 0x0000E55D
		public static EnumValueDescriptorProto ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return EnumValueDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00010370 File Offset: 0x0000E570
		private EnumValueDescriptorProto MakeReadOnly()
		{
			return this;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00010373 File Offset: 0x0000E573
		public static EnumValueDescriptorProto.Builder CreateBuilder()
		{
			return new EnumValueDescriptorProto.Builder();
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0001037A File Offset: 0x0000E57A
		public override EnumValueDescriptorProto.Builder ToBuilder()
		{
			return EnumValueDescriptorProto.CreateBuilder(this);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00010382 File Offset: 0x0000E582
		public override EnumValueDescriptorProto.Builder CreateBuilderForType()
		{
			return new EnumValueDescriptorProto.Builder();
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00010389 File Offset: 0x0000E589
		public static EnumValueDescriptorProto.Builder CreateBuilder(EnumValueDescriptorProto prototype)
		{
			return new EnumValueDescriptorProto.Builder(prototype);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000103A4 File Offset: 0x0000E5A4
		static EnumValueDescriptorProto()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x04000153 RID: 339
		public const int NameFieldNumber = 1;

		// Token: 0x04000154 RID: 340
		public const int NumberFieldNumber = 2;

		// Token: 0x04000155 RID: 341
		public const int OptionsFieldNumber = 3;

		// Token: 0x04000156 RID: 342
		private static readonly EnumValueDescriptorProto defaultInstance = new EnumValueDescriptorProto().MakeReadOnly();

		// Token: 0x04000157 RID: 343
		private static readonly string[] _enumValueDescriptorProtoFieldNames = new string[]
		{
			"name",
			"number",
			"options"
		};

		// Token: 0x04000158 RID: 344
		private static readonly uint[] _enumValueDescriptorProtoFieldTags = new uint[]
		{
			10U,
			16U,
			26U
		};

		// Token: 0x04000159 RID: 345
		private bool hasName;

		// Token: 0x0400015A RID: 346
		private string name_ = "";

		// Token: 0x0400015B RID: 347
		private bool hasNumber;

		// Token: 0x0400015C RID: 348
		private int number_;

		// Token: 0x0400015D RID: 349
		private bool hasOptions;

		// Token: 0x0400015E RID: 350
		private EnumValueOptions options_;

		// Token: 0x0400015F RID: 351
		private int memoizedSerializedSize = -1;

		// Token: 0x02000054 RID: 84
		[DebuggerNonUserCode]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[CompilerGenerated]
		public sealed class Builder : GeneratedBuilder<EnumValueDescriptorProto, EnumValueDescriptorProto.Builder>
		{
			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x0600069F RID: 1695 RVA: 0x00010407 File Offset: 0x0000E607
			protected override EnumValueDescriptorProto.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x060006A0 RID: 1696 RVA: 0x0001040A File Offset: 0x0000E60A
			public Builder()
			{
				this.result = EnumValueDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060006A1 RID: 1697 RVA: 0x00010424 File Offset: 0x0000E624
			internal Builder(EnumValueDescriptorProto cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060006A2 RID: 1698 RVA: 0x0001043C File Offset: 0x0000E63C
			private EnumValueDescriptorProto PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					EnumValueDescriptorProto other = this.result;
					this.result = new EnumValueDescriptorProto();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00010478 File Offset: 0x0000E678
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170001C2 RID: 450
			// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00010485 File Offset: 0x0000E685
			protected override EnumValueDescriptorProto MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x060006A5 RID: 1701 RVA: 0x0001048D File Offset: 0x0000E68D
			public override EnumValueDescriptorProto.Builder Clear()
			{
				this.result = EnumValueDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x060006A6 RID: 1702 RVA: 0x000104A2 File Offset: 0x0000E6A2
			public override EnumValueDescriptorProto.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new EnumValueDescriptorProto.Builder(this.result);
				}
				return new EnumValueDescriptorProto.Builder().MergeFrom(this.result);
			}

			// Token: 0x170001C3 RID: 451
			// (get) Token: 0x060006A7 RID: 1703 RVA: 0x000104C8 File Offset: 0x0000E6C8
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return EnumValueDescriptorProto.Descriptor;
				}
			}

			// Token: 0x170001C4 RID: 452
			// (get) Token: 0x060006A8 RID: 1704 RVA: 0x000104CF File Offset: 0x0000E6CF
			public override EnumValueDescriptorProto DefaultInstanceForType
			{
				get
				{
					return EnumValueDescriptorProto.DefaultInstance;
				}
			}

			// Token: 0x060006A9 RID: 1705 RVA: 0x000104D6 File Offset: 0x0000E6D6
			public override EnumValueDescriptorProto BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x060006AA RID: 1706 RVA: 0x000104F9 File Offset: 0x0000E6F9
			public override EnumValueDescriptorProto.Builder MergeFrom(IMessage other)
			{
				if (other is EnumValueDescriptorProto)
				{
					return this.MergeFrom((EnumValueDescriptorProto)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x060006AB RID: 1707 RVA: 0x0001051C File Offset: 0x0000E71C
			public override EnumValueDescriptorProto.Builder MergeFrom(EnumValueDescriptorProto other)
			{
				if (other == EnumValueDescriptorProto.DefaultInstance)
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
				if (other.HasOptions)
				{
					this.MergeOptions(other.Options);
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x060006AC RID: 1708 RVA: 0x00010585 File Offset: 0x0000E785
			public override EnumValueDescriptorProto.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x060006AD RID: 1709 RVA: 0x00010594 File Offset: 0x0000E794
			public override EnumValueDescriptorProto.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(EnumValueDescriptorProto._enumValueDescriptorProtoFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = EnumValueDescriptorProto._enumValueDescriptorProtoFieldTags[num2];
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
						if (num3 == 16U)
						{
							this.result.hasNumber = input.ReadInt32(ref this.result.number_);
							continue;
						}
						if (num3 == 26U)
						{
							EnumValueOptions.Builder builder2 = EnumValueOptions.CreateBuilder();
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

			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x060006AE RID: 1710 RVA: 0x000106E7 File Offset: 0x0000E8E7
			public bool HasName
			{
				get
				{
					return this.result.hasName;
				}
			}

			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x060006AF RID: 1711 RVA: 0x000106F4 File Offset: 0x0000E8F4
			// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00010701 File Offset: 0x0000E901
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

			// Token: 0x060006B1 RID: 1713 RVA: 0x0001070B File Offset: 0x0000E90B
			public EnumValueDescriptorProto.Builder SetName(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasName = true;
				this.result.name_ = value;
				return this;
			}

			// Token: 0x060006B2 RID: 1714 RVA: 0x00010738 File Offset: 0x0000E938
			public EnumValueDescriptorProto.Builder ClearName()
			{
				this.PrepareBuilder();
				this.result.hasName = false;
				this.result.name_ = "";
				return this;
			}

			// Token: 0x170001C7 RID: 455
			// (get) Token: 0x060006B3 RID: 1715 RVA: 0x0001075E File Offset: 0x0000E95E
			public bool HasNumber
			{
				get
				{
					return this.result.hasNumber;
				}
			}

			// Token: 0x170001C8 RID: 456
			// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0001076B File Offset: 0x0000E96B
			// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00010778 File Offset: 0x0000E978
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

			// Token: 0x060006B6 RID: 1718 RVA: 0x00010782 File Offset: 0x0000E982
			public EnumValueDescriptorProto.Builder SetNumber(int value)
			{
				this.PrepareBuilder();
				this.result.hasNumber = true;
				this.result.number_ = value;
				return this;
			}

			// Token: 0x060006B7 RID: 1719 RVA: 0x000107A4 File Offset: 0x0000E9A4
			public EnumValueDescriptorProto.Builder ClearNumber()
			{
				this.PrepareBuilder();
				this.result.hasNumber = false;
				this.result.number_ = 0;
				return this;
			}

			// Token: 0x170001C9 RID: 457
			// (get) Token: 0x060006B8 RID: 1720 RVA: 0x000107C6 File Offset: 0x0000E9C6
			public bool HasOptions
			{
				get
				{
					return this.result.hasOptions;
				}
			}

			// Token: 0x170001CA RID: 458
			// (get) Token: 0x060006B9 RID: 1721 RVA: 0x000107D3 File Offset: 0x0000E9D3
			// (set) Token: 0x060006BA RID: 1722 RVA: 0x000107E0 File Offset: 0x0000E9E0
			public EnumValueOptions Options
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

			// Token: 0x060006BB RID: 1723 RVA: 0x000107EA File Offset: 0x0000E9EA
			public EnumValueDescriptorProto.Builder SetOptions(EnumValueOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = value;
				return this;
			}

			// Token: 0x060006BC RID: 1724 RVA: 0x00010817 File Offset: 0x0000EA17
			public EnumValueDescriptorProto.Builder SetOptions(EnumValueOptions.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = builderForValue.Build();
				return this;
			}

			// Token: 0x060006BD RID: 1725 RVA: 0x0001084C File Offset: 0x0000EA4C
			public EnumValueDescriptorProto.Builder MergeOptions(EnumValueOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				if (this.result.hasOptions && this.result.options_ != EnumValueOptions.DefaultInstance)
				{
					this.result.options_ = EnumValueOptions.CreateBuilder(this.result.options_).MergeFrom(value).BuildPartial();
				}
				else
				{
					this.result.options_ = value;
				}
				this.result.hasOptions = true;
				return this;
			}

			// Token: 0x060006BE RID: 1726 RVA: 0x000108CB File Offset: 0x0000EACB
			public EnumValueDescriptorProto.Builder ClearOptions()
			{
				this.PrepareBuilder();
				this.result.hasOptions = false;
				this.result.options_ = null;
				return this;
			}

			// Token: 0x04000160 RID: 352
			private bool resultIsReadOnly;

			// Token: 0x04000161 RID: 353
			private EnumValueDescriptorProto result;
		}
	}
}
