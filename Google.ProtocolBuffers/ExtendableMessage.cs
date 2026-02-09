using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public abstract class ExtendableMessage<TMessage, TBuilder> : GeneratedMessage<TMessage, TBuilder> where TMessage : GeneratedMessage<TMessage, TBuilder> where TBuilder : GeneratedBuilder<TMessage, TBuilder>, new()
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00005D79 File Offset: 0x00003F79
		internal FieldSet Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00005D81 File Offset: 0x00003F81
		public bool HasExtension<TExtension>(GeneratedExtensionBase<TExtension> extension)
		{
			return this.extensions.HasField(extension.Descriptor);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00005D94 File Offset: 0x00003F94
		public int GetExtensionCount<TExtension>(GeneratedExtensionBase<IList<TExtension>> extension)
		{
			return this.extensions.GetRepeatedFieldCount(extension.Descriptor);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00005DA8 File Offset: 0x00003FA8
		public TExtension GetExtension<TExtension>(GeneratedExtensionBase<TExtension> extension)
		{
			object obj = this.extensions[extension.Descriptor];
			if (obj == null)
			{
				return (TExtension)((object)extension.MessageDefaultInstance);
			}
			return (TExtension)((object)extension.FromReflectionType(obj));
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00005DE2 File Offset: 0x00003FE2
		public TExtension GetExtension<TExtension>(GeneratedExtensionBase<IList<TExtension>> extension, int index)
		{
			return (TExtension)((object)extension.SingularFromReflectionType(this.extensions[extension.Descriptor, index]));
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00005E01 File Offset: 0x00004001
		protected bool ExtensionsAreInitialized
		{
			get
			{
				return this.extensions.IsInitialized;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00005E0E File Offset: 0x0000400E
		public override bool IsInitialized
		{
			get
			{
				return base.IsInitialized && this.ExtensionsAreInitialized;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00005E20 File Offset: 0x00004020
		public override IDictionary<FieldDescriptor, object> AllFields
		{
			get
			{
				IDictionary<FieldDescriptor, object> mutableFieldMap = base.GetMutableFieldMap();
				foreach (KeyValuePair<IFieldDescriptorLite, object> keyValuePair in this.extensions.AllFields)
				{
					mutableFieldMap[(FieldDescriptor)keyValuePair.Key] = keyValuePair.Value;
				}
				return Dictionaries.AsReadOnly<FieldDescriptor, object>(mutableFieldMap);
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00005E94 File Offset: 0x00004094
		public override bool HasField(FieldDescriptor field)
		{
			if (field.IsExtension)
			{
				this.VerifyContainingType(field);
				return this.extensions.HasField(field);
			}
			return base.HasField(field);
		}

		// Token: 0x1700004F RID: 79
		public override object this[FieldDescriptor field]
		{
			get
			{
				if (!field.IsExtension)
				{
					return base[field];
				}
				this.VerifyContainingType(field);
				object obj = this.extensions[field];
				if (obj == null)
				{
					return DynamicMessage.GetDefaultInstance(field.MessageType);
				}
				return obj;
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00005EFD File Offset: 0x000040FD
		public override int GetRepeatedFieldCount(FieldDescriptor field)
		{
			if (field.IsExtension)
			{
				this.VerifyContainingType(field);
				return this.extensions.GetRepeatedFieldCount(field);
			}
			return base.GetRepeatedFieldCount(field);
		}

		// Token: 0x17000050 RID: 80
		public override object this[FieldDescriptor field, int index]
		{
			get
			{
				if (field.IsExtension)
				{
					this.VerifyContainingType(field);
					return this.extensions[field, index];
				}
				return base[field, index];
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00005F49 File Offset: 0x00004149
		internal void VerifyContainingType(FieldDescriptor field)
		{
			if (field.ContainingType != this.DescriptorForType)
			{
				throw new ArgumentException("FieldDescriptor does not match message type.");
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00005F64 File Offset: 0x00004164
		protected ExtendableMessage<TMessage, TBuilder>.ExtensionWriter CreateExtensionWriter(ExtendableMessage<TMessage, TBuilder> message)
		{
			return new ExtendableMessage<TMessage, TBuilder>.ExtensionWriter(message);
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00005F6C File Offset: 0x0000416C
		protected int ExtensionsSerializedSize
		{
			get
			{
				return this.extensions.SerializedSize;
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00005F7C File Offset: 0x0000417C
		internal void VerifyExtensionContainingType<TExtension>(GeneratedExtensionBase<TExtension> extension)
		{
			if (extension.Descriptor.ContainingType != this.DescriptorForType)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Extension is for type \"",
					extension.Descriptor.ContainingType.FullName,
					"\" which does not match message type \"",
					this.DescriptorForType.FullName,
					"\"."
				}));
			}
		}

		// Token: 0x0400001E RID: 30
		private readonly FieldSet extensions = FieldSet.CreateInstance();

		// Token: 0x02000022 RID: 34
		protected class ExtensionWriter
		{
			// Token: 0x06000228 RID: 552 RVA: 0x00005FE8 File Offset: 0x000041E8
			internal ExtensionWriter(ExtendableMessage<TMessage, TBuilder> message)
			{
				this.extensions = message.extensions;
				this.iterator = message.extensions.GetEnumerator();
				if (this.iterator.MoveNext())
				{
					this.next = new KeyValuePair<IFieldDescriptorLite, object>?(this.iterator.Current);
				}
			}

			// Token: 0x06000229 RID: 553 RVA: 0x00006048 File Offset: 0x00004248
			public void WriteUntil(int end, ICodedOutputStream output)
			{
				while (this.next != null && this.next.Value.Key.FieldNumber < end)
				{
					this.extensions.WriteField(this.next.Value.Key, this.next.Value.Value, output);
					if (this.iterator.MoveNext())
					{
						this.next = new KeyValuePair<IFieldDescriptorLite, object>?(this.iterator.Current);
					}
					else
					{
						this.next = null;
					}
				}
			}

			// Token: 0x0400001F RID: 31
			private readonly IEnumerator<KeyValuePair<IFieldDescriptorLite, object>> iterator;

			// Token: 0x04000020 RID: 32
			private readonly FieldSet extensions;

			// Token: 0x04000021 RID: 33
			private KeyValuePair<IFieldDescriptorLite, object>? next = null;
		}
	}
}
