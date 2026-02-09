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
	// Token: 0x02000067 RID: 103
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public sealed class ServiceOptions : ExtendableMessage<ServiceOptions, ServiceOptions.Builder>
	{
		// Token: 0x060008AF RID: 2223 RVA: 0x00014809 File Offset: 0x00012A09
		private ServiceOptions()
		{
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00014823 File Offset: 0x00012A23
		public static ServiceOptions DefaultInstance
		{
			get
			{
				return ServiceOptions.defaultInstance;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0001482A File Offset: 0x00012A2A
		public override ServiceOptions DefaultInstanceForType
		{
			get
			{
				return ServiceOptions.DefaultInstance;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x00014831 File Offset: 0x00012A31
		protected override ServiceOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x00014834 File Offset: 0x00012A34
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_ServiceOptions__Descriptor;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x0001483B File Offset: 0x00012A3B
		protected override FieldAccessorTable<ServiceOptions, ServiceOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_ServiceOptions__FieldAccessorTable;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x00014842 File Offset: 0x00012A42
		public IList<UninterpretedOption> UninterpretedOptionList
		{
			get
			{
				return this.uninterpretedOption_;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x0001484A File Offset: 0x00012A4A
		public int UninterpretedOptionCount
		{
			get
			{
				return this.uninterpretedOption_.Count;
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00014857 File Offset: 0x00012A57
		public UninterpretedOption GetUninterpretedOption(int index)
		{
			return this.uninterpretedOption_[index];
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x00014868 File Offset: 0x00012A68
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

		// Token: 0x060008B9 RID: 2233 RVA: 0x000148C8 File Offset: 0x00012AC8
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] serviceOptionsFieldNames = ServiceOptions._serviceOptionsFieldNames;
			ExtendableMessage<ServiceOptions, ServiceOptions.Builder>.ExtensionWriter extensionWriter = base.CreateExtensionWriter(this);
			if (this.uninterpretedOption_.Count > 0)
			{
				output.WriteMessageArray<UninterpretedOption>(999, serviceOptionsFieldNames[0], this.uninterpretedOption_);
			}
			extensionWriter.WriteUntil(536870912, output);
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x00014924 File Offset: 0x00012B24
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

		// Token: 0x060008BB RID: 2235 RVA: 0x000149A8 File Offset: 0x00012BA8
		public static ServiceOptions ParseFrom(ByteString data)
		{
			return ServiceOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x000149BA File Offset: 0x00012BBA
		public static ServiceOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return ServiceOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x000149CD File Offset: 0x00012BCD
		public static ServiceOptions ParseFrom(byte[] data)
		{
			return ServiceOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x000149DF File Offset: 0x00012BDF
		public static ServiceOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return ServiceOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x000149F2 File Offset: 0x00012BF2
		public static ServiceOptions ParseFrom(Stream input)
		{
			return ServiceOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00014A04 File Offset: 0x00012C04
		public static ServiceOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return ServiceOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00014A17 File Offset: 0x00012C17
		public static ServiceOptions ParseDelimitedFrom(Stream input)
		{
			return ServiceOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00014A29 File Offset: 0x00012C29
		public static ServiceOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return ServiceOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00014A3C File Offset: 0x00012C3C
		public static ServiceOptions ParseFrom(ICodedInputStream input)
		{
			return ServiceOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00014A4E File Offset: 0x00012C4E
		public static ServiceOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return ServiceOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00014A61 File Offset: 0x00012C61
		private ServiceOptions MakeReadOnly()
		{
			this.uninterpretedOption_.MakeReadOnly();
			return this;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00014A6F File Offset: 0x00012C6F
		public static ServiceOptions.Builder CreateBuilder()
		{
			return new ServiceOptions.Builder();
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00014A76 File Offset: 0x00012C76
		public override ServiceOptions.Builder ToBuilder()
		{
			return ServiceOptions.CreateBuilder(this);
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00014A7E File Offset: 0x00012C7E
		public override ServiceOptions.Builder CreateBuilderForType()
		{
			return new ServiceOptions.Builder();
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00014A85 File Offset: 0x00012C85
		public static ServiceOptions.Builder CreateBuilder(ServiceOptions prototype)
		{
			return new ServiceOptions.Builder(prototype);
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00014A90 File Offset: 0x00012C90
		static ServiceOptions()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040001DC RID: 476
		public const int UninterpretedOptionFieldNumber = 999;

		// Token: 0x040001DD RID: 477
		private static readonly ServiceOptions defaultInstance = new ServiceOptions().MakeReadOnly();

		// Token: 0x040001DE RID: 478
		private static readonly string[] _serviceOptionsFieldNames = new string[]
		{
			"uninterpreted_option"
		};

		// Token: 0x040001DF RID: 479
		private static readonly uint[] _serviceOptionsFieldTags = new uint[]
		{
			7994U
		};

		// Token: 0x040001E0 RID: 480
		private PopsicleList<UninterpretedOption> uninterpretedOption_ = new PopsicleList<UninterpretedOption>();

		// Token: 0x040001E1 RID: 481
		private int memoizedSerializedSize = -1;

		// Token: 0x02000068 RID: 104
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[CompilerGenerated]
		[DebuggerNonUserCode]
		public sealed class Builder : ExtendableBuilder<ServiceOptions, ServiceOptions.Builder>
		{
			// Token: 0x17000290 RID: 656
			// (get) Token: 0x060008CB RID: 2251 RVA: 0x00014AE2 File Offset: 0x00012CE2
			protected override ServiceOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x060008CC RID: 2252 RVA: 0x00014AE5 File Offset: 0x00012CE5
			public Builder()
			{
				this.result = ServiceOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060008CD RID: 2253 RVA: 0x00014AFF File Offset: 0x00012CFF
			internal Builder(ServiceOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060008CE RID: 2254 RVA: 0x00014B18 File Offset: 0x00012D18
			private ServiceOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					ServiceOptions other = this.result;
					this.result = new ServiceOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x17000291 RID: 657
			// (get) Token: 0x060008CF RID: 2255 RVA: 0x00014B54 File Offset: 0x00012D54
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x17000292 RID: 658
			// (get) Token: 0x060008D0 RID: 2256 RVA: 0x00014B61 File Offset: 0x00012D61
			protected override ServiceOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x060008D1 RID: 2257 RVA: 0x00014B69 File Offset: 0x00012D69
			public override ServiceOptions.Builder Clear()
			{
				this.result = ServiceOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x060008D2 RID: 2258 RVA: 0x00014B7E File Offset: 0x00012D7E
			public override ServiceOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new ServiceOptions.Builder(this.result);
				}
				return new ServiceOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x17000293 RID: 659
			// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00014BA4 File Offset: 0x00012DA4
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return ServiceOptions.Descriptor;
				}
			}

			// Token: 0x17000294 RID: 660
			// (get) Token: 0x060008D4 RID: 2260 RVA: 0x00014BAB File Offset: 0x00012DAB
			public override ServiceOptions DefaultInstanceForType
			{
				get
				{
					return ServiceOptions.DefaultInstance;
				}
			}

			// Token: 0x060008D5 RID: 2261 RVA: 0x00014BB2 File Offset: 0x00012DB2
			public override ServiceOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x060008D6 RID: 2262 RVA: 0x00014BD5 File Offset: 0x00012DD5
			public override ServiceOptions.Builder MergeFrom(IMessage other)
			{
				if (other is ServiceOptions)
				{
					return this.MergeFrom((ServiceOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x060008D7 RID: 2263 RVA: 0x00014BF8 File Offset: 0x00012DF8
			public override ServiceOptions.Builder MergeFrom(ServiceOptions other)
			{
				if (other == ServiceOptions.DefaultInstance)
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

			// Token: 0x060008D8 RID: 2264 RVA: 0x00014C4E File Offset: 0x00012E4E
			public override ServiceOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x060008D9 RID: 2265 RVA: 0x00014C5C File Offset: 0x00012E5C
			public override ServiceOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(ServiceOptions._serviceOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = ServiceOptions._serviceOptionsFieldTags[num2];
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

			// Token: 0x17000295 RID: 661
			// (get) Token: 0x060008DA RID: 2266 RVA: 0x00014D40 File Offset: 0x00012F40
			public IPopsicleList<UninterpretedOption> UninterpretedOptionList
			{
				get
				{
					return this.PrepareBuilder().uninterpretedOption_;
				}
			}

			// Token: 0x17000296 RID: 662
			// (get) Token: 0x060008DB RID: 2267 RVA: 0x00014D4D File Offset: 0x00012F4D
			public int UninterpretedOptionCount
			{
				get
				{
					return this.result.UninterpretedOptionCount;
				}
			}

			// Token: 0x060008DC RID: 2268 RVA: 0x00014D5A File Offset: 0x00012F5A
			public UninterpretedOption GetUninterpretedOption(int index)
			{
				return this.result.GetUninterpretedOption(index);
			}

			// Token: 0x060008DD RID: 2269 RVA: 0x00014D68 File Offset: 0x00012F68
			public ServiceOptions.Builder SetUninterpretedOption(int index, UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = value;
				return this;
			}

			// Token: 0x060008DE RID: 2270 RVA: 0x00014D8F File Offset: 0x00012F8F
			public ServiceOptions.Builder SetUninterpretedOption(int index, UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060008DF RID: 2271 RVA: 0x00014DBB File Offset: 0x00012FBB
			public ServiceOptions.Builder AddUninterpretedOption(UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(value);
				return this;
			}

			// Token: 0x060008E0 RID: 2272 RVA: 0x00014DE1 File Offset: 0x00012FE1
			public ServiceOptions.Builder AddUninterpretedOption(UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060008E1 RID: 2273 RVA: 0x00014E0C File Offset: 0x0001300C
			public ServiceOptions.Builder AddRangeUninterpretedOption(IEnumerable<UninterpretedOption> values)
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(values);
				return this;
			}

			// Token: 0x060008E2 RID: 2274 RVA: 0x00014E27 File Offset: 0x00013027
			public ServiceOptions.Builder ClearUninterpretedOption()
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Clear();
				return this;
			}

			// Token: 0x040001E2 RID: 482
			private bool resultIsReadOnly;

			// Token: 0x040001E3 RID: 483
			private ServiceOptions result;
		}
	}
}
