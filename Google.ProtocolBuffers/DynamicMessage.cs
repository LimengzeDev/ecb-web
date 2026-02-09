using System;
using System.Collections.Generic;
using System.IO;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public sealed class DynamicMessage : AbstractMessage<DynamicMessage, DynamicMessage.Builder>
	{
		// Token: 0x06000264 RID: 612 RVA: 0x00006DC8 File Offset: 0x00004FC8
		private DynamicMessage(MessageDescriptor type, FieldSet fields, UnknownFieldSet unknownFields)
		{
			this.type = type;
			this.fields = fields;
			this.unknownFields = unknownFields;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00006DEC File Offset: 0x00004FEC
		public static DynamicMessage GetDefaultInstance(MessageDescriptor type)
		{
			return new DynamicMessage(type, FieldSet.DefaultInstance, UnknownFieldSet.DefaultInstance);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00006E00 File Offset: 0x00005000
		public static DynamicMessage ParseFrom(MessageDescriptor type, ICodedInputStream input)
		{
			DynamicMessage.Builder builder = DynamicMessage.CreateBuilder(type);
			DynamicMessage.Builder builder2 = builder.MergeFrom(input);
			return builder2.BuildParsed();
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00006E24 File Offset: 0x00005024
		public static DynamicMessage ParseFrom(MessageDescriptor type, ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			DynamicMessage.Builder builder = DynamicMessage.CreateBuilder(type);
			DynamicMessage.Builder builder2 = builder.MergeFrom(input, extensionRegistry);
			return builder2.BuildParsed();
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00006E48 File Offset: 0x00005048
		public static DynamicMessage ParseFrom(MessageDescriptor type, Stream input)
		{
			DynamicMessage.Builder builder = DynamicMessage.CreateBuilder(type);
			DynamicMessage.Builder builder2 = builder.MergeFrom(input);
			return builder2.BuildParsed();
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00006E6C File Offset: 0x0000506C
		public static DynamicMessage ParseFrom(MessageDescriptor type, Stream input, ExtensionRegistry extensionRegistry)
		{
			DynamicMessage.Builder builder = DynamicMessage.CreateBuilder(type);
			DynamicMessage.Builder builder2 = builder.MergeFrom(input, extensionRegistry);
			return builder2.BuildParsed();
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00006E90 File Offset: 0x00005090
		public static DynamicMessage ParseFrom(MessageDescriptor type, ByteString data)
		{
			DynamicMessage.Builder builder = DynamicMessage.CreateBuilder(type);
			DynamicMessage.Builder builder2 = builder.MergeFrom(data);
			return builder2.BuildParsed();
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00006EB4 File Offset: 0x000050B4
		public static DynamicMessage ParseFrom(MessageDescriptor type, ByteString data, ExtensionRegistry extensionRegistry)
		{
			DynamicMessage.Builder builder = DynamicMessage.CreateBuilder(type);
			DynamicMessage.Builder builder2 = builder.MergeFrom(data, extensionRegistry);
			return builder2.BuildParsed();
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00006ED8 File Offset: 0x000050D8
		public static DynamicMessage ParseFrom(MessageDescriptor type, byte[] data)
		{
			DynamicMessage.Builder builder = DynamicMessage.CreateBuilder(type);
			DynamicMessage.Builder builder2 = builder.MergeFrom(data);
			return builder2.BuildParsed();
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00006EFC File Offset: 0x000050FC
		public static DynamicMessage ParseFrom(MessageDescriptor type, byte[] data, ExtensionRegistry extensionRegistry)
		{
			DynamicMessage.Builder builder = DynamicMessage.CreateBuilder(type);
			DynamicMessage.Builder builder2 = builder.MergeFrom(data, extensionRegistry);
			return builder2.BuildParsed();
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00006F1F File Offset: 0x0000511F
		public static DynamicMessage.Builder CreateBuilder(MessageDescriptor type)
		{
			return new DynamicMessage.Builder(type);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00006F27 File Offset: 0x00005127
		public static DynamicMessage.Builder CreateBuilder(IMessage prototype)
		{
			return new DynamicMessage.Builder(prototype.DescriptorForType).MergeFrom(prototype);
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00006F3A File Offset: 0x0000513A
		public override MessageDescriptor DescriptorForType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00006F42 File Offset: 0x00005142
		public override DynamicMessage DefaultInstanceForType
		{
			get
			{
				return DynamicMessage.GetDefaultInstance(this.type);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00006F4F File Offset: 0x0000514F
		public override IDictionary<FieldDescriptor, object> AllFields
		{
			get
			{
				return this.fields.AllFieldDescriptors;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00006F5C File Offset: 0x0000515C
		public override bool HasField(FieldDescriptor field)
		{
			this.VerifyContainingType(field);
			return this.fields.HasField(field);
		}

		// Token: 0x17000061 RID: 97
		public override object this[FieldDescriptor field]
		{
			get
			{
				this.VerifyContainingType(field);
				object obj = this.fields[field];
				if (obj == null)
				{
					obj = DynamicMessage.GetDefaultInstance(field.MessageType);
				}
				return obj;
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00006FA5 File Offset: 0x000051A5
		public override int GetRepeatedFieldCount(FieldDescriptor field)
		{
			this.VerifyContainingType(field);
			return this.fields.GetRepeatedFieldCount(field);
		}

		// Token: 0x17000062 RID: 98
		public override object this[FieldDescriptor field, int index]
		{
			get
			{
				this.VerifyContainingType(field);
				return this.fields[field, index];
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00006FD0 File Offset: 0x000051D0
		public override UnknownFieldSet UnknownFields
		{
			get
			{
				return this.unknownFields;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00006FD8 File Offset: 0x000051D8
		public bool Initialized
		{
			get
			{
				return this.fields.IsInitializedWithRespectTo(this.type.Fields);
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00006FF0 File Offset: 0x000051F0
		public override void WriteTo(ICodedOutputStream output)
		{
			this.fields.WriteTo(output);
			if (this.type.Options.MessageSetWireFormat)
			{
				this.unknownFields.WriteAsMessageSetTo(output);
				return;
			}
			this.unknownFields.WriteTo(output);
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000702C File Offset: 0x0000522C
		public override int SerializedSize
		{
			get
			{
				int num = this.memoizedSize;
				if (num != -1)
				{
					return num;
				}
				num = this.fields.SerializedSize;
				if (this.type.Options.MessageSetWireFormat)
				{
					num += this.unknownFields.SerializedSizeAsMessageSet;
				}
				else
				{
					num += this.unknownFields.SerializedSize;
				}
				this.memoizedSize = num;
				return num;
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000708A File Offset: 0x0000528A
		public override DynamicMessage.Builder CreateBuilderForType()
		{
			return new DynamicMessage.Builder(this.type);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00007097 File Offset: 0x00005297
		public override DynamicMessage.Builder ToBuilder()
		{
			return this.CreateBuilderForType().MergeFrom(this);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x000070A5 File Offset: 0x000052A5
		private void VerifyContainingType(FieldDescriptor field)
		{
			if (field.ContainingType != this.type)
			{
				throw new ArgumentException("FieldDescriptor does not match message type.");
			}
		}

		// Token: 0x04000022 RID: 34
		private readonly MessageDescriptor type;

		// Token: 0x04000023 RID: 35
		private readonly FieldSet fields;

		// Token: 0x04000024 RID: 36
		private readonly UnknownFieldSet unknownFields;

		// Token: 0x04000025 RID: 37
		private int memoizedSize = -1;

		// Token: 0x02000028 RID: 40
		[Serializable]
		public sealed class Builder : AbstractBuilder<DynamicMessage, DynamicMessage.Builder>
		{
			// Token: 0x0600027E RID: 638 RVA: 0x000070C0 File Offset: 0x000052C0
			internal Builder(MessageDescriptor type)
			{
				this.type = type;
				this.fields = FieldSet.CreateInstance();
				this.unknownFields = UnknownFieldSet.DefaultInstance;
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x0600027F RID: 639 RVA: 0x000070E5 File Offset: 0x000052E5
			protected override DynamicMessage.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000280 RID: 640 RVA: 0x000070E8 File Offset: 0x000052E8
			public override DynamicMessage.Builder Clear()
			{
				this.fields.Clear();
				return this;
			}

			// Token: 0x06000281 RID: 641 RVA: 0x000070F6 File Offset: 0x000052F6
			public override DynamicMessage.Builder MergeFrom(IMessage other)
			{
				if (other.DescriptorForType != this.type)
				{
					throw new ArgumentException("MergeFrom(IMessage) can only merge messages of the same type.");
				}
				this.fields.MergeFrom(other);
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x06000282 RID: 642 RVA: 0x0000712C File Offset: 0x0000532C
			public override DynamicMessage.Builder MergeFrom(DynamicMessage other)
			{
				return this.MergeFrom(other);
			}

			// Token: 0x06000283 RID: 643 RVA: 0x00007142 File Offset: 0x00005342
			public override DynamicMessage Build()
			{
				if (this.fields != null && !this.IsInitialized)
				{
					throw new UninitializedMessageException(new DynamicMessage(this.type, this.fields, this.unknownFields));
				}
				return this.BuildPartial();
			}

			// Token: 0x06000284 RID: 644 RVA: 0x00007177 File Offset: 0x00005377
			internal DynamicMessage BuildParsed()
			{
				if (!this.IsInitialized)
				{
					throw new UninitializedMessageException(new DynamicMessage(this.type, this.fields, this.unknownFields)).AsInvalidProtocolBufferException();
				}
				return this.BuildPartial();
			}

			// Token: 0x06000285 RID: 645 RVA: 0x000071AC File Offset: 0x000053AC
			public override DynamicMessage BuildPartial()
			{
				if (this.fields == null)
				{
					throw new InvalidOperationException("Build() has already been called on this Builder.");
				}
				this.fields.MakeImmutable();
				DynamicMessage result = new DynamicMessage(this.type, this.fields, this.unknownFields);
				this.fields = null;
				this.unknownFields = null;
				return result;
			}

			// Token: 0x06000286 RID: 646 RVA: 0x00007200 File Offset: 0x00005400
			public override DynamicMessage.Builder Clone()
			{
				DynamicMessage.Builder builder = new DynamicMessage.Builder(this.type);
				builder.fields.MergeFrom(this.fields);
				return builder;
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000287 RID: 647 RVA: 0x0000722B File Offset: 0x0000542B
			public override bool IsInitialized
			{
				get
				{
					return this.fields.IsInitializedWithRespectTo(this.type.Fields);
				}
			}

			// Token: 0x06000288 RID: 648 RVA: 0x00007244 File Offset: 0x00005444
			public override DynamicMessage.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				UnknownFieldSet.Builder builder = UnknownFieldSet.CreateBuilder(this.unknownFields);
				builder.MergeFrom(input, extensionRegistry, this);
				this.unknownFields = builder.Build();
				return this;
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x06000289 RID: 649 RVA: 0x00007273 File Offset: 0x00005473
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return this.type;
				}
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600028A RID: 650 RVA: 0x0000727B File Offset: 0x0000547B
			public override DynamicMessage DefaultInstanceForType
			{
				get
				{
					return DynamicMessage.GetDefaultInstance(this.type);
				}
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x0600028B RID: 651 RVA: 0x00007288 File Offset: 0x00005488
			public override IDictionary<FieldDescriptor, object> AllFields
			{
				get
				{
					return this.fields.AllFieldDescriptors;
				}
			}

			// Token: 0x0600028C RID: 652 RVA: 0x00007295 File Offset: 0x00005495
			public override IBuilder CreateBuilderForField(FieldDescriptor field)
			{
				this.VerifyContainingType(field);
				if (field.MappedType != MappedType.Message)
				{
					throw new ArgumentException("CreateBuilderForField is only valid for fields with message type.");
				}
				return new DynamicMessage.Builder(field.MessageType);
			}

			// Token: 0x0600028D RID: 653 RVA: 0x000072BE File Offset: 0x000054BE
			public override bool HasField(FieldDescriptor field)
			{
				this.VerifyContainingType(field);
				return this.fields.HasField(field);
			}

			// Token: 0x1700006B RID: 107
			public override object this[FieldDescriptor field, int index]
			{
				get
				{
					this.VerifyContainingType(field);
					return this.fields[field, index];
				}
				set
				{
					this.VerifyContainingType(field);
					this.fields[field, index] = value;
				}
			}

			// Token: 0x1700006C RID: 108
			public override object this[FieldDescriptor field]
			{
				get
				{
					this.VerifyContainingType(field);
					object obj = this.fields[field];
					if (obj == null)
					{
						obj = DynamicMessage.GetDefaultInstance(field.MessageType);
					}
					return obj;
				}
				set
				{
					this.VerifyContainingType(field);
					this.fields[field] = value;
				}
			}

			// Token: 0x06000292 RID: 658 RVA: 0x00007347 File Offset: 0x00005547
			public override DynamicMessage.Builder ClearField(FieldDescriptor field)
			{
				this.VerifyContainingType(field);
				this.fields.ClearField(field);
				return this;
			}

			// Token: 0x06000293 RID: 659 RVA: 0x0000735D File Offset: 0x0000555D
			public override int GetRepeatedFieldCount(FieldDescriptor field)
			{
				this.VerifyContainingType(field);
				return this.fields.GetRepeatedFieldCount(field);
			}

			// Token: 0x06000294 RID: 660 RVA: 0x00007372 File Offset: 0x00005572
			public override DynamicMessage.Builder AddRepeatedField(FieldDescriptor field, object value)
			{
				this.VerifyContainingType(field);
				this.fields.AddRepeatedField(field, value);
				return this;
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000295 RID: 661 RVA: 0x00007389 File Offset: 0x00005589
			// (set) Token: 0x06000296 RID: 662 RVA: 0x00007391 File Offset: 0x00005591
			public override UnknownFieldSet UnknownFields
			{
				get
				{
					return this.unknownFields;
				}
				set
				{
					this.unknownFields = value;
				}
			}

			// Token: 0x06000297 RID: 663 RVA: 0x0000739A File Offset: 0x0000559A
			private void VerifyContainingType(FieldDescriptor field)
			{
				if (field.ContainingType != this.type)
				{
					throw new ArgumentException("FieldDescriptor does not match message type.");
				}
			}

			// Token: 0x04000026 RID: 38
			private readonly MessageDescriptor type;

			// Token: 0x04000027 RID: 39
			private FieldSet fields;

			// Token: 0x04000028 RID: 40
			private UnknownFieldSet unknownFields;
		}
	}
}
