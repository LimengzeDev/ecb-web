using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x02000057 RID: 87
	[DebuggerNonUserCode]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[CompilerGenerated]
	public sealed class MethodDescriptorProto : GeneratedMessage<MethodDescriptorProto, MethodDescriptorProto.Builder>, IDescriptorProto<MethodOptions>
	{
		// Token: 0x06000703 RID: 1795 RVA: 0x000111E9 File Offset: 0x0000F3E9
		private MethodDescriptorProto()
		{
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x00011219 File Offset: 0x0000F419
		public static MethodDescriptorProto DefaultInstance
		{
			get
			{
				return MethodDescriptorProto.defaultInstance;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x00011220 File Offset: 0x0000F420
		public override MethodDescriptorProto DefaultInstanceForType
		{
			get
			{
				return MethodDescriptorProto.DefaultInstance;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x00011227 File Offset: 0x0000F427
		protected override MethodDescriptorProto ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x0001122A File Offset: 0x0000F42A
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_MethodDescriptorProto__Descriptor;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x00011231 File Offset: 0x0000F431
		protected override FieldAccessorTable<MethodDescriptorProto, MethodDescriptorProto.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_MethodDescriptorProto__FieldAccessorTable;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00011238 File Offset: 0x0000F438
		public bool HasName
		{
			get
			{
				return this.hasName;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x00011240 File Offset: 0x0000F440
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00011248 File Offset: 0x0000F448
		public bool HasInputType
		{
			get
			{
				return this.hasInputType;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x00011250 File Offset: 0x0000F450
		public string InputType
		{
			get
			{
				return this.inputType_;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x00011258 File Offset: 0x0000F458
		public bool HasOutputType
		{
			get
			{
				return this.hasOutputType;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x00011260 File Offset: 0x0000F460
		public string OutputType
		{
			get
			{
				return this.outputType_;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x00011268 File Offset: 0x0000F468
		public bool HasOptions
		{
			get
			{
				return this.hasOptions;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00011270 File Offset: 0x0000F470
		public MethodOptions Options
		{
			get
			{
				return this.options_ ?? MethodOptions.DefaultInstance;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00011281 File Offset: 0x0000F481
		public override bool IsInitialized
		{
			get
			{
				return !this.HasOptions || this.Options.IsInitialized;
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0001129C File Offset: 0x0000F49C
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] methodDescriptorProtoFieldNames = MethodDescriptorProto._methodDescriptorProtoFieldNames;
			if (this.hasName)
			{
				output.WriteString(1, methodDescriptorProtoFieldNames[1], this.Name);
			}
			if (this.hasInputType)
			{
				output.WriteString(2, methodDescriptorProtoFieldNames[0], this.InputType);
			}
			if (this.hasOutputType)
			{
				output.WriteString(3, methodDescriptorProtoFieldNames[3], this.OutputType);
			}
			if (this.hasOptions)
			{
				output.WriteMessage(4, methodDescriptorProtoFieldNames[2], this.Options);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x00011324 File Offset: 0x0000F524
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
				if (this.hasInputType)
				{
					num += CodedOutputStream.ComputeStringSize(2, this.InputType);
				}
				if (this.hasOutputType)
				{
					num += CodedOutputStream.ComputeStringSize(3, this.OutputType);
				}
				if (this.hasOptions)
				{
					num += CodedOutputStream.ComputeMessageSize(4, this.Options);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000113B2 File Offset: 0x0000F5B2
		public static MethodDescriptorProto ParseFrom(ByteString data)
		{
			return MethodDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000113C4 File Offset: 0x0000F5C4
		public static MethodDescriptorProto ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return MethodDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x000113D7 File Offset: 0x0000F5D7
		public static MethodDescriptorProto ParseFrom(byte[] data)
		{
			return MethodDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x000113E9 File Offset: 0x0000F5E9
		public static MethodDescriptorProto ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return MethodDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x000113FC File Offset: 0x0000F5FC
		public static MethodDescriptorProto ParseFrom(Stream input)
		{
			return MethodDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0001140E File Offset: 0x0000F60E
		public static MethodDescriptorProto ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return MethodDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00011421 File Offset: 0x0000F621
		public static MethodDescriptorProto ParseDelimitedFrom(Stream input)
		{
			return MethodDescriptorProto.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00011433 File Offset: 0x0000F633
		public static MethodDescriptorProto ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return MethodDescriptorProto.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00011446 File Offset: 0x0000F646
		public static MethodDescriptorProto ParseFrom(ICodedInputStream input)
		{
			return MethodDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00011458 File Offset: 0x0000F658
		public static MethodDescriptorProto ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return MethodDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0001146B File Offset: 0x0000F66B
		private MethodDescriptorProto MakeReadOnly()
		{
			return this;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0001146E File Offset: 0x0000F66E
		public static MethodDescriptorProto.Builder CreateBuilder()
		{
			return new MethodDescriptorProto.Builder();
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00011475 File Offset: 0x0000F675
		public override MethodDescriptorProto.Builder ToBuilder()
		{
			return MethodDescriptorProto.CreateBuilder(this);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0001147D File Offset: 0x0000F67D
		public override MethodDescriptorProto.Builder CreateBuilderForType()
		{
			return new MethodDescriptorProto.Builder();
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00011484 File Offset: 0x0000F684
		public static MethodDescriptorProto.Builder CreateBuilder(MethodDescriptorProto prototype)
		{
			return new MethodDescriptorProto.Builder(prototype);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x000114A0 File Offset: 0x0000F6A0
		static MethodDescriptorProto()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x04000170 RID: 368
		public const int NameFieldNumber = 1;

		// Token: 0x04000171 RID: 369
		public const int InputTypeFieldNumber = 2;

		// Token: 0x04000172 RID: 370
		public const int OutputTypeFieldNumber = 3;

		// Token: 0x04000173 RID: 371
		public const int OptionsFieldNumber = 4;

		// Token: 0x04000174 RID: 372
		private static readonly MethodDescriptorProto defaultInstance = new MethodDescriptorProto().MakeReadOnly();

		// Token: 0x04000175 RID: 373
		private static readonly string[] _methodDescriptorProtoFieldNames = new string[]
		{
			"input_type",
			"name",
			"options",
			"output_type"
		};

		// Token: 0x04000176 RID: 374
		private static readonly uint[] _methodDescriptorProtoFieldTags = new uint[]
		{
			18U,
			10U,
			34U,
			26U
		};

		// Token: 0x04000177 RID: 375
		private bool hasName;

		// Token: 0x04000178 RID: 376
		private string name_ = "";

		// Token: 0x04000179 RID: 377
		private bool hasInputType;

		// Token: 0x0400017A RID: 378
		private string inputType_ = "";

		// Token: 0x0400017B RID: 379
		private bool hasOutputType;

		// Token: 0x0400017C RID: 380
		private string outputType_ = "";

		// Token: 0x0400017D RID: 381
		private bool hasOptions;

		// Token: 0x0400017E RID: 382
		private MethodOptions options_;

		// Token: 0x0400017F RID: 383
		private int memoizedSerializedSize = -1;

		// Token: 0x02000058 RID: 88
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public sealed class Builder : GeneratedBuilder<MethodDescriptorProto, MethodDescriptorProto.Builder>
		{
			// Token: 0x170001F2 RID: 498
			// (get) Token: 0x06000724 RID: 1828 RVA: 0x0001150B File Offset: 0x0000F70B
			protected override MethodDescriptorProto.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000725 RID: 1829 RVA: 0x0001150E File Offset: 0x0000F70E
			public Builder()
			{
				this.result = MethodDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000726 RID: 1830 RVA: 0x00011528 File Offset: 0x0000F728
			internal Builder(MethodDescriptorProto cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000727 RID: 1831 RVA: 0x00011540 File Offset: 0x0000F740
			private MethodDescriptorProto PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					MethodDescriptorProto other = this.result;
					this.result = new MethodDescriptorProto();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170001F3 RID: 499
			// (get) Token: 0x06000728 RID: 1832 RVA: 0x0001157C File Offset: 0x0000F77C
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170001F4 RID: 500
			// (get) Token: 0x06000729 RID: 1833 RVA: 0x00011589 File Offset: 0x0000F789
			protected override MethodDescriptorProto MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x0600072A RID: 1834 RVA: 0x00011591 File Offset: 0x0000F791
			public override MethodDescriptorProto.Builder Clear()
			{
				this.result = MethodDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x0600072B RID: 1835 RVA: 0x000115A6 File Offset: 0x0000F7A6
			public override MethodDescriptorProto.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new MethodDescriptorProto.Builder(this.result);
				}
				return new MethodDescriptorProto.Builder().MergeFrom(this.result);
			}

			// Token: 0x170001F5 RID: 501
			// (get) Token: 0x0600072C RID: 1836 RVA: 0x000115CC File Offset: 0x0000F7CC
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return MethodDescriptorProto.Descriptor;
				}
			}

			// Token: 0x170001F6 RID: 502
			// (get) Token: 0x0600072D RID: 1837 RVA: 0x000115D3 File Offset: 0x0000F7D3
			public override MethodDescriptorProto DefaultInstanceForType
			{
				get
				{
					return MethodDescriptorProto.DefaultInstance;
				}
			}

			// Token: 0x0600072E RID: 1838 RVA: 0x000115DA File Offset: 0x0000F7DA
			public override MethodDescriptorProto BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x0600072F RID: 1839 RVA: 0x000115FD File Offset: 0x0000F7FD
			public override MethodDescriptorProto.Builder MergeFrom(IMessage other)
			{
				if (other is MethodDescriptorProto)
				{
					return this.MergeFrom((MethodDescriptorProto)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x06000730 RID: 1840 RVA: 0x00011620 File Offset: 0x0000F820
			public override MethodDescriptorProto.Builder MergeFrom(MethodDescriptorProto other)
			{
				if (other == MethodDescriptorProto.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasName)
				{
					this.Name = other.Name;
				}
				if (other.HasInputType)
				{
					this.InputType = other.InputType;
				}
				if (other.HasOutputType)
				{
					this.OutputType = other.OutputType;
				}
				if (other.HasOptions)
				{
					this.MergeOptions(other.Options);
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x06000731 RID: 1841 RVA: 0x0001169D File Offset: 0x0000F89D
			public override MethodDescriptorProto.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x06000732 RID: 1842 RVA: 0x000116AC File Offset: 0x0000F8AC
			public override MethodDescriptorProto.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(MethodDescriptorProto._methodDescriptorProtoFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = MethodDescriptorProto._methodDescriptorProtoFieldTags[num2];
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
							this.result.hasInputType = input.ReadString(ref this.result.inputType_);
							continue;
						}
						if (num3 == 26U)
						{
							this.result.hasOutputType = input.ReadString(ref this.result.outputType_);
							continue;
						}
						if (num3 == 34U)
						{
							MethodOptions.Builder builder2 = MethodOptions.CreateBuilder();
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

			// Token: 0x170001F7 RID: 503
			// (get) Token: 0x06000733 RID: 1843 RVA: 0x0001182C File Offset: 0x0000FA2C
			public bool HasName
			{
				get
				{
					return this.result.hasName;
				}
			}

			// Token: 0x170001F8 RID: 504
			// (get) Token: 0x06000734 RID: 1844 RVA: 0x00011839 File Offset: 0x0000FA39
			// (set) Token: 0x06000735 RID: 1845 RVA: 0x00011846 File Offset: 0x0000FA46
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

			// Token: 0x06000736 RID: 1846 RVA: 0x00011850 File Offset: 0x0000FA50
			public MethodDescriptorProto.Builder SetName(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasName = true;
				this.result.name_ = value;
				return this;
			}

			// Token: 0x06000737 RID: 1847 RVA: 0x0001187D File Offset: 0x0000FA7D
			public MethodDescriptorProto.Builder ClearName()
			{
				this.PrepareBuilder();
				this.result.hasName = false;
				this.result.name_ = "";
				return this;
			}

			// Token: 0x170001F9 RID: 505
			// (get) Token: 0x06000738 RID: 1848 RVA: 0x000118A3 File Offset: 0x0000FAA3
			public bool HasInputType
			{
				get
				{
					return this.result.hasInputType;
				}
			}

			// Token: 0x170001FA RID: 506
			// (get) Token: 0x06000739 RID: 1849 RVA: 0x000118B0 File Offset: 0x0000FAB0
			// (set) Token: 0x0600073A RID: 1850 RVA: 0x000118BD File Offset: 0x0000FABD
			public string InputType
			{
				get
				{
					return this.result.InputType;
				}
				set
				{
					this.SetInputType(value);
				}
			}

			// Token: 0x0600073B RID: 1851 RVA: 0x000118C7 File Offset: 0x0000FAC7
			public MethodDescriptorProto.Builder SetInputType(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasInputType = true;
				this.result.inputType_ = value;
				return this;
			}

			// Token: 0x0600073C RID: 1852 RVA: 0x000118F4 File Offset: 0x0000FAF4
			public MethodDescriptorProto.Builder ClearInputType()
			{
				this.PrepareBuilder();
				this.result.hasInputType = false;
				this.result.inputType_ = "";
				return this;
			}

			// Token: 0x170001FB RID: 507
			// (get) Token: 0x0600073D RID: 1853 RVA: 0x0001191A File Offset: 0x0000FB1A
			public bool HasOutputType
			{
				get
				{
					return this.result.hasOutputType;
				}
			}

			// Token: 0x170001FC RID: 508
			// (get) Token: 0x0600073E RID: 1854 RVA: 0x00011927 File Offset: 0x0000FB27
			// (set) Token: 0x0600073F RID: 1855 RVA: 0x00011934 File Offset: 0x0000FB34
			public string OutputType
			{
				get
				{
					return this.result.OutputType;
				}
				set
				{
					this.SetOutputType(value);
				}
			}

			// Token: 0x06000740 RID: 1856 RVA: 0x0001193E File Offset: 0x0000FB3E
			public MethodDescriptorProto.Builder SetOutputType(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasOutputType = true;
				this.result.outputType_ = value;
				return this;
			}

			// Token: 0x06000741 RID: 1857 RVA: 0x0001196B File Offset: 0x0000FB6B
			public MethodDescriptorProto.Builder ClearOutputType()
			{
				this.PrepareBuilder();
				this.result.hasOutputType = false;
				this.result.outputType_ = "";
				return this;
			}

			// Token: 0x170001FD RID: 509
			// (get) Token: 0x06000742 RID: 1858 RVA: 0x00011991 File Offset: 0x0000FB91
			public bool HasOptions
			{
				get
				{
					return this.result.hasOptions;
				}
			}

			// Token: 0x170001FE RID: 510
			// (get) Token: 0x06000743 RID: 1859 RVA: 0x0001199E File Offset: 0x0000FB9E
			// (set) Token: 0x06000744 RID: 1860 RVA: 0x000119AB File Offset: 0x0000FBAB
			public MethodOptions Options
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

			// Token: 0x06000745 RID: 1861 RVA: 0x000119B5 File Offset: 0x0000FBB5
			public MethodDescriptorProto.Builder SetOptions(MethodOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = value;
				return this;
			}

			// Token: 0x06000746 RID: 1862 RVA: 0x000119E2 File Offset: 0x0000FBE2
			public MethodDescriptorProto.Builder SetOptions(MethodOptions.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = builderForValue.Build();
				return this;
			}

			// Token: 0x06000747 RID: 1863 RVA: 0x00011A14 File Offset: 0x0000FC14
			public MethodDescriptorProto.Builder MergeOptions(MethodOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				if (this.result.hasOptions && this.result.options_ != MethodOptions.DefaultInstance)
				{
					this.result.options_ = MethodOptions.CreateBuilder(this.result.options_).MergeFrom(value).BuildPartial();
				}
				else
				{
					this.result.options_ = value;
				}
				this.result.hasOptions = true;
				return this;
			}

			// Token: 0x06000748 RID: 1864 RVA: 0x00011A93 File Offset: 0x0000FC93
			public MethodDescriptorProto.Builder ClearOptions()
			{
				this.PrepareBuilder();
				this.result.hasOptions = false;
				this.result.options_ = null;
				return this;
			}

			// Token: 0x04000180 RID: 384
			private bool resultIsReadOnly;

			// Token: 0x04000181 RID: 385
			private MethodDescriptorProto result;
		}
	}
}
