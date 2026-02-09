using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000024 RID: 36
	[Serializable]
	public abstract class ExtendableBuilderLite<TMessage, TBuilder> : GeneratedBuilderLite<TMessage, TBuilder> where TMessage : ExtendableMessageLite<TMessage, TBuilder> where TBuilder : GeneratedBuilderLite<TMessage, TBuilder>
	{
		// Token: 0x06000232 RID: 562 RVA: 0x0000614C File Offset: 0x0000434C
		public bool HasExtension<TExtension>(GeneratedExtensionLite<TMessage, TExtension> extension)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.HasExtension<TExtension>(extension);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00006170 File Offset: 0x00004370
		public int GetExtensionCount<TExtension>(GeneratedExtensionLite<TMessage, IList<TExtension>> extension)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.GetExtensionCount<TExtension>(extension);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00006194 File Offset: 0x00004394
		public TExtension GetExtension<TExtension>(GeneratedExtensionLite<TMessage, TExtension> extension)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.GetExtension<TExtension>(extension);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000061B8 File Offset: 0x000043B8
		public TExtension GetExtension<TExtension>(GeneratedExtensionLite<TMessage, IList<TExtension>> extension, int index)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.GetExtension<TExtension>(extension, index);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000061DC File Offset: 0x000043DC
		public TBuilder SetExtension<TExtension>(GeneratedExtensionLite<TMessage, TExtension> extension, TExtension value)
		{
			ExtendableMessageLite<TMessage, TBuilder> extendableMessageLite = this.MessageBeingBuilt;
			extendableMessageLite.VerifyExtensionContainingType<TExtension>(extension);
			extendableMessageLite.Extensions[extension.Descriptor] = extension.ToReflectionType(value);
			return this.ThisBuilder;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00006220 File Offset: 0x00004420
		public TBuilder SetExtension<TExtension>(GeneratedExtensionLite<TMessage, IList<TExtension>> extension, int index, TExtension value)
		{
			ExtendableMessageLite<TMessage, TBuilder> extendableMessageLite = this.MessageBeingBuilt;
			extendableMessageLite.VerifyExtensionContainingType<IList<TExtension>>(extension);
			extendableMessageLite.Extensions[extension.Descriptor, index] = extension.SingularToReflectionType(value);
			return this.ThisBuilder;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00006264 File Offset: 0x00004464
		public TBuilder AddExtension<TExtension>(GeneratedExtensionLite<TMessage, IList<TExtension>> extension, TExtension value)
		{
			ExtendableMessageLite<TMessage, TBuilder> extendableMessageLite = this.MessageBeingBuilt;
			extendableMessageLite.VerifyExtensionContainingType<IList<TExtension>>(extension);
			extendableMessageLite.Extensions.AddRepeatedField(extension.Descriptor, extension.SingularToReflectionType(value));
			return this.ThisBuilder;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000062A8 File Offset: 0x000044A8
		public TBuilder ClearExtension<TExtension>(GeneratedExtensionLite<TMessage, TExtension> extension)
		{
			ExtendableMessageLite<TMessage, TBuilder> extendableMessageLite = this.MessageBeingBuilt;
			extendableMessageLite.VerifyExtensionContainingType<TExtension>(extension);
			extendableMessageLite.Extensions.ClearField(extension.Descriptor);
			return this.ThisBuilder;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x000062E0 File Offset: 0x000044E0
		[CLSCompliant(false)]
		protected override bool ParseUnknownField(ICodedInputStream input, ExtensionRegistry extensionRegistry, uint tag, string fieldName)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			FieldSet extensions = messageBeingBuilt.Extensions;
			WireFormat.WireType tagWireType = WireFormat.GetTagWireType(tag);
			int tagFieldNumber = WireFormat.GetTagFieldNumber(tag);
			IGeneratedExtensionLite generatedExtensionLite = extensionRegistry[this.DefaultInstanceForType, tagFieldNumber];
			if (generatedExtensionLite == null)
			{
				return input.SkipField();
			}
			IFieldDescriptorLite descriptor = generatedExtensionLite.Descriptor;
			if (descriptor == null)
			{
				return input.SkipField();
			}
			WireFormat.WireType wireType = descriptor.IsPacked ? WireFormat.WireType.LengthDelimited : WireFormat.GetWireType(descriptor.FieldType);
			if (tagWireType != wireType)
			{
				wireType = WireFormat.GetWireType(descriptor.FieldType);
				if (tagWireType != wireType && (!descriptor.IsRepeated || tagWireType != WireFormat.WireType.LengthDelimited || (wireType != WireFormat.WireType.Varint && wireType != WireFormat.WireType.Fixed32 && wireType != WireFormat.WireType.Fixed64)))
				{
					return input.SkipField();
				}
			}
			if (!descriptor.IsRepeated && tagWireType != WireFormat.GetWireType(descriptor.FieldType))
			{
				return input.SkipField();
			}
			FieldType fieldType = descriptor.FieldType;
			switch (fieldType)
			{
			case FieldType.Group:
			case FieldType.Message:
			{
				if (descriptor.IsRepeated)
				{
					List<IMessageLite> list = new List<IMessageLite>();
					if (descriptor.FieldType == FieldType.Group)
					{
						input.ReadGroupArray<IMessageLite>(tag, fieldName, list, generatedExtensionLite.MessageDefaultInstance, extensionRegistry);
					}
					else
					{
						input.ReadMessageArray<IMessageLite>(tag, fieldName, list, generatedExtensionLite.MessageDefaultInstance, extensionRegistry);
					}
					foreach (IMessageLite value in list)
					{
						extensions.AddRepeatedField(descriptor, value);
					}
					return true;
				}
				IMessageLite messageLite = extensions[generatedExtensionLite.Descriptor] as IMessageLite;
				IBuilderLite builderLite = (messageLite ?? generatedExtensionLite.MessageDefaultInstance).WeakToBuilder();
				if (descriptor.FieldType == FieldType.Group)
				{
					input.ReadGroup(descriptor.FieldNumber, builderLite, extensionRegistry);
				}
				else
				{
					input.ReadMessage(builderLite, extensionRegistry);
				}
				extensions[descriptor] = builderLite.WeakBuild();
				break;
			}
			default:
				if (fieldType == FieldType.Enum)
				{
					if (!descriptor.IsRepeated)
					{
						IEnumLite value2 = null;
						object obj;
						if (input.ReadEnum(ref value2, out obj, descriptor.EnumType))
						{
							extensions[descriptor] = value2;
							break;
						}
						break;
					}
					else
					{
						List<IEnumLite> list2 = new List<IEnumLite>();
						ICollection<object> collection;
						input.ReadEnumArray(tag, fieldName, list2, out collection, descriptor.EnumType);
						using (List<IEnumLite>.Enumerator enumerator2 = list2.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								IEnumLite value3 = enumerator2.Current;
								extensions.AddRepeatedField(descriptor, value3);
							}
							break;
						}
					}
				}
				if (!descriptor.IsRepeated)
				{
					object value4 = null;
					if (input.ReadPrimitiveField(descriptor.FieldType, ref value4))
					{
						extensions[descriptor] = value4;
					}
				}
				else
				{
					List<object> list3 = new List<object>();
					input.ReadPrimitiveArray(descriptor.FieldType, tag, fieldName, list3);
					foreach (object value5 in list3)
					{
						extensions.AddRepeatedField(descriptor, value5);
					}
				}
				break;
			}
			return true;
		}

		// Token: 0x17000053 RID: 83
		public object this[IFieldDescriptorLite field, int index]
		{
			set
			{
				if (field.IsExtension)
				{
					ExtendableMessageLite<TMessage, TBuilder> extendableMessageLite = this.MessageBeingBuilt;
					extendableMessageLite.Extensions[field, index] = value;
					return;
				}
				throw new NotSupportedException("Not supported in the lite runtime.");
			}
		}

		// Token: 0x17000054 RID: 84
		public object this[IFieldDescriptorLite field]
		{
			set
			{
				if (field.IsExtension)
				{
					ExtendableMessageLite<TMessage, TBuilder> extendableMessageLite = this.MessageBeingBuilt;
					extendableMessageLite.Extensions[field] = value;
					return;
				}
				throw new NotSupportedException("Not supported in the lite runtime.");
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00006658 File Offset: 0x00004858
		public TBuilder ClearField(IFieldDescriptorLite field)
		{
			if (field.IsExtension)
			{
				ExtendableMessageLite<TMessage, TBuilder> extendableMessageLite = this.MessageBeingBuilt;
				extendableMessageLite.Extensions.ClearField(field);
				return this.ThisBuilder;
			}
			throw new NotSupportedException("Not supported in the lite runtime.");
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00006698 File Offset: 0x00004898
		public TBuilder AddRepeatedField(IFieldDescriptorLite field, object value)
		{
			if (field.IsExtension)
			{
				ExtendableMessageLite<TMessage, TBuilder> extendableMessageLite = this.MessageBeingBuilt;
				extendableMessageLite.Extensions.AddRepeatedField(field, value);
				return this.ThisBuilder;
			}
			throw new NotSupportedException("Not supported in the lite runtime.");
		}

		// Token: 0x0600023F RID: 575 RVA: 0x000066D8 File Offset: 0x000048D8
		protected void MergeExtensionFields(ExtendableMessageLite<TMessage, TBuilder> other)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			messageBeingBuilt.Extensions.MergeFrom(other.Extensions);
		}
	}
}
