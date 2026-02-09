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
	// Token: 0x02000065 RID: 101
	[DebuggerNonUserCode]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[CompilerGenerated]
	public sealed class EnumValueOptions : ExtendableMessage<EnumValueOptions, EnumValueOptions.Builder>
	{
		// Token: 0x0600087B RID: 2171 RVA: 0x000141D1 File Offset: 0x000123D1
		private EnumValueOptions()
		{
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x000141EB File Offset: 0x000123EB
		public static EnumValueOptions DefaultInstance
		{
			get
			{
				return EnumValueOptions.defaultInstance;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x000141F2 File Offset: 0x000123F2
		public override EnumValueOptions DefaultInstanceForType
		{
			get
			{
				return EnumValueOptions.DefaultInstance;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x000141F9 File Offset: 0x000123F9
		protected override EnumValueOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x000141FC File Offset: 0x000123FC
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_EnumValueOptions__Descriptor;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x00014203 File Offset: 0x00012403
		protected override FieldAccessorTable<EnumValueOptions, EnumValueOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_EnumValueOptions__FieldAccessorTable;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x0001420A File Offset: 0x0001240A
		public IList<UninterpretedOption> UninterpretedOptionList
		{
			get
			{
				return this.uninterpretedOption_;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x00014212 File Offset: 0x00012412
		public int UninterpretedOptionCount
		{
			get
			{
				return this.uninterpretedOption_.Count;
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0001421F File Offset: 0x0001241F
		public UninterpretedOption GetUninterpretedOption(int index)
		{
			return this.uninterpretedOption_[index];
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x00014230 File Offset: 0x00012430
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

		// Token: 0x06000885 RID: 2181 RVA: 0x00014290 File Offset: 0x00012490
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] enumValueOptionsFieldNames = EnumValueOptions._enumValueOptionsFieldNames;
			ExtendableMessage<EnumValueOptions, EnumValueOptions.Builder>.ExtensionWriter extensionWriter = base.CreateExtensionWriter(this);
			if (this.uninterpretedOption_.Count > 0)
			{
				output.WriteMessageArray<UninterpretedOption>(999, enumValueOptionsFieldNames[0], this.uninterpretedOption_);
			}
			extensionWriter.WriteUntil(536870912, output);
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x000142EC File Offset: 0x000124EC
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

		// Token: 0x06000887 RID: 2183 RVA: 0x00014370 File Offset: 0x00012570
		public static EnumValueOptions ParseFrom(ByteString data)
		{
			return EnumValueOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00014382 File Offset: 0x00012582
		public static EnumValueOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return EnumValueOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00014395 File Offset: 0x00012595
		public static EnumValueOptions ParseFrom(byte[] data)
		{
			return EnumValueOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x000143A7 File Offset: 0x000125A7
		public static EnumValueOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return EnumValueOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000143BA File Offset: 0x000125BA
		public static EnumValueOptions ParseFrom(Stream input)
		{
			return EnumValueOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x000143CC File Offset: 0x000125CC
		public static EnumValueOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return EnumValueOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x000143DF File Offset: 0x000125DF
		public static EnumValueOptions ParseDelimitedFrom(Stream input)
		{
			return EnumValueOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x000143F1 File Offset: 0x000125F1
		public static EnumValueOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return EnumValueOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00014404 File Offset: 0x00012604
		public static EnumValueOptions ParseFrom(ICodedInputStream input)
		{
			return EnumValueOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00014416 File Offset: 0x00012616
		public static EnumValueOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return EnumValueOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00014429 File Offset: 0x00012629
		private EnumValueOptions MakeReadOnly()
		{
			this.uninterpretedOption_.MakeReadOnly();
			return this;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00014437 File Offset: 0x00012637
		public static EnumValueOptions.Builder CreateBuilder()
		{
			return new EnumValueOptions.Builder();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0001443E File Offset: 0x0001263E
		public override EnumValueOptions.Builder ToBuilder()
		{
			return EnumValueOptions.CreateBuilder(this);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00014446 File Offset: 0x00012646
		public override EnumValueOptions.Builder CreateBuilderForType()
		{
			return new EnumValueOptions.Builder();
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0001444D File Offset: 0x0001264D
		public static EnumValueOptions.Builder CreateBuilder(EnumValueOptions prototype)
		{
			return new EnumValueOptions.Builder(prototype);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00014458 File Offset: 0x00012658
		static EnumValueOptions()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040001D4 RID: 468
		public const int UninterpretedOptionFieldNumber = 999;

		// Token: 0x040001D5 RID: 469
		private static readonly EnumValueOptions defaultInstance = new EnumValueOptions().MakeReadOnly();

		// Token: 0x040001D6 RID: 470
		private static readonly string[] _enumValueOptionsFieldNames = new string[]
		{
			"uninterpreted_option"
		};

		// Token: 0x040001D7 RID: 471
		private static readonly uint[] _enumValueOptionsFieldTags = new uint[]
		{
			7994U
		};

		// Token: 0x040001D8 RID: 472
		private PopsicleList<UninterpretedOption> uninterpretedOption_ = new PopsicleList<UninterpretedOption>();

		// Token: 0x040001D9 RID: 473
		private int memoizedSerializedSize = -1;

		// Token: 0x02000066 RID: 102
		[DebuggerNonUserCode]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[CompilerGenerated]
		public sealed class Builder : ExtendableBuilder<EnumValueOptions, EnumValueOptions.Builder>
		{
			// Token: 0x17000280 RID: 640
			// (get) Token: 0x06000897 RID: 2199 RVA: 0x000144AA File Offset: 0x000126AA
			protected override EnumValueOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000898 RID: 2200 RVA: 0x000144AD File Offset: 0x000126AD
			public Builder()
			{
				this.result = EnumValueOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000899 RID: 2201 RVA: 0x000144C7 File Offset: 0x000126C7
			internal Builder(EnumValueOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x0600089A RID: 2202 RVA: 0x000144E0 File Offset: 0x000126E0
			private EnumValueOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					EnumValueOptions other = this.result;
					this.result = new EnumValueOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x17000281 RID: 641
			// (get) Token: 0x0600089B RID: 2203 RVA: 0x0001451C File Offset: 0x0001271C
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x17000282 RID: 642
			// (get) Token: 0x0600089C RID: 2204 RVA: 0x00014529 File Offset: 0x00012729
			protected override EnumValueOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x0600089D RID: 2205 RVA: 0x00014531 File Offset: 0x00012731
			public override EnumValueOptions.Builder Clear()
			{
				this.result = EnumValueOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x0600089E RID: 2206 RVA: 0x00014546 File Offset: 0x00012746
			public override EnumValueOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new EnumValueOptions.Builder(this.result);
				}
				return new EnumValueOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x17000283 RID: 643
			// (get) Token: 0x0600089F RID: 2207 RVA: 0x0001456C File Offset: 0x0001276C
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return EnumValueOptions.Descriptor;
				}
			}

			// Token: 0x17000284 RID: 644
			// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00014573 File Offset: 0x00012773
			public override EnumValueOptions DefaultInstanceForType
			{
				get
				{
					return EnumValueOptions.DefaultInstance;
				}
			}

			// Token: 0x060008A1 RID: 2209 RVA: 0x0001457A File Offset: 0x0001277A
			public override EnumValueOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x060008A2 RID: 2210 RVA: 0x0001459D File Offset: 0x0001279D
			public override EnumValueOptions.Builder MergeFrom(IMessage other)
			{
				if (other is EnumValueOptions)
				{
					return this.MergeFrom((EnumValueOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x060008A3 RID: 2211 RVA: 0x000145C0 File Offset: 0x000127C0
			public override EnumValueOptions.Builder MergeFrom(EnumValueOptions other)
			{
				if (other == EnumValueOptions.DefaultInstance)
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

			// Token: 0x060008A4 RID: 2212 RVA: 0x00014616 File Offset: 0x00012816
			public override EnumValueOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x060008A5 RID: 2213 RVA: 0x00014624 File Offset: 0x00012824
			public override EnumValueOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(EnumValueOptions._enumValueOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = EnumValueOptions._enumValueOptionsFieldTags[num2];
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

			// Token: 0x17000285 RID: 645
			// (get) Token: 0x060008A6 RID: 2214 RVA: 0x00014708 File Offset: 0x00012908
			public IPopsicleList<UninterpretedOption> UninterpretedOptionList
			{
				get
				{
					return this.PrepareBuilder().uninterpretedOption_;
				}
			}

			// Token: 0x17000286 RID: 646
			// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00014715 File Offset: 0x00012915
			public int UninterpretedOptionCount
			{
				get
				{
					return this.result.UninterpretedOptionCount;
				}
			}

			// Token: 0x060008A8 RID: 2216 RVA: 0x00014722 File Offset: 0x00012922
			public UninterpretedOption GetUninterpretedOption(int index)
			{
				return this.result.GetUninterpretedOption(index);
			}

			// Token: 0x060008A9 RID: 2217 RVA: 0x00014730 File Offset: 0x00012930
			public EnumValueOptions.Builder SetUninterpretedOption(int index, UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = value;
				return this;
			}

			// Token: 0x060008AA RID: 2218 RVA: 0x00014757 File Offset: 0x00012957
			public EnumValueOptions.Builder SetUninterpretedOption(int index, UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060008AB RID: 2219 RVA: 0x00014783 File Offset: 0x00012983
			public EnumValueOptions.Builder AddUninterpretedOption(UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(value);
				return this;
			}

			// Token: 0x060008AC RID: 2220 RVA: 0x000147A9 File Offset: 0x000129A9
			public EnumValueOptions.Builder AddUninterpretedOption(UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060008AD RID: 2221 RVA: 0x000147D4 File Offset: 0x000129D4
			public EnumValueOptions.Builder AddRangeUninterpretedOption(IEnumerable<UninterpretedOption> values)
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(values);
				return this;
			}

			// Token: 0x060008AE RID: 2222 RVA: 0x000147EF File Offset: 0x000129EF
			public EnumValueOptions.Builder ClearUninterpretedOption()
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Clear();
				return this;
			}

			// Token: 0x040001DA RID: 474
			private bool resultIsReadOnly;

			// Token: 0x040001DB RID: 475
			private EnumValueOptions result;
		}
	}
}
