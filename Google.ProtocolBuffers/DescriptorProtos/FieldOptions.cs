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
	// Token: 0x0200005F RID: 95
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public sealed class FieldOptions : ExtendableMessage<FieldOptions, FieldOptions.Builder>
	{
		// Token: 0x060007F7 RID: 2039 RVA: 0x0001313E File Offset: 0x0001133E
		private FieldOptions()
		{
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00013163 File Offset: 0x00011363
		public static FieldOptions DefaultInstance
		{
			get
			{
				return FieldOptions.defaultInstance;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0001316A File Offset: 0x0001136A
		public override FieldOptions DefaultInstanceForType
		{
			get
			{
				return FieldOptions.DefaultInstance;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x00013171 File Offset: 0x00011371
		protected override FieldOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x00013174 File Offset: 0x00011374
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FieldOptions__Descriptor;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x0001317B File Offset: 0x0001137B
		protected override FieldAccessorTable<FieldOptions, FieldOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FieldOptions__FieldAccessorTable;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x00013182 File Offset: 0x00011382
		public bool HasCtype
		{
			get
			{
				return this.hasCtype;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x0001318A File Offset: 0x0001138A
		public FieldOptions.Types.CType Ctype
		{
			get
			{
				return this.ctype_;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x00013192 File Offset: 0x00011392
		public bool HasPacked
		{
			get
			{
				return this.hasPacked;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0001319A File Offset: 0x0001139A
		public bool Packed
		{
			get
			{
				return this.packed_;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x000131A2 File Offset: 0x000113A2
		public bool HasDeprecated
		{
			get
			{
				return this.hasDeprecated;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x000131AA File Offset: 0x000113AA
		public bool Deprecated
		{
			get
			{
				return this.deprecated_;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x000131B2 File Offset: 0x000113B2
		public bool HasExperimentalMapKey
		{
			get
			{
				return this.hasExperimentalMapKey;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x000131BA File Offset: 0x000113BA
		public string ExperimentalMapKey
		{
			get
			{
				return this.experimentalMapKey_;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x000131C2 File Offset: 0x000113C2
		public IList<UninterpretedOption> UninterpretedOptionList
		{
			get
			{
				return this.uninterpretedOption_;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x000131CA File Offset: 0x000113CA
		public int UninterpretedOptionCount
		{
			get
			{
				return this.uninterpretedOption_.Count;
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x000131D7 File Offset: 0x000113D7
		public UninterpretedOption GetUninterpretedOption(int index)
		{
			return this.uninterpretedOption_[index];
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x000131E8 File Offset: 0x000113E8
		public override bool IsInitialized
		{
			get
			{
				foreach (UninterpretedOption uninterpretedOption in this.UninterpretedOptionList)
				{
					if (!uninterpretedOption.IsInitialized)
					{
						return false;
					}
				}
				return base.ExtensionsAreInitialized;
			}
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00013248 File Offset: 0x00011448
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] fieldOptionsFieldNames = FieldOptions._fieldOptionsFieldNames;
			ExtendableMessage<FieldOptions, FieldOptions.Builder>.ExtensionWriter extensionWriter = base.CreateExtensionWriter(this);
			if (this.hasCtype)
			{
				output.WriteEnum(1, fieldOptionsFieldNames[0], (int)this.Ctype, this.Ctype);
			}
			if (this.hasPacked)
			{
				output.WriteBool(2, fieldOptionsFieldNames[3], this.Packed);
			}
			if (this.hasDeprecated)
			{
				output.WriteBool(3, fieldOptionsFieldNames[1], this.Deprecated);
			}
			if (this.hasExperimentalMapKey)
			{
				output.WriteString(9, fieldOptionsFieldNames[2], this.ExperimentalMapKey);
			}
			if (this.uninterpretedOption_.Count > 0)
			{
				output.WriteMessageArray<UninterpretedOption>(999, fieldOptionsFieldNames[4], this.uninterpretedOption_);
			}
			extensionWriter.WriteUntil(536870912, output);
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00013310 File Offset: 0x00011510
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
				if (this.hasCtype)
				{
					num += CodedOutputStream.ComputeEnumSize(1, (int)this.Ctype);
				}
				if (this.hasPacked)
				{
					num += CodedOutputStream.ComputeBoolSize(2, this.Packed);
				}
				if (this.hasDeprecated)
				{
					num += CodedOutputStream.ComputeBoolSize(3, this.Deprecated);
				}
				if (this.hasExperimentalMapKey)
				{
					num += CodedOutputStream.ComputeStringSize(9, this.ExperimentalMapKey);
				}
				foreach (UninterpretedOption value in this.UninterpretedOptionList)
				{
					num += CodedOutputStream.ComputeMessageSize(999, value);
				}
				num += base.ExtensionsSerializedSize;
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x000133F0 File Offset: 0x000115F0
		public static FieldOptions ParseFrom(ByteString data)
		{
			return FieldOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00013402 File Offset: 0x00011602
		public static FieldOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return FieldOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00013415 File Offset: 0x00011615
		public static FieldOptions ParseFrom(byte[] data)
		{
			return FieldOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00013427 File Offset: 0x00011627
		public static FieldOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return FieldOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0001343A File Offset: 0x0001163A
		public static FieldOptions ParseFrom(Stream input)
		{
			return FieldOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0001344C File Offset: 0x0001164C
		public static FieldOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FieldOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0001345F File Offset: 0x0001165F
		public static FieldOptions ParseDelimitedFrom(Stream input)
		{
			return FieldOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00013471 File Offset: 0x00011671
		public static FieldOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FieldOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00013484 File Offset: 0x00011684
		public static FieldOptions ParseFrom(ICodedInputStream input)
		{
			return FieldOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00013496 File Offset: 0x00011696
		public static FieldOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return FieldOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x000134A9 File Offset: 0x000116A9
		private FieldOptions MakeReadOnly()
		{
			this.uninterpretedOption_.MakeReadOnly();
			return this;
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x000134B7 File Offset: 0x000116B7
		public static FieldOptions.Builder CreateBuilder()
		{
			return new FieldOptions.Builder();
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x000134BE File Offset: 0x000116BE
		public override FieldOptions.Builder ToBuilder()
		{
			return FieldOptions.CreateBuilder(this);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x000134C6 File Offset: 0x000116C6
		public override FieldOptions.Builder CreateBuilderForType()
		{
			return new FieldOptions.Builder();
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x000134CD File Offset: 0x000116CD
		public static FieldOptions.Builder CreateBuilder(FieldOptions prototype)
		{
			return new FieldOptions.Builder(prototype);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x000134EC File Offset: 0x000116EC
		static FieldOptions()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040001B4 RID: 436
		public const int CtypeFieldNumber = 1;

		// Token: 0x040001B5 RID: 437
		public const int PackedFieldNumber = 2;

		// Token: 0x040001B6 RID: 438
		public const int DeprecatedFieldNumber = 3;

		// Token: 0x040001B7 RID: 439
		public const int ExperimentalMapKeyFieldNumber = 9;

		// Token: 0x040001B8 RID: 440
		public const int UninterpretedOptionFieldNumber = 999;

		// Token: 0x040001B9 RID: 441
		private static readonly FieldOptions defaultInstance = new FieldOptions().MakeReadOnly();

		// Token: 0x040001BA RID: 442
		private static readonly string[] _fieldOptionsFieldNames = new string[]
		{
			"ctype",
			"deprecated",
			"experimental_map_key",
			"packed",
			"uninterpreted_option"
		};

		// Token: 0x040001BB RID: 443
		private static readonly uint[] _fieldOptionsFieldTags = new uint[]
		{
			8U,
			24U,
			74U,
			16U,
			7994U
		};

		// Token: 0x040001BC RID: 444
		private bool hasCtype;

		// Token: 0x040001BD RID: 445
		private FieldOptions.Types.CType ctype_;

		// Token: 0x040001BE RID: 446
		private bool hasPacked;

		// Token: 0x040001BF RID: 447
		private bool packed_;

		// Token: 0x040001C0 RID: 448
		private bool hasDeprecated;

		// Token: 0x040001C1 RID: 449
		private bool deprecated_;

		// Token: 0x040001C2 RID: 450
		private bool hasExperimentalMapKey;

		// Token: 0x040001C3 RID: 451
		private string experimentalMapKey_ = "";

		// Token: 0x040001C4 RID: 452
		private PopsicleList<UninterpretedOption> uninterpretedOption_ = new PopsicleList<UninterpretedOption>();

		// Token: 0x040001C5 RID: 453
		private int memoizedSerializedSize = -1;

		// Token: 0x02000060 RID: 96
		[DebuggerNonUserCode]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[CompilerGenerated]
		public static class Types
		{
			// Token: 0x02000061 RID: 97
			[CompilerGenerated]
			[GeneratedCode("ProtoGen", "2.4.1.473")]
			public enum CType
			{
				// Token: 0x040001C7 RID: 455
				STRING,
				// Token: 0x040001C8 RID: 456
				CORD,
				// Token: 0x040001C9 RID: 457
				STRING_PIECE
			}
		}

		// Token: 0x02000062 RID: 98
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public sealed class Builder : ExtendableBuilder<FieldOptions, FieldOptions.Builder>
		{
			// Token: 0x17000258 RID: 600
			// (get) Token: 0x0600081B RID: 2075 RVA: 0x0001355F File Offset: 0x0001175F
			protected override FieldOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x0600081C RID: 2076 RVA: 0x00013562 File Offset: 0x00011762
			public Builder()
			{
				this.result = FieldOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x0600081D RID: 2077 RVA: 0x0001357C File Offset: 0x0001177C
			internal Builder(FieldOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x0600081E RID: 2078 RVA: 0x00013594 File Offset: 0x00011794
			private FieldOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					FieldOptions other = this.result;
					this.result = new FieldOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x17000259 RID: 601
			// (get) Token: 0x0600081F RID: 2079 RVA: 0x000135D0 File Offset: 0x000117D0
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x1700025A RID: 602
			// (get) Token: 0x06000820 RID: 2080 RVA: 0x000135DD File Offset: 0x000117DD
			protected override FieldOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000821 RID: 2081 RVA: 0x000135E5 File Offset: 0x000117E5
			public override FieldOptions.Builder Clear()
			{
				this.result = FieldOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x06000822 RID: 2082 RVA: 0x000135FA File Offset: 0x000117FA
			public override FieldOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new FieldOptions.Builder(this.result);
				}
				return new FieldOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x1700025B RID: 603
			// (get) Token: 0x06000823 RID: 2083 RVA: 0x00013620 File Offset: 0x00011820
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return FieldOptions.Descriptor;
				}
			}

			// Token: 0x1700025C RID: 604
			// (get) Token: 0x06000824 RID: 2084 RVA: 0x00013627 File Offset: 0x00011827
			public override FieldOptions DefaultInstanceForType
			{
				get
				{
					return FieldOptions.DefaultInstance;
				}
			}

			// Token: 0x06000825 RID: 2085 RVA: 0x0001362E File Offset: 0x0001182E
			public override FieldOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x06000826 RID: 2086 RVA: 0x00013651 File Offset: 0x00011851
			public override FieldOptions.Builder MergeFrom(IMessage other)
			{
				if (other is FieldOptions)
				{
					return this.MergeFrom((FieldOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x06000827 RID: 2087 RVA: 0x00013674 File Offset: 0x00011874
			public override FieldOptions.Builder MergeFrom(FieldOptions other)
			{
				if (other == FieldOptions.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasCtype)
				{
					this.Ctype = other.Ctype;
				}
				if (other.HasPacked)
				{
					this.Packed = other.Packed;
				}
				if (other.HasDeprecated)
				{
					this.Deprecated = other.Deprecated;
				}
				if (other.HasExperimentalMapKey)
				{
					this.ExperimentalMapKey = other.ExperimentalMapKey;
				}
				if (other.uninterpretedOption_.Count != 0)
				{
					this.result.uninterpretedOption_.Add(other.uninterpretedOption_);
				}
				base.MergeExtensionFields(other);
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x06000828 RID: 2088 RVA: 0x0001371A File Offset: 0x0001191A
			public override FieldOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x06000829 RID: 2089 RVA: 0x00013728 File Offset: 0x00011928
			public override FieldOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(FieldOptions._fieldOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = FieldOptions._fieldOptionsFieldTags[num2];
					}
					uint num3 = num;
					if (num3 <= 16U)
					{
						if (num3 == 0U)
						{
							throw InvalidProtocolBufferException.InvalidTag();
						}
						if (num3 != 8U)
						{
							if (num3 == 16U)
							{
								this.result.hasPacked = input.ReadBool(ref this.result.packed_);
								continue;
							}
						}
						else
						{
							object obj;
							if (input.ReadEnum<FieldOptions.Types.CType>(ref this.result.ctype_, out obj))
							{
								this.result.hasCtype = true;
								continue;
							}
							if (obj is int)
							{
								if (builder == null)
								{
									builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
								}
								builder.MergeVarintField(1, (ulong)((long)((int)obj)));
								continue;
							}
							continue;
						}
					}
					else
					{
						if (num3 == 24U)
						{
							this.result.hasDeprecated = input.ReadBool(ref this.result.deprecated_);
							continue;
						}
						if (num3 == 74U)
						{
							this.result.hasExperimentalMapKey = input.ReadString(ref this.result.experimentalMapKey_);
							continue;
						}
						if (num3 == 7994U)
						{
							input.ReadMessageArray<UninterpretedOption>(num, text, this.result.uninterpretedOption_, UninterpretedOption.DefaultInstance, extensionRegistry);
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

			// Token: 0x1700025D RID: 605
			// (get) Token: 0x0600082A RID: 2090 RVA: 0x000138EA File Offset: 0x00011AEA
			public bool HasCtype
			{
				get
				{
					return this.result.hasCtype;
				}
			}

			// Token: 0x1700025E RID: 606
			// (get) Token: 0x0600082B RID: 2091 RVA: 0x000138F7 File Offset: 0x00011AF7
			// (set) Token: 0x0600082C RID: 2092 RVA: 0x00013904 File Offset: 0x00011B04
			public FieldOptions.Types.CType Ctype
			{
				get
				{
					return this.result.Ctype;
				}
				set
				{
					this.SetCtype(value);
				}
			}

			// Token: 0x0600082D RID: 2093 RVA: 0x0001390E File Offset: 0x00011B0E
			public FieldOptions.Builder SetCtype(FieldOptions.Types.CType value)
			{
				this.PrepareBuilder();
				this.result.hasCtype = true;
				this.result.ctype_ = value;
				return this;
			}

			// Token: 0x0600082E RID: 2094 RVA: 0x00013930 File Offset: 0x00011B30
			public FieldOptions.Builder ClearCtype()
			{
				this.PrepareBuilder();
				this.result.hasCtype = false;
				this.result.ctype_ = FieldOptions.Types.CType.STRING;
				return this;
			}

			// Token: 0x1700025F RID: 607
			// (get) Token: 0x0600082F RID: 2095 RVA: 0x00013952 File Offset: 0x00011B52
			public bool HasPacked
			{
				get
				{
					return this.result.hasPacked;
				}
			}

			// Token: 0x17000260 RID: 608
			// (get) Token: 0x06000830 RID: 2096 RVA: 0x0001395F File Offset: 0x00011B5F
			// (set) Token: 0x06000831 RID: 2097 RVA: 0x0001396C File Offset: 0x00011B6C
			public bool Packed
			{
				get
				{
					return this.result.Packed;
				}
				set
				{
					this.SetPacked(value);
				}
			}

			// Token: 0x06000832 RID: 2098 RVA: 0x00013976 File Offset: 0x00011B76
			public FieldOptions.Builder SetPacked(bool value)
			{
				this.PrepareBuilder();
				this.result.hasPacked = true;
				this.result.packed_ = value;
				return this;
			}

			// Token: 0x06000833 RID: 2099 RVA: 0x00013998 File Offset: 0x00011B98
			public FieldOptions.Builder ClearPacked()
			{
				this.PrepareBuilder();
				this.result.hasPacked = false;
				this.result.packed_ = false;
				return this;
			}

			// Token: 0x17000261 RID: 609
			// (get) Token: 0x06000834 RID: 2100 RVA: 0x000139BA File Offset: 0x00011BBA
			public bool HasDeprecated
			{
				get
				{
					return this.result.hasDeprecated;
				}
			}

			// Token: 0x17000262 RID: 610
			// (get) Token: 0x06000835 RID: 2101 RVA: 0x000139C7 File Offset: 0x00011BC7
			// (set) Token: 0x06000836 RID: 2102 RVA: 0x000139D4 File Offset: 0x00011BD4
			public bool Deprecated
			{
				get
				{
					return this.result.Deprecated;
				}
				set
				{
					this.SetDeprecated(value);
				}
			}

			// Token: 0x06000837 RID: 2103 RVA: 0x000139DE File Offset: 0x00011BDE
			public FieldOptions.Builder SetDeprecated(bool value)
			{
				this.PrepareBuilder();
				this.result.hasDeprecated = true;
				this.result.deprecated_ = value;
				return this;
			}

			// Token: 0x06000838 RID: 2104 RVA: 0x00013A00 File Offset: 0x00011C00
			public FieldOptions.Builder ClearDeprecated()
			{
				this.PrepareBuilder();
				this.result.hasDeprecated = false;
				this.result.deprecated_ = false;
				return this;
			}

			// Token: 0x17000263 RID: 611
			// (get) Token: 0x06000839 RID: 2105 RVA: 0x00013A22 File Offset: 0x00011C22
			public bool HasExperimentalMapKey
			{
				get
				{
					return this.result.hasExperimentalMapKey;
				}
			}

			// Token: 0x17000264 RID: 612
			// (get) Token: 0x0600083A RID: 2106 RVA: 0x00013A2F File Offset: 0x00011C2F
			// (set) Token: 0x0600083B RID: 2107 RVA: 0x00013A3C File Offset: 0x00011C3C
			public string ExperimentalMapKey
			{
				get
				{
					return this.result.ExperimentalMapKey;
				}
				set
				{
					this.SetExperimentalMapKey(value);
				}
			}

			// Token: 0x0600083C RID: 2108 RVA: 0x00013A46 File Offset: 0x00011C46
			public FieldOptions.Builder SetExperimentalMapKey(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasExperimentalMapKey = true;
				this.result.experimentalMapKey_ = value;
				return this;
			}

			// Token: 0x0600083D RID: 2109 RVA: 0x00013A73 File Offset: 0x00011C73
			public FieldOptions.Builder ClearExperimentalMapKey()
			{
				this.PrepareBuilder();
				this.result.hasExperimentalMapKey = false;
				this.result.experimentalMapKey_ = "";
				return this;
			}

			// Token: 0x17000265 RID: 613
			// (get) Token: 0x0600083E RID: 2110 RVA: 0x00013A99 File Offset: 0x00011C99
			public IPopsicleList<UninterpretedOption> UninterpretedOptionList
			{
				get
				{
					return this.PrepareBuilder().uninterpretedOption_;
				}
			}

			// Token: 0x17000266 RID: 614
			// (get) Token: 0x0600083F RID: 2111 RVA: 0x00013AA6 File Offset: 0x00011CA6
			public int UninterpretedOptionCount
			{
				get
				{
					return this.result.UninterpretedOptionCount;
				}
			}

			// Token: 0x06000840 RID: 2112 RVA: 0x00013AB3 File Offset: 0x00011CB3
			public UninterpretedOption GetUninterpretedOption(int index)
			{
				return this.result.GetUninterpretedOption(index);
			}

			// Token: 0x06000841 RID: 2113 RVA: 0x00013AC1 File Offset: 0x00011CC1
			public FieldOptions.Builder SetUninterpretedOption(int index, UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = value;
				return this;
			}

			// Token: 0x06000842 RID: 2114 RVA: 0x00013AE8 File Offset: 0x00011CE8
			public FieldOptions.Builder SetUninterpretedOption(int index, UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x06000843 RID: 2115 RVA: 0x00013B14 File Offset: 0x00011D14
			public FieldOptions.Builder AddUninterpretedOption(UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(value);
				return this;
			}

			// Token: 0x06000844 RID: 2116 RVA: 0x00013B3A File Offset: 0x00011D3A
			public FieldOptions.Builder AddUninterpretedOption(UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x06000845 RID: 2117 RVA: 0x00013B65 File Offset: 0x00011D65
			public FieldOptions.Builder AddRangeUninterpretedOption(IEnumerable<UninterpretedOption> values)
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(values);
				return this;
			}

			// Token: 0x06000846 RID: 2118 RVA: 0x00013B80 File Offset: 0x00011D80
			public FieldOptions.Builder ClearUninterpretedOption()
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Clear();
				return this;
			}

			// Token: 0x040001CA RID: 458
			private bool resultIsReadOnly;

			// Token: 0x040001CB RID: 459
			private FieldOptions result;
		}
	}
}
