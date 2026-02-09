using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.DescriptorProtos;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x0200008A RID: 138
	public sealed class MessageDescriptor : IndexedDescriptorBase<DescriptorProto, MessageOptions>
	{
		// Token: 0x06000AA6 RID: 2726 RVA: 0x0001907C File Offset: 0x0001727C
		internal MessageDescriptor(DescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int typeIndex) : base(proto, file, DescriptorBase<DescriptorProto, MessageOptions>.ComputeFullName(file, parent, proto.Name), typeIndex)
		{
			MessageDescriptor <>4__this = this;
			this.containingType = parent;
			this.nestedTypes = DescriptorUtil.ConvertAndMakeReadOnly<DescriptorProto, MessageDescriptor>(proto.NestedTypeList, (DescriptorProto type, int index) => new MessageDescriptor(type, file, <>4__this, index));
			this.enumTypes = DescriptorUtil.ConvertAndMakeReadOnly<EnumDescriptorProto, EnumDescriptor>(proto.EnumTypeList, (EnumDescriptorProto type, int index) => new EnumDescriptor(type, file, <>4__this, index));
			this.fields = DescriptorUtil.ConvertAndMakeReadOnly<FieldDescriptorProto, FieldDescriptor>(proto.FieldList, (FieldDescriptorProto field, int index) => new FieldDescriptor(field, file, <>4__this, index, false));
			this.extensions = DescriptorUtil.ConvertAndMakeReadOnly<FieldDescriptorProto, FieldDescriptor>(proto.ExtensionList, (FieldDescriptorProto field, int index) => new FieldDescriptor(field, file, <>4__this, index, true));
			file.DescriptorPool.AddSymbol(this);
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x00019170 File Offset: 0x00017370
		public MessageDescriptor ContainingType
		{
			get
			{
				return this.containingType;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00019178 File Offset: 0x00017378
		public IList<FieldDescriptor> Fields
		{
			get
			{
				return this.fields;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00019180 File Offset: 0x00017380
		public IList<FieldDescriptor> Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00019188 File Offset: 0x00017388
		public IList<MessageDescriptor> NestedTypes
		{
			get
			{
				return this.nestedTypes;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00019190 File Offset: 0x00017390
		public IList<EnumDescriptor> EnumTypes
		{
			get
			{
				return this.enumTypes;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00019198 File Offset: 0x00017398
		internal bool HasRequiredFields
		{
			get
			{
				return this.hasRequiredFields;
			}
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x000191A0 File Offset: 0x000173A0
		public bool IsExtensionNumber(int number)
		{
			foreach (DescriptorProto.Types.ExtensionRange extensionRange in base.Proto.ExtensionRangeList)
			{
				if (extensionRange.Start <= number && number < extensionRange.End)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00019204 File Offset: 0x00017404
		public FieldDescriptor FindFieldByName(string name)
		{
			return base.File.DescriptorPool.FindSymbol<FieldDescriptor>(base.FullName + "." + name);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00019227 File Offset: 0x00017427
		public FieldDescriptor FindFieldByNumber(int number)
		{
			return base.File.DescriptorPool.FindFieldByNumber(this, number);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0001923C File Offset: 0x0001743C
		public FieldDescriptor FindFieldByPropertyName(string propertyName)
		{
			foreach (FieldDescriptor fieldDescriptor in this.Fields)
			{
				if (fieldDescriptor.CSharpOptions.PropertyName == propertyName)
				{
					return fieldDescriptor;
				}
			}
			return null;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0001929C File Offset: 0x0001749C
		public T FindDescriptor<T>(string name) where T : class, IDescriptor
		{
			return base.File.DescriptorPool.FindSymbol<T>(base.FullName + "." + name);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000192C0 File Offset: 0x000174C0
		internal void CrossLink()
		{
			foreach (MessageDescriptor messageDescriptor in this.nestedTypes)
			{
				messageDescriptor.CrossLink();
			}
			foreach (FieldDescriptor fieldDescriptor in this.fields)
			{
				fieldDescriptor.CrossLink();
			}
			foreach (FieldDescriptor fieldDescriptor2 in this.extensions)
			{
				fieldDescriptor2.CrossLink();
			}
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0001938C File Offset: 0x0001758C
		internal void CheckRequiredFields()
		{
			IDictionary<MessageDescriptor, byte> alreadySeen = new Dictionary<MessageDescriptor, byte>();
			this.hasRequiredFields = this.CheckRequiredFields(alreadySeen);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x000193AC File Offset: 0x000175AC
		private bool CheckRequiredFields(IDictionary<MessageDescriptor, byte> alreadySeen)
		{
			if (alreadySeen.ContainsKey(this))
			{
				return false;
			}
			alreadySeen[this] = 0;
			if (base.Proto.ExtensionRangeCount != 0)
			{
				return true;
			}
			foreach (FieldDescriptor fieldDescriptor in this.Fields)
			{
				if (fieldDescriptor.IsRequired)
				{
					return true;
				}
				if (fieldDescriptor.MappedType == MappedType.Message && fieldDescriptor.MessageType.CheckRequiredFields(alreadySeen))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00019440 File Offset: 0x00017640
		internal override void ReplaceProto(DescriptorProto newProto)
		{
			base.ReplaceProto(newProto);
			for (int i = 0; i < this.nestedTypes.Count; i++)
			{
				this.nestedTypes[i].ReplaceProto(newProto.GetNestedType(i));
			}
			for (int j = 0; j < this.enumTypes.Count; j++)
			{
				this.enumTypes[j].ReplaceProto(newProto.GetEnumType(j));
			}
			for (int k = 0; k < this.fields.Count; k++)
			{
				this.fields[k].ReplaceProto(newProto.GetField(k));
			}
			for (int l = 0; l < this.extensions.Count; l++)
			{
				this.extensions[l].ReplaceProto(newProto.GetExtension(l));
			}
		}

		// Token: 0x0400026D RID: 621
		private readonly MessageDescriptor containingType;

		// Token: 0x0400026E RID: 622
		private readonly IList<MessageDescriptor> nestedTypes;

		// Token: 0x0400026F RID: 623
		private readonly IList<EnumDescriptor> enumTypes;

		// Token: 0x04000270 RID: 624
		private readonly IList<FieldDescriptor> fields;

		// Token: 0x04000271 RID: 625
		private readonly IList<FieldDescriptor> extensions;

		// Token: 0x04000272 RID: 626
		private bool hasRequiredFields;
	}
}
