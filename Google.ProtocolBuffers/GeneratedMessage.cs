using System;
using System.Collections;
using System.Collections.Generic;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000020 RID: 32
	[Serializable]
	public abstract class GeneratedMessage<TMessage, TBuilder> : AbstractMessage<TMessage, TBuilder> where TMessage : GeneratedMessage<TMessage, TBuilder> where TBuilder : GeneratedBuilder<TMessage, TBuilder>, new()
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000209 RID: 521
		protected abstract TMessage ThisMessage { get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00005B11 File Offset: 0x00003D11
		internal FieldAccessorTable<TMessage, TBuilder> FieldAccessorsFromBuilder
		{
			get
			{
				return this.InternalFieldAccessors;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600020B RID: 523
		protected abstract FieldAccessorTable<TMessage, TBuilder> InternalFieldAccessors { get; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00005B19 File Offset: 0x00003D19
		public override MessageDescriptor DescriptorForType
		{
			get
			{
				return this.InternalFieldAccessors.Descriptor;
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00005B28 File Offset: 0x00003D28
		internal IDictionary<FieldDescriptor, object> GetMutableFieldMap()
		{
			SortedList<FieldDescriptor, object> sortedList = new SortedList<FieldDescriptor, object>();
			MessageDescriptor descriptorForType = this.DescriptorForType;
			foreach (FieldDescriptor fieldDescriptor in descriptorForType.Fields)
			{
				IFieldAccessor<TMessage, TBuilder> fieldAccessor = this.InternalFieldAccessors[fieldDescriptor];
				if (fieldDescriptor.IsRepeated)
				{
					if (fieldAccessor.GetRepeatedCount(this.ThisMessage) != 0)
					{
						sortedList[fieldDescriptor] = fieldAccessor.GetValue(this.ThisMessage);
					}
				}
				else if (this.HasField(fieldDescriptor))
				{
					sortedList[fieldDescriptor] = fieldAccessor.GetValue(this.ThisMessage);
				}
			}
			return sortedList;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00005BD8 File Offset: 0x00003DD8
		public override bool IsInitialized
		{
			get
			{
				foreach (FieldDescriptor fieldDescriptor in this.DescriptorForType.Fields)
				{
					if (fieldDescriptor.IsRequired && !this.HasField(fieldDescriptor))
					{
						return false;
					}
					if (fieldDescriptor.MappedType == MappedType.Message)
					{
						if (fieldDescriptor.IsRepeated)
						{
							using (IEnumerator enumerator2 = ((IEnumerable)this[fieldDescriptor]).GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj = enumerator2.Current;
									IMessageLite messageLite = (IMessageLite)obj;
									if (!messageLite.IsInitialized)
									{
										return false;
									}
								}
								continue;
							}
						}
						if (this.HasField(fieldDescriptor) && !((IMessageLite)this[fieldDescriptor]).IsInitialized)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00005CD0 File Offset: 0x00003ED0
		public override IDictionary<FieldDescriptor, object> AllFields
		{
			get
			{
				return Dictionaries.AsReadOnly<FieldDescriptor, object>(this.GetMutableFieldMap());
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00005CDD File Offset: 0x00003EDD
		public override bool HasField(FieldDescriptor field)
		{
			return this.InternalFieldAccessors[field].Has(this.ThisMessage);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00005CF6 File Offset: 0x00003EF6
		public override int GetRepeatedFieldCount(FieldDescriptor field)
		{
			return this.InternalFieldAccessors[field].GetRepeatedCount(this.ThisMessage);
		}

		// Token: 0x17000048 RID: 72
		public override object this[FieldDescriptor field, int index]
		{
			get
			{
				return this.InternalFieldAccessors[field].GetRepeatedValue(this.ThisMessage, index);
			}
		}

		// Token: 0x17000049 RID: 73
		public override object this[FieldDescriptor field]
		{
			get
			{
				return this.InternalFieldAccessors[field].GetValue(this.ThisMessage);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00005D42 File Offset: 0x00003F42
		public override UnknownFieldSet UnknownFields
		{
			get
			{
				return this.unknownFields;
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00005D4A File Offset: 0x00003F4A
		internal void SetUnknownFields(UnknownFieldSet fieldSet)
		{
			this.unknownFields = fieldSet;
		}

		// Token: 0x0400001D RID: 29
		private UnknownFieldSet unknownFields = UnknownFieldSet.DefaultInstance;
	}
}
