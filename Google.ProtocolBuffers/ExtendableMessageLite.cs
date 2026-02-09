using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Google.ProtocolBuffers.Collections;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200001E RID: 30
	[Serializable]
	public abstract class ExtendableMessageLite<TMessage, TBuilder> : GeneratedMessageLite<TMessage, TBuilder> where TMessage : GeneratedMessageLite<TMessage, TBuilder> where TBuilder : GeneratedBuilderLite<TMessage, TBuilder>
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001FA RID: 506 RVA: 0x000057D7 File Offset: 0x000039D7
		internal FieldSet Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000057E0 File Offset: 0x000039E0
		public override bool Equals(object obj)
		{
			ExtendableMessageLite<TMessage, TBuilder> extendableMessageLite = obj as ExtendableMessageLite<TMessage, TBuilder>;
			return !object.ReferenceEquals(null, extendableMessageLite) && Dictionaries.Equals<IFieldDescriptorLite, object>(this.extensions.AllFields, extendableMessageLite.extensions.AllFields);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000581A File Offset: 0x00003A1A
		public override int GetHashCode()
		{
			return Dictionaries.GetHashCode<IFieldDescriptorLite, object>(this.extensions.AllFields);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000582C File Offset: 0x00003A2C
		public override void PrintTo(TextWriter writer)
		{
			foreach (KeyValuePair<IFieldDescriptorLite, object> keyValuePair in this.extensions.AllFields)
			{
				string name = string.Format("[{0}]", keyValuePair.Key.FullName);
				if (keyValuePair.Key.IsRepeated)
				{
					using (IEnumerator enumerator2 = ((IEnumerable)keyValuePair.Value).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object value = enumerator2.Current;
							GeneratedMessageLite<TMessage, TBuilder>.PrintField(name, true, value, writer);
						}
						continue;
					}
				}
				GeneratedMessageLite<TMessage, TBuilder>.PrintField(name, true, keyValuePair.Value, writer);
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00005904 File Offset: 0x00003B04
		public bool HasExtension<TExtension>(GeneratedExtensionLite<TMessage, TExtension> extension)
		{
			this.VerifyExtensionContainingType<TExtension>(extension);
			return this.extensions.HasField(extension.Descriptor);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000591E File Offset: 0x00003B1E
		public int GetExtensionCount<TExtension>(GeneratedExtensionLite<TMessage, IList<TExtension>> extension)
		{
			this.VerifyExtensionContainingType<IList<TExtension>>(extension);
			return this.extensions.GetRepeatedFieldCount(extension.Descriptor);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00005938 File Offset: 0x00003B38
		public TExtension GetExtension<TExtension>(GeneratedExtensionLite<TMessage, TExtension> extension)
		{
			this.VerifyExtensionContainingType<TExtension>(extension);
			object obj = this.extensions[extension.Descriptor];
			if (obj == null)
			{
				return extension.DefaultValue;
			}
			return (TExtension)((object)extension.FromReflectionType(obj));
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00005974 File Offset: 0x00003B74
		public TExtension GetExtension<TExtension>(GeneratedExtensionLite<TMessage, IList<TExtension>> extension, int index)
		{
			this.VerifyExtensionContainingType<IList<TExtension>>(extension);
			return (TExtension)((object)extension.SingularFromReflectionType(this.extensions[extension.Descriptor, index]));
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000599A File Offset: 0x00003B9A
		protected bool ExtensionsAreInitialized
		{
			get
			{
				return this.extensions.IsInitialized;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000203 RID: 515 RVA: 0x000059A7 File Offset: 0x00003BA7
		public override bool IsInitialized
		{
			get
			{
				return this.ExtensionsAreInitialized;
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000059AF File Offset: 0x00003BAF
		protected ExtendableMessageLite<TMessage, TBuilder>.ExtensionWriter CreateExtensionWriter(ExtendableMessageLite<TMessage, TBuilder> message)
		{
			return new ExtendableMessageLite<TMessage, TBuilder>.ExtensionWriter(message);
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000205 RID: 517 RVA: 0x000059B7 File Offset: 0x00003BB7
		protected int ExtensionsSerializedSize
		{
			get
			{
				return this.extensions.SerializedSize;
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x000059C4 File Offset: 0x00003BC4
		internal void VerifyExtensionContainingType<TExtension>(GeneratedExtensionLite<TMessage, TExtension> extension)
		{
			if (!object.ReferenceEquals(extension.ContainingTypeDefaultInstance, this.DefaultInstanceForType))
			{
				throw new ArgumentException(string.Format("Extension is for type \"{0}\" which does not match message type \"{1}\".", extension.ContainingTypeDefaultInstance, this.DefaultInstanceForType));
			}
		}

		// Token: 0x04000019 RID: 25
		private readonly FieldSet extensions = FieldSet.CreateInstance();

		// Token: 0x0200001F RID: 31
		protected class ExtensionWriter
		{
			// Token: 0x06000207 RID: 519 RVA: 0x00005A14 File Offset: 0x00003C14
			internal ExtensionWriter(ExtendableMessageLite<TMessage, TBuilder> message)
			{
				this.extensions = message.extensions;
				this.iterator = message.extensions.GetEnumerator();
				if (this.iterator.MoveNext())
				{
					this.next = new KeyValuePair<IFieldDescriptorLite, object>?(this.iterator.Current);
				}
			}

			// Token: 0x06000208 RID: 520 RVA: 0x00005A74 File Offset: 0x00003C74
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

			// Token: 0x0400001A RID: 26
			private readonly IEnumerator<KeyValuePair<IFieldDescriptorLite, object>> iterator;

			// Token: 0x0400001B RID: 27
			private readonly FieldSet extensions;

			// Token: 0x0400001C RID: 28
			private KeyValuePair<IFieldDescriptorLite, object>? next = null;
		}
	}
}
