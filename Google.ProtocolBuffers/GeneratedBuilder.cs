using System;
using System.Collections;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public abstract class GeneratedBuilder<TMessage, TBuilder> : AbstractBuilder<TMessage, TBuilder> where TMessage : GeneratedMessage<TMessage, TBuilder> where TBuilder : GeneratedBuilder<TMessage, TBuilder>, new()
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000240 RID: 576
		protected abstract TMessage MessageBeingBuilt { get; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00006704 File Offset: 0x00004904
		protected internal FieldAccessorTable<TMessage, TBuilder> InternalFieldAccessors
		{
			get
			{
				TMessage defaultInstanceForType = this.DefaultInstanceForType;
				return defaultInstanceForType.FieldAccessorsFromBuilder;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00006728 File Offset: 0x00004928
		public override IDictionary<FieldDescriptor, object> AllFields
		{
			get
			{
				TMessage messageBeingBuilt = this.MessageBeingBuilt;
				return messageBeingBuilt.AllFields;
			}
		}

		// Token: 0x17000058 RID: 88
		public override object this[FieldDescriptor field]
		{
			get
			{
				if (!field.IsRepeated)
				{
					TMessage messageBeingBuilt = this.MessageBeingBuilt;
					return messageBeingBuilt[field];
				}
				return this.InternalFieldAccessors[field].GetRepeatedWrapper(this.ThisBuilder);
			}
			set
			{
				this.InternalFieldAccessors[field].SetValue(this.ThisBuilder, value);
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000067A8 File Offset: 0x000049A8
		[CLSCompliant(false)]
		protected virtual bool ParseUnknownField(ICodedInputStream input, UnknownFieldSet.Builder unknownFields, ExtensionRegistry extensionRegistry, uint tag, string fieldName)
		{
			return unknownFields.MergeFieldFrom(tag, input);
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000246 RID: 582 RVA: 0x000067B4 File Offset: 0x000049B4
		public override MessageDescriptor DescriptorForType
		{
			get
			{
				TMessage defaultInstanceForType = this.DefaultInstanceForType;
				return defaultInstanceForType.DescriptorForType;
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x000067D8 File Offset: 0x000049D8
		public override int GetRepeatedFieldCount(FieldDescriptor field)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.GetRepeatedFieldCount(field);
		}

		// Token: 0x1700005A RID: 90
		public override object this[FieldDescriptor field, int index]
		{
			get
			{
				TMessage messageBeingBuilt = this.MessageBeingBuilt;
				return messageBeingBuilt[field, index];
			}
			set
			{
				this.InternalFieldAccessors[field].SetRepeated(this.ThisBuilder, index, value);
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000683C File Offset: 0x00004A3C
		public override bool HasField(FieldDescriptor field)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.HasField(field);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000685E File Offset: 0x00004A5E
		public override IBuilder CreateBuilderForField(FieldDescriptor field)
		{
			return this.InternalFieldAccessors[field].CreateBuilder();
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00006871 File Offset: 0x00004A71
		public override TBuilder ClearField(FieldDescriptor field)
		{
			this.InternalFieldAccessors[field].Clear(this.ThisBuilder);
			return this.ThisBuilder;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00006890 File Offset: 0x00004A90
		public override TBuilder MergeFrom(TMessage other)
		{
			if (other.DescriptorForType != this.InternalFieldAccessors.Descriptor)
			{
				throw new ArgumentException("Message type mismatch");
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
				if (key.MappedType == MappedType.Message && this.HasField(key))
				{
					IMessageLite messageLite = (IMessageLite)this[key];
					this[key] = messageLite.WeakCreateBuilderForType().WeakMergeFrom(messageLite).WeakMergeFrom((IMessageLite)keyValuePair.Value).WeakBuildPartial();
				}
				else
				{
					this[key] = keyValuePair.Value;
				}
			}
			this.MergeUnknownFields(other.UnknownFields);
			return this.ThisBuilder;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x000069E4 File Offset: 0x00004BE4
		public override TBuilder MergeUnknownFields(UnknownFieldSet unknownFields)
		{
			if (unknownFields != UnknownFieldSet.DefaultInstance)
			{
				TMessage messageBeingBuilt = this.MessageBeingBuilt;
				messageBeingBuilt.SetUnknownFields(UnknownFieldSet.CreateBuilder(messageBeingBuilt.UnknownFields).MergeFrom(unknownFields).Build());
			}
			return this.ThisBuilder;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00006A30 File Offset: 0x00004C30
		public override TBuilder AddRepeatedField(FieldDescriptor field, object value)
		{
			this.InternalFieldAccessors[field].AddRepeated(this.ThisBuilder, value);
			return this.ThisBuilder;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00006A50 File Offset: 0x00004C50
		public TMessage BuildParsed()
		{
			if (!this.IsInitialized)
			{
				throw new UninitializedMessageException(this.MessageBeingBuilt).AsInvalidProtocolBufferException();
			}
			return this.BuildPartial();
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00006A76 File Offset: 0x00004C76
		public override TMessage Build()
		{
			if (!this.IsInitialized)
			{
				throw new UninitializedMessageException(this.MessageBeingBuilt);
			}
			return this.BuildPartial();
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00006A98 File Offset: 0x00004C98
		// (set) Token: 0x06000253 RID: 595 RVA: 0x00006ABC File Offset: 0x00004CBC
		public override UnknownFieldSet UnknownFields
		{
			get
			{
				TMessage messageBeingBuilt = this.MessageBeingBuilt;
				return messageBeingBuilt.UnknownFields;
			}
			set
			{
				TMessage messageBeingBuilt = this.MessageBeingBuilt;
				messageBeingBuilt.SetUnknownFields(value);
			}
		}
	}
}
