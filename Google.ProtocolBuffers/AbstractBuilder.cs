using System;
using System.Collections;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public abstract class AbstractBuilder<TMessage, TBuilder> : AbstractBuilderLite<TMessage, TBuilder>, IBuilder<TMessage, TBuilder>, IBuilder, IBuilderLite<TMessage, TBuilder>, IBuilderLite where TMessage : AbstractMessage<TMessage, TBuilder> where TBuilder : AbstractBuilder<TMessage, TBuilder>
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000078 RID: 120
		// (set) Token: 0x06000079 RID: 121
		public abstract UnknownFieldSet UnknownFields { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007A RID: 122
		public abstract IDictionary<FieldDescriptor, object> AllFields { get; }

		// Token: 0x17000017 RID: 23
		public abstract object this[FieldDescriptor field]
		{
			get;
			set;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007D RID: 125
		public abstract MessageDescriptor DescriptorForType { get; }

		// Token: 0x0600007E RID: 126
		public abstract int GetRepeatedFieldCount(FieldDescriptor field);

		// Token: 0x17000019 RID: 25
		public abstract object this[FieldDescriptor field, int index]
		{
			get;
			set;
		}

		// Token: 0x06000081 RID: 129
		public abstract bool HasField(FieldDescriptor field);

		// Token: 0x06000082 RID: 130
		public abstract IBuilder CreateBuilderForField(FieldDescriptor field);

		// Token: 0x06000083 RID: 131
		public abstract TBuilder ClearField(FieldDescriptor field);

		// Token: 0x06000084 RID: 132
		public abstract TBuilder AddRepeatedField(FieldDescriptor field, object value);

		// Token: 0x06000085 RID: 133 RVA: 0x00002436 File Offset: 0x00000636
		public TBuilder SetUnknownFields(UnknownFieldSet fields)
		{
			this.UnknownFields = fields;
			return this.ThisBuilder;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002448 File Offset: 0x00000648
		public override TBuilder Clear()
		{
			foreach (FieldDescriptor field in this.AllFields.Keys)
			{
				this.ClearField(field);
			}
			return this.ThisBuilder;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000024A4 File Offset: 0x000006A4
		public sealed override TBuilder MergeFrom(IMessageLite other)
		{
			if (other is IMessage)
			{
				return this.MergeFrom((IMessage)other);
			}
			throw new ArgumentException("MergeFrom(Message) can only merge messages of the same type.");
		}

		// Token: 0x06000088 RID: 136
		public abstract TBuilder MergeFrom(TMessage other);

		// Token: 0x06000089 RID: 137 RVA: 0x000024C8 File Offset: 0x000006C8
		public virtual TBuilder MergeFrom(IMessage other)
		{
			if (other.DescriptorForType != this.DescriptorForType)
			{
				throw new ArgumentException("MergeFrom(IMessage) can only merge messages of the same type.");
			}
			foreach (KeyValuePair<FieldDescriptor, object> keyValuePair in other.AllFields)
			{
				FieldDescriptor key = keyValuePair.Key;
				if (key.IsRepeated)
				{
					using (IEnumerator enumerator2 = ((IEnumerable)keyValuePair.Value).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object value = enumerator2.Current;
							this.AddRepeatedField(key, value);
						}
						continue;
					}
				}
				if (key.MappedType == MappedType.Message)
				{
					IMessageLite messageLite = (IMessageLite)this[key];
					if (messageLite == messageLite.WeakDefaultInstanceForType)
					{
						this[key] = keyValuePair.Value;
					}
					else
					{
						this[key] = messageLite.WeakCreateBuilderForType().WeakMergeFrom(messageLite).WeakMergeFrom((IMessageLite)keyValuePair.Value).WeakBuild();
					}
				}
				else
				{
					this[key] = keyValuePair.Value;
				}
			}
			this.MergeUnknownFields(other.UnknownFields);
			return this.ThisBuilder;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002610 File Offset: 0x00000810
		public override TBuilder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			UnknownFieldSet.Builder builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
			builder.MergeFrom(input, extensionRegistry, this);
			this.UnknownFields = builder.Build();
			return this.ThisBuilder;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002644 File Offset: 0x00000844
		public virtual TBuilder MergeUnknownFields(UnknownFieldSet unknownFields)
		{
			this.UnknownFields = UnknownFieldSet.CreateBuilder(this.UnknownFields).MergeFrom(unknownFields).Build();
			return this.ThisBuilder;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002668 File Offset: 0x00000868
		public virtual IBuilder SetField(FieldDescriptor field, object value)
		{
			this[field] = value;
			return this.ThisBuilder;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000267D File Offset: 0x0000087D
		public virtual IBuilder SetRepeatedField(FieldDescriptor field, int index, object value)
		{
			this[field, index] = value;
			return this.ThisBuilder;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002693 File Offset: 0x00000893
		IMessage IBuilder.WeakBuild()
		{
			return this.Build();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000026A0 File Offset: 0x000008A0
		IBuilder IBuilder.WeakAddRepeatedField(FieldDescriptor field, object value)
		{
			return this.AddRepeatedField(field, value);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000026AF File Offset: 0x000008AF
		IBuilder IBuilder.WeakClear()
		{
			return this.Clear();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000026BC File Offset: 0x000008BC
		IBuilder IBuilder.WeakMergeFrom(IMessage message)
		{
			return this.MergeFrom(message);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000026CA File Offset: 0x000008CA
		IBuilder IBuilder.WeakMergeFrom(ICodedInputStream input)
		{
			return this.MergeFrom(input);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000026D8 File Offset: 0x000008D8
		IBuilder IBuilder.WeakMergeFrom(ICodedInputStream input, ExtensionRegistry registry)
		{
			return this.MergeFrom(input, registry);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000026E7 File Offset: 0x000008E7
		IBuilder IBuilder.WeakMergeFrom(ByteString data)
		{
			return base.MergeFrom(data);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000026F5 File Offset: 0x000008F5
		IBuilder IBuilder.WeakMergeFrom(ByteString data, ExtensionRegistry registry)
		{
			return base.MergeFrom(data, registry);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002704 File Offset: 0x00000904
		IMessage IBuilder.WeakBuildPartial()
		{
			return this.BuildPartial();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002711 File Offset: 0x00000911
		IBuilder IBuilder.WeakClone()
		{
			return this.Clone();
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000098 RID: 152 RVA: 0x0000271E File Offset: 0x0000091E
		IMessage IBuilder.WeakDefaultInstanceForType
		{
			get
			{
				return this.DefaultInstanceForType;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000272B File Offset: 0x0000092B
		IBuilder IBuilder.WeakClearField(FieldDescriptor field)
		{
			return this.ClearField(field);
		}
	}
}
