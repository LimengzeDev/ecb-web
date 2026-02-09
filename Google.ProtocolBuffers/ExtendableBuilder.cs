using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public abstract class ExtendableBuilder<TMessage, TBuilder> : GeneratedBuilder<TMessage, TBuilder> where TMessage : ExtendableMessage<TMessage, TBuilder> where TBuilder : GeneratedBuilder<TMessage, TBuilder>, new()
	{
		// Token: 0x06000256 RID: 598 RVA: 0x00006AF0 File Offset: 0x00004CF0
		public bool HasExtension<TExtension>(GeneratedExtensionBase<TExtension> extension)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.HasExtension<TExtension>(extension);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00006B14 File Offset: 0x00004D14
		public int GetExtensionCount<TExtension>(GeneratedExtensionBase<IList<TExtension>> extension)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.GetExtensionCount<TExtension>(extension);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00006B38 File Offset: 0x00004D38
		public TExtension GetExtension<TExtension>(GeneratedExtensionBase<TExtension> extension)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.GetExtension<TExtension>(extension);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00006B5C File Offset: 0x00004D5C
		public TExtension GetExtension<TExtension>(GeneratedExtensionBase<IList<TExtension>> extension, int index)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			return messageBeingBuilt.GetExtension<TExtension>(extension, index);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00006B80 File Offset: 0x00004D80
		public TBuilder SetExtension<TExtension>(GeneratedExtensionBase<TExtension> extension, TExtension value)
		{
			ExtendableMessage<TMessage, TBuilder> extendableMessage = this.MessageBeingBuilt;
			extendableMessage.VerifyExtensionContainingType<TExtension>(extension);
			extendableMessage.Extensions[extension.Descriptor] = extension.ToReflectionType(value);
			return this.ThisBuilder;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00006BC4 File Offset: 0x00004DC4
		public TBuilder SetExtension<TExtension>(GeneratedExtensionBase<IList<TExtension>> extension, int index, TExtension value)
		{
			ExtendableMessage<TMessage, TBuilder> extendableMessage = this.MessageBeingBuilt;
			extendableMessage.VerifyExtensionContainingType<IList<TExtension>>(extension);
			extendableMessage.Extensions[extension.Descriptor, index] = extension.SingularToReflectionType(value);
			return this.ThisBuilder;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00006C08 File Offset: 0x00004E08
		public TBuilder AddExtension<TExtension>(GeneratedExtensionBase<IList<TExtension>> extension, TExtension value)
		{
			ExtendableMessage<TMessage, TBuilder> extendableMessage = this.MessageBeingBuilt;
			extendableMessage.VerifyExtensionContainingType<IList<TExtension>>(extension);
			extendableMessage.Extensions.AddRepeatedField(extension.Descriptor, extension.SingularToReflectionType(value));
			return this.ThisBuilder;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00006C4C File Offset: 0x00004E4C
		public TBuilder ClearExtension<TExtension>(GeneratedExtensionBase<TExtension> extension)
		{
			ExtendableMessage<TMessage, TBuilder> extendableMessage = this.MessageBeingBuilt;
			extendableMessage.VerifyExtensionContainingType<TExtension>(extension);
			extendableMessage.Extensions.ClearField(extension.Descriptor);
			return this.ThisBuilder;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00006C83 File Offset: 0x00004E83
		[CLSCompliant(false)]
		protected override bool ParseUnknownField(ICodedInputStream input, UnknownFieldSet.Builder unknownFields, ExtensionRegistry extensionRegistry, uint tag, string fieldName)
		{
			return unknownFields.MergeFieldFrom(input, extensionRegistry, this, tag, fieldName);
		}

		// Token: 0x1700005C RID: 92
		public override object this[FieldDescriptor field, int index]
		{
			set
			{
				if (field.IsExtension)
				{
					ExtendableMessage<TMessage, TBuilder> extendableMessage = this.MessageBeingBuilt;
					extendableMessage.VerifyContainingType(field);
					extendableMessage.Extensions[field, index] = value;
					return;
				}
				base[field, index] = value;
			}
		}

		// Token: 0x1700005D RID: 93
		public override object this[FieldDescriptor field]
		{
			set
			{
				if (field.IsExtension)
				{
					ExtendableMessage<TMessage, TBuilder> extendableMessage = this.MessageBeingBuilt;
					extendableMessage.VerifyContainingType(field);
					extendableMessage.Extensions[field] = value;
					return;
				}
				base[field] = value;
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00006D14 File Offset: 0x00004F14
		public override TBuilder ClearField(FieldDescriptor field)
		{
			if (field.IsExtension)
			{
				ExtendableMessage<TMessage, TBuilder> extendableMessage = this.MessageBeingBuilt;
				extendableMessage.VerifyContainingType(field);
				extendableMessage.Extensions.ClearField(field);
				return this.ThisBuilder;
			}
			return base.ClearField(field);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00006D58 File Offset: 0x00004F58
		public override TBuilder AddRepeatedField(FieldDescriptor field, object value)
		{
			if (field.IsExtension)
			{
				ExtendableMessage<TMessage, TBuilder> extendableMessage = this.MessageBeingBuilt;
				extendableMessage.VerifyContainingType(field);
				extendableMessage.Extensions.AddRepeatedField(field, value);
				return this.ThisBuilder;
			}
			return base.AddRepeatedField(field, value);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00006D9C File Offset: 0x00004F9C
		protected void MergeExtensionFields(ExtendableMessage<TMessage, TBuilder> other)
		{
			TMessage messageBeingBuilt = this.MessageBeingBuilt;
			messageBeingBuilt.Extensions.MergeFrom(other.Extensions);
		}
	}
}
