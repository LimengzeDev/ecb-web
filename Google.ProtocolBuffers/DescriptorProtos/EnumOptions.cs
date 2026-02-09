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
	// Token: 0x02000063 RID: 99
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public sealed class EnumOptions : ExtendableMessage<EnumOptions, EnumOptions.Builder>
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x00013B9A File Offset: 0x00011D9A
		private EnumOptions()
		{
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00013BB4 File Offset: 0x00011DB4
		public static EnumOptions DefaultInstance
		{
			get
			{
				return EnumOptions.defaultInstance;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00013BBB File Offset: 0x00011DBB
		public override EnumOptions DefaultInstanceForType
		{
			get
			{
				return EnumOptions.DefaultInstance;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x00013BC2 File Offset: 0x00011DC2
		protected override EnumOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00013BC5 File Offset: 0x00011DC5
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_EnumOptions__Descriptor;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00013BCC File Offset: 0x00011DCC
		protected override FieldAccessorTable<EnumOptions, EnumOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_EnumOptions__FieldAccessorTable;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x00013BD3 File Offset: 0x00011DD3
		public IList<UninterpretedOption> UninterpretedOptionList
		{
			get
			{
				return this.uninterpretedOption_;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00013BDB File Offset: 0x00011DDB
		public int UninterpretedOptionCount
		{
			get
			{
				return this.uninterpretedOption_.Count;
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00013BE8 File Offset: 0x00011DE8
		public UninterpretedOption GetUninterpretedOption(int index)
		{
			return this.uninterpretedOption_[index];
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00013BF8 File Offset: 0x00011DF8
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

		// Token: 0x06000851 RID: 2129 RVA: 0x00013C58 File Offset: 0x00011E58
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] enumOptionsFieldNames = EnumOptions._enumOptionsFieldNames;
			ExtendableMessage<EnumOptions, EnumOptions.Builder>.ExtensionWriter extensionWriter = base.CreateExtensionWriter(this);
			if (this.uninterpretedOption_.Count > 0)
			{
				output.WriteMessageArray<UninterpretedOption>(999, enumOptionsFieldNames[0], this.uninterpretedOption_);
			}
			extensionWriter.WriteUntil(536870912, output);
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00013CB4 File Offset: 0x00011EB4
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

		// Token: 0x06000853 RID: 2131 RVA: 0x00013D38 File Offset: 0x00011F38
		public static EnumOptions ParseFrom(ByteString data)
		{
			return EnumOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00013D4A File Offset: 0x00011F4A
		public static EnumOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return EnumOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00013D5D File Offset: 0x00011F5D
		public static EnumOptions ParseFrom(byte[] data)
		{
			return EnumOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00013D6F File Offset: 0x00011F6F
		public static EnumOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return EnumOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00013D82 File Offset: 0x00011F82
		public static EnumOptions ParseFrom(Stream input)
		{
			return EnumOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00013D94 File Offset: 0x00011F94
		public static EnumOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return EnumOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00013DA7 File Offset: 0x00011FA7
		public static EnumOptions ParseDelimitedFrom(Stream input)
		{
			return EnumOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00013DB9 File Offset: 0x00011FB9
		public static EnumOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return EnumOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00013DCC File Offset: 0x00011FCC
		public static EnumOptions ParseFrom(ICodedInputStream input)
		{
			return EnumOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00013DDE File Offset: 0x00011FDE
		public static EnumOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return EnumOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00013DF1 File Offset: 0x00011FF1
		private EnumOptions MakeReadOnly()
		{
			this.uninterpretedOption_.MakeReadOnly();
			return this;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00013DFF File Offset: 0x00011FFF
		public static EnumOptions.Builder CreateBuilder()
		{
			return new EnumOptions.Builder();
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00013E06 File Offset: 0x00012006
		public override EnumOptions.Builder ToBuilder()
		{
			return EnumOptions.CreateBuilder(this);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00013E0E File Offset: 0x0001200E
		public override EnumOptions.Builder CreateBuilderForType()
		{
			return new EnumOptions.Builder();
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00013E15 File Offset: 0x00012015
		public static EnumOptions.Builder CreateBuilder(EnumOptions prototype)
		{
			return new EnumOptions.Builder(prototype);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00013E20 File Offset: 0x00012020
		static EnumOptions()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040001CC RID: 460
		public const int UninterpretedOptionFieldNumber = 999;

		// Token: 0x040001CD RID: 461
		private static readonly EnumOptions defaultInstance = new EnumOptions().MakeReadOnly();

		// Token: 0x040001CE RID: 462
		private static readonly string[] _enumOptionsFieldNames = new string[]
		{
			"uninterpreted_option"
		};

		// Token: 0x040001CF RID: 463
		private static readonly uint[] _enumOptionsFieldTags = new uint[]
		{
			7994U
		};

		// Token: 0x040001D0 RID: 464
		private PopsicleList<UninterpretedOption> uninterpretedOption_ = new PopsicleList<UninterpretedOption>();

		// Token: 0x040001D1 RID: 465
		private int memoizedSerializedSize = -1;

		// Token: 0x02000064 RID: 100
		[DebuggerNonUserCode]
		[CompilerGenerated]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		public sealed class Builder : ExtendableBuilder<EnumOptions, EnumOptions.Builder>
		{
			// Token: 0x17000270 RID: 624
			// (get) Token: 0x06000863 RID: 2147 RVA: 0x00013E72 File Offset: 0x00012072
			protected override EnumOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000864 RID: 2148 RVA: 0x00013E75 File Offset: 0x00012075
			public Builder()
			{
				this.result = EnumOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000865 RID: 2149 RVA: 0x00013E8F File Offset: 0x0001208F
			internal Builder(EnumOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000866 RID: 2150 RVA: 0x00013EA8 File Offset: 0x000120A8
			private EnumOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					EnumOptions other = this.result;
					this.result = new EnumOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x17000271 RID: 625
			// (get) Token: 0x06000867 RID: 2151 RVA: 0x00013EE4 File Offset: 0x000120E4
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x17000272 RID: 626
			// (get) Token: 0x06000868 RID: 2152 RVA: 0x00013EF1 File Offset: 0x000120F1
			protected override EnumOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000869 RID: 2153 RVA: 0x00013EF9 File Offset: 0x000120F9
			public override EnumOptions.Builder Clear()
			{
				this.result = EnumOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x0600086A RID: 2154 RVA: 0x00013F0E File Offset: 0x0001210E
			public override EnumOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new EnumOptions.Builder(this.result);
				}
				return new EnumOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x17000273 RID: 627
			// (get) Token: 0x0600086B RID: 2155 RVA: 0x00013F34 File Offset: 0x00012134
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return EnumOptions.Descriptor;
				}
			}

			// Token: 0x17000274 RID: 628
			// (get) Token: 0x0600086C RID: 2156 RVA: 0x00013F3B File Offset: 0x0001213B
			public override EnumOptions DefaultInstanceForType
			{
				get
				{
					return EnumOptions.DefaultInstance;
				}
			}

			// Token: 0x0600086D RID: 2157 RVA: 0x00013F42 File Offset: 0x00012142
			public override EnumOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x0600086E RID: 2158 RVA: 0x00013F65 File Offset: 0x00012165
			public override EnumOptions.Builder MergeFrom(IMessage other)
			{
				if (other is EnumOptions)
				{
					return this.MergeFrom((EnumOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x0600086F RID: 2159 RVA: 0x00013F88 File Offset: 0x00012188
			public override EnumOptions.Builder MergeFrom(EnumOptions other)
			{
				if (other == EnumOptions.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.uninterpretedOption_.Count != 0)
				{
					this.result.uninterpretedOption_.Add(other.uninterpretedOption_);
				}
				base.MergeExtensionFields(other);
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x06000870 RID: 2160 RVA: 0x00013FDE File Offset: 0x000121DE
			public override EnumOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x06000871 RID: 2161 RVA: 0x00013FEC File Offset: 0x000121EC
			public override EnumOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(EnumOptions._enumOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = EnumOptions._enumOptionsFieldTags[num2];
					}
					uint num3 = num;
					if (num3 == 0U)
					{
						throw InvalidProtocolBufferException.InvalidTag();
					}
					if (num3 != 7994U)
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
						input.ReadMessageArray<UninterpretedOption>(num, text, this.result.uninterpretedOption_, UninterpretedOption.DefaultInstance, extensionRegistry);
					}
				}
				if (builder != null)
				{
					this.UnknownFields = builder.Build();
				}
				return this;
			}

			// Token: 0x17000275 RID: 629
			// (get) Token: 0x06000872 RID: 2162 RVA: 0x000140D0 File Offset: 0x000122D0
			public IPopsicleList<UninterpretedOption> UninterpretedOptionList
			{
				get
				{
					return this.PrepareBuilder().uninterpretedOption_;
				}
			}

			// Token: 0x17000276 RID: 630
			// (get) Token: 0x06000873 RID: 2163 RVA: 0x000140DD File Offset: 0x000122DD
			public int UninterpretedOptionCount
			{
				get
				{
					return this.result.UninterpretedOptionCount;
				}
			}

			// Token: 0x06000874 RID: 2164 RVA: 0x000140EA File Offset: 0x000122EA
			public UninterpretedOption GetUninterpretedOption(int index)
			{
				return this.result.GetUninterpretedOption(index);
			}

			// Token: 0x06000875 RID: 2165 RVA: 0x000140F8 File Offset: 0x000122F8
			public EnumOptions.Builder SetUninterpretedOption(int index, UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = value;
				return this;
			}

			// Token: 0x06000876 RID: 2166 RVA: 0x0001411F File Offset: 0x0001231F
			public EnumOptions.Builder SetUninterpretedOption(int index, UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x06000877 RID: 2167 RVA: 0x0001414B File Offset: 0x0001234B
			public EnumOptions.Builder AddUninterpretedOption(UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(value);
				return this;
			}

			// Token: 0x06000878 RID: 2168 RVA: 0x00014171 File Offset: 0x00012371
			public EnumOptions.Builder AddUninterpretedOption(UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x06000879 RID: 2169 RVA: 0x0001419C File Offset: 0x0001239C
			public EnumOptions.Builder AddRangeUninterpretedOption(IEnumerable<UninterpretedOption> values)
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(values);
				return this;
			}

			// Token: 0x0600087A RID: 2170 RVA: 0x000141B7 File Offset: 0x000123B7
			public EnumOptions.Builder ClearUninterpretedOption()
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Clear();
				return this;
			}

			// Token: 0x040001D2 RID: 466
			private bool resultIsReadOnly;

			// Token: 0x040001D3 RID: 467
			private EnumOptions result;
		}
	}
}
