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
	// Token: 0x0200005D RID: 93
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	public sealed class MessageOptions : ExtendableMessage<MessageOptions, MessageOptions.Builder>
	{
		// Token: 0x060007B5 RID: 1973 RVA: 0x00012925 File Offset: 0x00010B25
		private MessageOptions()
		{
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0001293F File Offset: 0x00010B3F
		public static MessageOptions DefaultInstance
		{
			get
			{
				return MessageOptions.defaultInstance;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00012946 File Offset: 0x00010B46
		public override MessageOptions DefaultInstanceForType
		{
			get
			{
				return MessageOptions.DefaultInstance;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0001294D File Offset: 0x00010B4D
		protected override MessageOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x00012950 File Offset: 0x00010B50
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_MessageOptions__Descriptor;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00012957 File Offset: 0x00010B57
		protected override FieldAccessorTable<MessageOptions, MessageOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_MessageOptions__FieldAccessorTable;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0001295E File Offset: 0x00010B5E
		public bool HasMessageSetWireFormat
		{
			get
			{
				return this.hasMessageSetWireFormat;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x00012966 File Offset: 0x00010B66
		public bool MessageSetWireFormat
		{
			get
			{
				return this.messageSetWireFormat_;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0001296E File Offset: 0x00010B6E
		public bool HasNoStandardDescriptorAccessor
		{
			get
			{
				return this.hasNoStandardDescriptorAccessor;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00012976 File Offset: 0x00010B76
		public bool NoStandardDescriptorAccessor
		{
			get
			{
				return this.noStandardDescriptorAccessor_;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0001297E File Offset: 0x00010B7E
		public IList<UninterpretedOption> UninterpretedOptionList
		{
			get
			{
				return this.uninterpretedOption_;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00012986 File Offset: 0x00010B86
		public int UninterpretedOptionCount
		{
			get
			{
				return this.uninterpretedOption_.Count;
			}
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00012993 File Offset: 0x00010B93
		public UninterpretedOption GetUninterpretedOption(int index)
		{
			return this.uninterpretedOption_[index];
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x000129A4 File Offset: 0x00010BA4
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

		// Token: 0x060007C3 RID: 1987 RVA: 0x00012A04 File Offset: 0x00010C04
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] messageOptionsFieldNames = MessageOptions._messageOptionsFieldNames;
			ExtendableMessage<MessageOptions, MessageOptions.Builder>.ExtensionWriter extensionWriter = base.CreateExtensionWriter(this);
			if (this.hasMessageSetWireFormat)
			{
				output.WriteBool(1, messageOptionsFieldNames[0], this.MessageSetWireFormat);
			}
			if (this.hasNoStandardDescriptorAccessor)
			{
				output.WriteBool(2, messageOptionsFieldNames[1], this.NoStandardDescriptorAccessor);
			}
			if (this.uninterpretedOption_.Count > 0)
			{
				output.WriteMessageArray<UninterpretedOption>(999, messageOptionsFieldNames[2], this.uninterpretedOption_);
			}
			extensionWriter.WriteUntil(536870912, output);
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x00012A90 File Offset: 0x00010C90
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
				if (this.hasMessageSetWireFormat)
				{
					num += CodedOutputStream.ComputeBoolSize(1, this.MessageSetWireFormat);
				}
				if (this.hasNoStandardDescriptorAccessor)
				{
					num += CodedOutputStream.ComputeBoolSize(2, this.NoStandardDescriptorAccessor);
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

		// Token: 0x060007C5 RID: 1989 RVA: 0x00012B40 File Offset: 0x00010D40
		public static MessageOptions ParseFrom(ByteString data)
		{
			return MessageOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x00012B52 File Offset: 0x00010D52
		public static MessageOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return MessageOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00012B65 File Offset: 0x00010D65
		public static MessageOptions ParseFrom(byte[] data)
		{
			return MessageOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00012B77 File Offset: 0x00010D77
		public static MessageOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return MessageOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00012B8A File Offset: 0x00010D8A
		public static MessageOptions ParseFrom(Stream input)
		{
			return MessageOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00012B9C File Offset: 0x00010D9C
		public static MessageOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return MessageOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00012BAF File Offset: 0x00010DAF
		public static MessageOptions ParseDelimitedFrom(Stream input)
		{
			return MessageOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00012BC1 File Offset: 0x00010DC1
		public static MessageOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return MessageOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00012BD4 File Offset: 0x00010DD4
		public static MessageOptions ParseFrom(ICodedInputStream input)
		{
			return MessageOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00012BE6 File Offset: 0x00010DE6
		public static MessageOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return MessageOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00012BF9 File Offset: 0x00010DF9
		private MessageOptions MakeReadOnly()
		{
			this.uninterpretedOption_.MakeReadOnly();
			return this;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00012C07 File Offset: 0x00010E07
		public static MessageOptions.Builder CreateBuilder()
		{
			return new MessageOptions.Builder();
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00012C0E File Offset: 0x00010E0E
		public override MessageOptions.Builder ToBuilder()
		{
			return MessageOptions.CreateBuilder(this);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00012C16 File Offset: 0x00010E16
		public override MessageOptions.Builder CreateBuilderForType()
		{
			return new MessageOptions.Builder();
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00012C1D File Offset: 0x00010E1D
		public static MessageOptions.Builder CreateBuilder(MessageOptions prototype)
		{
			return new MessageOptions.Builder(prototype);
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00012C34 File Offset: 0x00010E34
		static MessageOptions()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040001A6 RID: 422
		public const int MessageSetWireFormatFieldNumber = 1;

		// Token: 0x040001A7 RID: 423
		public const int NoStandardDescriptorAccessorFieldNumber = 2;

		// Token: 0x040001A8 RID: 424
		public const int UninterpretedOptionFieldNumber = 999;

		// Token: 0x040001A9 RID: 425
		private static readonly MessageOptions defaultInstance = new MessageOptions().MakeReadOnly();

		// Token: 0x040001AA RID: 426
		private static readonly string[] _messageOptionsFieldNames = new string[]
		{
			"message_set_wire_format",
			"no_standard_descriptor_accessor",
			"uninterpreted_option"
		};

		// Token: 0x040001AB RID: 427
		private static readonly uint[] _messageOptionsFieldTags = new uint[]
		{
			8U,
			16U,
			7994U
		};

		// Token: 0x040001AC RID: 428
		private bool hasMessageSetWireFormat;

		// Token: 0x040001AD RID: 429
		private bool messageSetWireFormat_;

		// Token: 0x040001AE RID: 430
		private bool hasNoStandardDescriptorAccessor;

		// Token: 0x040001AF RID: 431
		private bool noStandardDescriptorAccessor_;

		// Token: 0x040001B0 RID: 432
		private PopsicleList<UninterpretedOption> uninterpretedOption_ = new PopsicleList<UninterpretedOption>();

		// Token: 0x040001B1 RID: 433
		private int memoizedSerializedSize = -1;

		// Token: 0x0200005E RID: 94
		[DebuggerNonUserCode]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[CompilerGenerated]
		public sealed class Builder : ExtendableBuilder<MessageOptions, MessageOptions.Builder>
		{
			// Token: 0x1700023C RID: 572
			// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00012C97 File Offset: 0x00010E97
			protected override MessageOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x060007D6 RID: 2006 RVA: 0x00012C9A File Offset: 0x00010E9A
			public Builder()
			{
				this.result = MessageOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060007D7 RID: 2007 RVA: 0x00012CB4 File Offset: 0x00010EB4
			internal Builder(MessageOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060007D8 RID: 2008 RVA: 0x00012CCC File Offset: 0x00010ECC
			private MessageOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					MessageOptions other = this.result;
					this.result = new MessageOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x1700023D RID: 573
			// (get) Token: 0x060007D9 RID: 2009 RVA: 0x00012D08 File Offset: 0x00010F08
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x1700023E RID: 574
			// (get) Token: 0x060007DA RID: 2010 RVA: 0x00012D15 File Offset: 0x00010F15
			protected override MessageOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x060007DB RID: 2011 RVA: 0x00012D1D File Offset: 0x00010F1D
			public override MessageOptions.Builder Clear()
			{
				this.result = MessageOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x060007DC RID: 2012 RVA: 0x00012D32 File Offset: 0x00010F32
			public override MessageOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new MessageOptions.Builder(this.result);
				}
				return new MessageOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x1700023F RID: 575
			// (get) Token: 0x060007DD RID: 2013 RVA: 0x00012D58 File Offset: 0x00010F58
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return MessageOptions.Descriptor;
				}
			}

			// Token: 0x17000240 RID: 576
			// (get) Token: 0x060007DE RID: 2014 RVA: 0x00012D5F File Offset: 0x00010F5F
			public override MessageOptions DefaultInstanceForType
			{
				get
				{
					return MessageOptions.DefaultInstance;
				}
			}

			// Token: 0x060007DF RID: 2015 RVA: 0x00012D66 File Offset: 0x00010F66
			public override MessageOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x060007E0 RID: 2016 RVA: 0x00012D89 File Offset: 0x00010F89
			public override MessageOptions.Builder MergeFrom(IMessage other)
			{
				if (other is MessageOptions)
				{
					return this.MergeFrom((MessageOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x060007E1 RID: 2017 RVA: 0x00012DAC File Offset: 0x00010FAC
			public override MessageOptions.Builder MergeFrom(MessageOptions other)
			{
				if (other == MessageOptions.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasMessageSetWireFormat)
				{
					this.MessageSetWireFormat = other.MessageSetWireFormat;
				}
				if (other.HasNoStandardDescriptorAccessor)
				{
					this.NoStandardDescriptorAccessor = other.NoStandardDescriptorAccessor;
				}
				if (other.uninterpretedOption_.Count != 0)
				{
					this.result.uninterpretedOption_.Add(other.uninterpretedOption_);
				}
				base.MergeExtensionFields(other);
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x060007E2 RID: 2018 RVA: 0x00012E2A File Offset: 0x0001102A
			public override MessageOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x060007E3 RID: 2019 RVA: 0x00012E38 File Offset: 0x00011038
			public override MessageOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(MessageOptions._messageOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = MessageOptions._messageOptionsFieldTags[num2];
					}
					uint num3 = num;
					if (num3 <= 8U)
					{
						if (num3 == 0U)
						{
							throw InvalidProtocolBufferException.InvalidTag();
						}
						if (num3 == 8U)
						{
							this.result.hasMessageSetWireFormat = input.ReadBool(ref this.result.messageSetWireFormat_);
							continue;
						}
					}
					else
					{
						if (num3 == 16U)
						{
							this.result.hasNoStandardDescriptorAccessor = input.ReadBool(ref this.result.noStandardDescriptorAccessor_);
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

			// Token: 0x17000241 RID: 577
			// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00012F6D File Offset: 0x0001116D
			public bool HasMessageSetWireFormat
			{
				get
				{
					return this.result.hasMessageSetWireFormat;
				}
			}

			// Token: 0x17000242 RID: 578
			// (get) Token: 0x060007E5 RID: 2021 RVA: 0x00012F7A File Offset: 0x0001117A
			// (set) Token: 0x060007E6 RID: 2022 RVA: 0x00012F87 File Offset: 0x00011187
			public bool MessageSetWireFormat
			{
				get
				{
					return this.result.MessageSetWireFormat;
				}
				set
				{
					this.SetMessageSetWireFormat(value);
				}
			}

			// Token: 0x060007E7 RID: 2023 RVA: 0x00012F91 File Offset: 0x00011191
			public MessageOptions.Builder SetMessageSetWireFormat(bool value)
			{
				this.PrepareBuilder();
				this.result.hasMessageSetWireFormat = true;
				this.result.messageSetWireFormat_ = value;
				return this;
			}

			// Token: 0x060007E8 RID: 2024 RVA: 0x00012FB3 File Offset: 0x000111B3
			public MessageOptions.Builder ClearMessageSetWireFormat()
			{
				this.PrepareBuilder();
				this.result.hasMessageSetWireFormat = false;
				this.result.messageSetWireFormat_ = false;
				return this;
			}

			// Token: 0x17000243 RID: 579
			// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00012FD5 File Offset: 0x000111D5
			public bool HasNoStandardDescriptorAccessor
			{
				get
				{
					return this.result.hasNoStandardDescriptorAccessor;
				}
			}

			// Token: 0x17000244 RID: 580
			// (get) Token: 0x060007EA RID: 2026 RVA: 0x00012FE2 File Offset: 0x000111E2
			// (set) Token: 0x060007EB RID: 2027 RVA: 0x00012FEF File Offset: 0x000111EF
			public bool NoStandardDescriptorAccessor
			{
				get
				{
					return this.result.NoStandardDescriptorAccessor;
				}
				set
				{
					this.SetNoStandardDescriptorAccessor(value);
				}
			}

			// Token: 0x060007EC RID: 2028 RVA: 0x00012FF9 File Offset: 0x000111F9
			public MessageOptions.Builder SetNoStandardDescriptorAccessor(bool value)
			{
				this.PrepareBuilder();
				this.result.hasNoStandardDescriptorAccessor = true;
				this.result.noStandardDescriptorAccessor_ = value;
				return this;
			}

			// Token: 0x060007ED RID: 2029 RVA: 0x0001301B File Offset: 0x0001121B
			public MessageOptions.Builder ClearNoStandardDescriptorAccessor()
			{
				this.PrepareBuilder();
				this.result.hasNoStandardDescriptorAccessor = false;
				this.result.noStandardDescriptorAccessor_ = false;
				return this;
			}

			// Token: 0x17000245 RID: 581
			// (get) Token: 0x060007EE RID: 2030 RVA: 0x0001303D File Offset: 0x0001123D
			public IPopsicleList<UninterpretedOption> UninterpretedOptionList
			{
				get
				{
					return this.PrepareBuilder().uninterpretedOption_;
				}
			}

			// Token: 0x17000246 RID: 582
			// (get) Token: 0x060007EF RID: 2031 RVA: 0x0001304A File Offset: 0x0001124A
			public int UninterpretedOptionCount
			{
				get
				{
					return this.result.UninterpretedOptionCount;
				}
			}

			// Token: 0x060007F0 RID: 2032 RVA: 0x00013057 File Offset: 0x00011257
			public UninterpretedOption GetUninterpretedOption(int index)
			{
				return this.result.GetUninterpretedOption(index);
			}

			// Token: 0x060007F1 RID: 2033 RVA: 0x00013065 File Offset: 0x00011265
			public MessageOptions.Builder SetUninterpretedOption(int index, UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = value;
				return this;
			}

			// Token: 0x060007F2 RID: 2034 RVA: 0x0001308C File Offset: 0x0001128C
			public MessageOptions.Builder SetUninterpretedOption(int index, UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060007F3 RID: 2035 RVA: 0x000130B8 File Offset: 0x000112B8
			public MessageOptions.Builder AddUninterpretedOption(UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(value);
				return this;
			}

			// Token: 0x060007F4 RID: 2036 RVA: 0x000130DE File Offset: 0x000112DE
			public MessageOptions.Builder AddUninterpretedOption(UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060007F5 RID: 2037 RVA: 0x00013109 File Offset: 0x00011309
			public MessageOptions.Builder AddRangeUninterpretedOption(IEnumerable<UninterpretedOption> values)
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(values);
				return this;
			}

			// Token: 0x060007F6 RID: 2038 RVA: 0x00013124 File Offset: 0x00011324
			public MessageOptions.Builder ClearUninterpretedOption()
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Clear();
				return this;
			}

			// Token: 0x040001B2 RID: 434
			private bool resultIsReadOnly;

			// Token: 0x040001B3 RID: 435
			private MessageOptions result;
		}
	}
}
