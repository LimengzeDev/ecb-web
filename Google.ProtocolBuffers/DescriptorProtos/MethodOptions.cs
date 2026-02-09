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
	// Token: 0x02000069 RID: 105
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public sealed class MethodOptions : ExtendableMessage<MethodOptions, MethodOptions.Builder>
	{
		// Token: 0x060008E3 RID: 2275 RVA: 0x00014E41 File Offset: 0x00013041
		private MethodOptions()
		{
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00014E5B File Offset: 0x0001305B
		public static MethodOptions DefaultInstance
		{
			get
			{
				return MethodOptions.defaultInstance;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00014E62 File Offset: 0x00013062
		public override MethodOptions DefaultInstanceForType
		{
			get
			{
				return MethodOptions.DefaultInstance;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x00014E69 File Offset: 0x00013069
		protected override MethodOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00014E6C File Offset: 0x0001306C
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_MethodOptions__Descriptor;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00014E73 File Offset: 0x00013073
		protected override FieldAccessorTable<MethodOptions, MethodOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_MethodOptions__FieldAccessorTable;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00014E7A File Offset: 0x0001307A
		public IList<UninterpretedOption> UninterpretedOptionList
		{
			get
			{
				return this.uninterpretedOption_;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00014E82 File Offset: 0x00013082
		public int UninterpretedOptionCount
		{
			get
			{
				return this.uninterpretedOption_.Count;
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00014E8F File Offset: 0x0001308F
		public UninterpretedOption GetUninterpretedOption(int index)
		{
			return this.uninterpretedOption_[index];
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x00014EA0 File Offset: 0x000130A0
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

		// Token: 0x060008ED RID: 2285 RVA: 0x00014F00 File Offset: 0x00013100
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] methodOptionsFieldNames = MethodOptions._methodOptionsFieldNames;
			ExtendableMessage<MethodOptions, MethodOptions.Builder>.ExtensionWriter extensionWriter = base.CreateExtensionWriter(this);
			if (this.uninterpretedOption_.Count > 0)
			{
				output.WriteMessageArray<UninterpretedOption>(999, methodOptionsFieldNames[0], this.uninterpretedOption_);
			}
			extensionWriter.WriteUntil(536870912, output);
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x00014F5C File Offset: 0x0001315C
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

		// Token: 0x060008EF RID: 2287 RVA: 0x00014FE0 File Offset: 0x000131E0
		public static MethodOptions ParseFrom(ByteString data)
		{
			return MethodOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00014FF2 File Offset: 0x000131F2
		public static MethodOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return MethodOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00015005 File Offset: 0x00013205
		public static MethodOptions ParseFrom(byte[] data)
		{
			return MethodOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00015017 File Offset: 0x00013217
		public static MethodOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return MethodOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0001502A File Offset: 0x0001322A
		public static MethodOptions ParseFrom(Stream input)
		{
			return MethodOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0001503C File Offset: 0x0001323C
		public static MethodOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return MethodOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0001504F File Offset: 0x0001324F
		public static MethodOptions ParseDelimitedFrom(Stream input)
		{
			return MethodOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00015061 File Offset: 0x00013261
		public static MethodOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return MethodOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00015074 File Offset: 0x00013274
		public static MethodOptions ParseFrom(ICodedInputStream input)
		{
			return MethodOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00015086 File Offset: 0x00013286
		public static MethodOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return MethodOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00015099 File Offset: 0x00013299
		private MethodOptions MakeReadOnly()
		{
			this.uninterpretedOption_.MakeReadOnly();
			return this;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x000150A7 File Offset: 0x000132A7
		public static MethodOptions.Builder CreateBuilder()
		{
			return new MethodOptions.Builder();
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x000150AE File Offset: 0x000132AE
		public override MethodOptions.Builder ToBuilder()
		{
			return MethodOptions.CreateBuilder(this);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x000150B6 File Offset: 0x000132B6
		public override MethodOptions.Builder CreateBuilderForType()
		{
			return new MethodOptions.Builder();
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000150BD File Offset: 0x000132BD
		public static MethodOptions.Builder CreateBuilder(MethodOptions prototype)
		{
			return new MethodOptions.Builder(prototype);
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x000150C8 File Offset: 0x000132C8
		static MethodOptions()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040001E4 RID: 484
		public const int UninterpretedOptionFieldNumber = 999;

		// Token: 0x040001E5 RID: 485
		private static readonly MethodOptions defaultInstance = new MethodOptions().MakeReadOnly();

		// Token: 0x040001E6 RID: 486
		private static readonly string[] _methodOptionsFieldNames = new string[]
		{
			"uninterpreted_option"
		};

		// Token: 0x040001E7 RID: 487
		private static readonly uint[] _methodOptionsFieldTags = new uint[]
		{
			7994U
		};

		// Token: 0x040001E8 RID: 488
		private PopsicleList<UninterpretedOption> uninterpretedOption_ = new PopsicleList<UninterpretedOption>();

		// Token: 0x040001E9 RID: 489
		private int memoizedSerializedSize = -1;

		// Token: 0x0200006A RID: 106
		[DebuggerNonUserCode]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[CompilerGenerated]
		public sealed class Builder : ExtendableBuilder<MethodOptions, MethodOptions.Builder>
		{
			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x060008FF RID: 2303 RVA: 0x0001511A File Offset: 0x0001331A
			protected override MethodOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000900 RID: 2304 RVA: 0x0001511D File Offset: 0x0001331D
			public Builder()
			{
				this.result = MethodOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000901 RID: 2305 RVA: 0x00015137 File Offset: 0x00013337
			internal Builder(MethodOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000902 RID: 2306 RVA: 0x00015150 File Offset: 0x00013350
			private MethodOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					MethodOptions other = this.result;
					this.result = new MethodOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x06000903 RID: 2307 RVA: 0x0001518C File Offset: 0x0001338C
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170002A2 RID: 674
			// (get) Token: 0x06000904 RID: 2308 RVA: 0x00015199 File Offset: 0x00013399
			protected override MethodOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000905 RID: 2309 RVA: 0x000151A1 File Offset: 0x000133A1
			public override MethodOptions.Builder Clear()
			{
				this.result = MethodOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x06000906 RID: 2310 RVA: 0x000151B6 File Offset: 0x000133B6
			public override MethodOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new MethodOptions.Builder(this.result);
				}
				return new MethodOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x170002A3 RID: 675
			// (get) Token: 0x06000907 RID: 2311 RVA: 0x000151DC File Offset: 0x000133DC
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return MethodOptions.Descriptor;
				}
			}

			// Token: 0x170002A4 RID: 676
			// (get) Token: 0x06000908 RID: 2312 RVA: 0x000151E3 File Offset: 0x000133E3
			public override MethodOptions DefaultInstanceForType
			{
				get
				{
					return MethodOptions.DefaultInstance;
				}
			}

			// Token: 0x06000909 RID: 2313 RVA: 0x000151EA File Offset: 0x000133EA
			public override MethodOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x0600090A RID: 2314 RVA: 0x0001520D File Offset: 0x0001340D
			public override MethodOptions.Builder MergeFrom(IMessage other)
			{
				if (other is MethodOptions)
				{
					return this.MergeFrom((MethodOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x0600090B RID: 2315 RVA: 0x00015230 File Offset: 0x00013430
			public override MethodOptions.Builder MergeFrom(MethodOptions other)
			{
				if (other == MethodOptions.DefaultInstance)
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

			// Token: 0x0600090C RID: 2316 RVA: 0x00015286 File Offset: 0x00013486
			public override MethodOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x0600090D RID: 2317 RVA: 0x00015294 File Offset: 0x00013494
			public override MethodOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(MethodOptions._methodOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = MethodOptions._methodOptionsFieldTags[num2];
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

			// Token: 0x170002A5 RID: 677
			// (get) Token: 0x0600090E RID: 2318 RVA: 0x00015378 File Offset: 0x00013578
			public IPopsicleList<UninterpretedOption> UninterpretedOptionList
			{
				get
				{
					return this.PrepareBuilder().uninterpretedOption_;
				}
			}

			// Token: 0x170002A6 RID: 678
			// (get) Token: 0x0600090F RID: 2319 RVA: 0x00015385 File Offset: 0x00013585
			public int UninterpretedOptionCount
			{
				get
				{
					return this.result.UninterpretedOptionCount;
				}
			}

			// Token: 0x06000910 RID: 2320 RVA: 0x00015392 File Offset: 0x00013592
			public UninterpretedOption GetUninterpretedOption(int index)
			{
				return this.result.GetUninterpretedOption(index);
			}

			// Token: 0x06000911 RID: 2321 RVA: 0x000153A0 File Offset: 0x000135A0
			public MethodOptions.Builder SetUninterpretedOption(int index, UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = value;
				return this;
			}

			// Token: 0x06000912 RID: 2322 RVA: 0x000153C7 File Offset: 0x000135C7
			public MethodOptions.Builder SetUninterpretedOption(int index, UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x06000913 RID: 2323 RVA: 0x000153F3 File Offset: 0x000135F3
			public MethodOptions.Builder AddUninterpretedOption(UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(value);
				return this;
			}

			// Token: 0x06000914 RID: 2324 RVA: 0x00015419 File Offset: 0x00013619
			public MethodOptions.Builder AddUninterpretedOption(UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x06000915 RID: 2325 RVA: 0x00015444 File Offset: 0x00013644
			public MethodOptions.Builder AddRangeUninterpretedOption(IEnumerable<UninterpretedOption> values)
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(values);
				return this;
			}

			// Token: 0x06000916 RID: 2326 RVA: 0x0001545F File Offset: 0x0001365F
			public MethodOptions.Builder ClearUninterpretedOption()
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Clear();
				return this;
			}

			// Token: 0x040001EA RID: 490
			private bool resultIsReadOnly;

			// Token: 0x040001EB RID: 491
			private MethodOptions result;
		}
	}
}
