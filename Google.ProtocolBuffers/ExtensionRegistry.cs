using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000092 RID: 146
	public sealed class ExtensionRegistry
	{
		// Token: 0x17000364 RID: 868
		[Obsolete("Please use the FindByName method instead.", true)]
		public ExtensionInfo this[string fullName]
		{
			get
			{
				foreach (IGeneratedExtensionLite generatedExtensionLite in this.extensionsByNumber.Values)
				{
					if (StringComparer.Ordinal.Equals(generatedExtensionLite.Descriptor.FullName, fullName))
					{
						return generatedExtensionLite as ExtensionInfo;
					}
				}
				return null;
			}
		}

		// Token: 0x17000365 RID: 869
		public ExtensionInfo this[MessageDescriptor containingType, int fieldNumber]
		{
			get
			{
				IGeneratedExtensionLite generatedExtensionLite;
				this.extensionsByNumber.TryGetValue(new ExtensionRegistry.ExtensionIntPair(containingType, fieldNumber), out generatedExtensionLite);
				return generatedExtensionLite as ExtensionInfo;
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00019A04 File Offset: 0x00017C04
		public ExtensionInfo FindByName(MessageDescriptor containingType, string fieldName)
		{
			return this.FindExtensionByName(containingType, fieldName) as ExtensionInfo;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00019A13 File Offset: 0x00017C13
		public void Add<TExtension>(GeneratedExtensionBase<TExtension> extension)
		{
			if (extension.Descriptor.MappedType == MappedType.Message)
			{
				this.Add(new ExtensionInfo(extension.Descriptor, extension.MessageDefaultInstance));
				return;
			}
			this.Add(new ExtensionInfo(extension.Descriptor, null));
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00019A4E File Offset: 0x00017C4E
		public void Add(FieldDescriptor type)
		{
			if (type.MappedType == MappedType.Message)
			{
				throw new ArgumentException("ExtensionRegistry.Add() must be provided a default instance when adding an embedded message extension.");
			}
			this.Add(new ExtensionInfo(type, null));
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00019A72 File Offset: 0x00017C72
		public void Add(FieldDescriptor type, IMessage defaultInstance)
		{
			if (type.MappedType != MappedType.Message)
			{
				throw new ArgumentException("ExtensionRegistry.Add() provided a default instance for a non-message extension.");
			}
			this.Add(new ExtensionInfo(type, defaultInstance));
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00019A98 File Offset: 0x00017C98
		private void Add(ExtensionInfo extension)
		{
			if (this.readOnly)
			{
				throw new InvalidOperationException("Cannot add entries to a read-only extension registry");
			}
			if (!extension.Descriptor.IsExtension)
			{
				throw new ArgumentException("ExtensionRegistry.add() was given a FieldDescriptor for a regular (non-extension) field.");
			}
			this.Add(extension);
			FieldDescriptor descriptor = extension.Descriptor;
			Dictionary<string, IGeneratedExtensionLite> dictionary;
			if (descriptor.ContainingType.Options.MessageSetWireFormat && descriptor.FieldType == FieldType.Message && descriptor.IsOptional && descriptor.ExtensionScope == descriptor.MessageType && this.extensionsByName.TryGetValue(((IGeneratedExtensionLite)extension).ContainingType, out dictionary))
			{
				dictionary[descriptor.MessageType.FullName] = extension;
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00019B39 File Offset: 0x00017D39
		private ExtensionRegistry(Dictionary<object, Dictionary<string, IGeneratedExtensionLite>> byName, Dictionary<ExtensionRegistry.ExtensionIntPair, IGeneratedExtensionLite> byNumber, bool readOnly)
		{
			this.extensionsByName = byName;
			this.extensionsByNumber = byNumber;
			this.readOnly = readOnly;
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00019B56 File Offset: 0x00017D56
		public static ExtensionRegistry CreateInstance()
		{
			return new ExtensionRegistry(new Dictionary<object, Dictionary<string, IGeneratedExtensionLite>>(), new Dictionary<ExtensionRegistry.ExtensionIntPair, IGeneratedExtensionLite>(), false);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00019B68 File Offset: 0x00017D68
		public ExtensionRegistry AsReadOnly()
		{
			return new ExtensionRegistry(this.extensionsByName, this.extensionsByNumber, true);
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00019B7C File Offset: 0x00017D7C
		public static ExtensionRegistry Empty
		{
			get
			{
				return ExtensionRegistry.empty;
			}
		}

		// Token: 0x17000367 RID: 871
		public IGeneratedExtensionLite this[IMessageLite containingType, int fieldNumber]
		{
			get
			{
				IGeneratedExtensionLite result;
				this.extensionsByNumber.TryGetValue(new ExtensionRegistry.ExtensionIntPair(containingType, fieldNumber), out result);
				return result;
			}
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00019BA7 File Offset: 0x00017DA7
		public IGeneratedExtensionLite FindByName(IMessageLite defaultInstanceOfType, string fieldName)
		{
			return this.FindExtensionByName(defaultInstanceOfType, fieldName);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00019BB4 File Offset: 0x00017DB4
		private IGeneratedExtensionLite FindExtensionByName(object forwhat, string fieldName)
		{
			IGeneratedExtensionLite result = null;
			Dictionary<string, IGeneratedExtensionLite> dictionary;
			if (this.extensionsByName.TryGetValue(forwhat, out dictionary) && dictionary.TryGetValue(fieldName, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00019BE4 File Offset: 0x00017DE4
		public void Add(IGeneratedExtensionLite extension)
		{
			if (this.readOnly)
			{
				throw new InvalidOperationException("Cannot add entries to a read-only extension registry");
			}
			this.extensionsByNumber.Add(new ExtensionRegistry.ExtensionIntPair(extension.ContainingType, extension.Number), extension);
			Dictionary<string, IGeneratedExtensionLite> dictionary;
			if (!this.extensionsByName.TryGetValue(extension.ContainingType, out dictionary))
			{
				this.extensionsByName.Add(extension.ContainingType, dictionary = new Dictionary<string, IGeneratedExtensionLite>());
			}
			dictionary[extension.Descriptor.Name] = extension;
			dictionary[extension.Descriptor.FullName] = extension;
		}

		// Token: 0x0400027E RID: 638
		private static readonly ExtensionRegistry empty = new ExtensionRegistry(new Dictionary<object, Dictionary<string, IGeneratedExtensionLite>>(), new Dictionary<ExtensionRegistry.ExtensionIntPair, IGeneratedExtensionLite>(), true);

		// Token: 0x0400027F RID: 639
		private readonly Dictionary<object, Dictionary<string, IGeneratedExtensionLite>> extensionsByName;

		// Token: 0x04000280 RID: 640
		private readonly Dictionary<ExtensionRegistry.ExtensionIntPair, IGeneratedExtensionLite> extensionsByNumber;

		// Token: 0x04000281 RID: 641
		private readonly bool readOnly;

		// Token: 0x02000093 RID: 147
		internal struct ExtensionIntPair : IEquatable<ExtensionRegistry.ExtensionIntPair>
		{
			// Token: 0x06000AEB RID: 2795 RVA: 0x00019C89 File Offset: 0x00017E89
			internal ExtensionIntPair(object msgType, int number)
			{
				this.msgType = msgType;
				this.number = number;
			}

			// Token: 0x06000AEC RID: 2796 RVA: 0x00019C99 File Offset: 0x00017E99
			public override int GetHashCode()
			{
				return this.msgType.GetHashCode() * 65535 + this.number;
			}

			// Token: 0x06000AED RID: 2797 RVA: 0x00019CB3 File Offset: 0x00017EB3
			public override bool Equals(object obj)
			{
				return obj is ExtensionRegistry.ExtensionIntPair && this.Equals((ExtensionRegistry.ExtensionIntPair)obj);
			}

			// Token: 0x06000AEE RID: 2798 RVA: 0x00019CCB File Offset: 0x00017ECB
			public bool Equals(ExtensionRegistry.ExtensionIntPair other)
			{
				return this.msgType.Equals(other.msgType) && this.number == other.number;
			}

			// Token: 0x04000282 RID: 642
			private readonly object msgType;

			// Token: 0x04000283 RID: 643
			private readonly int number;
		}
	}
}
