using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.DescriptorProtos;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000080 RID: 128
	public sealed class EnumDescriptor : IndexedDescriptorBase<EnumDescriptorProto, EnumOptions>, IEnumLiteMap<EnumValueDescriptor>, IEnumLiteMap
	{
		// Token: 0x06000A48 RID: 2632 RVA: 0x00017A5C File Offset: 0x00015C5C
		internal EnumDescriptor(EnumDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index) : base(proto, file, DescriptorBase<EnumDescriptorProto, EnumOptions>.ComputeFullName(file, parent, proto.Name), index)
		{
			EnumDescriptor <>4__this = this;
			this.containingType = parent;
			if (proto.ValueCount == 0)
			{
				throw new DescriptorValidationException(this, "Enums must contain at least one value.");
			}
			this.values = DescriptorUtil.ConvertAndMakeReadOnly<EnumValueDescriptorProto, EnumValueDescriptor>(proto.ValueList, (EnumValueDescriptorProto value, int i) => new EnumValueDescriptor(value, file, <>4__this, i));
			base.File.DescriptorPool.AddSymbol(this);
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00017AEE File Offset: 0x00015CEE
		public MessageDescriptor ContainingType
		{
			get
			{
				return this.containingType;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00017AF6 File Offset: 0x00015CF6
		public IList<EnumValueDescriptor> Values
		{
			get
			{
				return this.values;
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00017AFE File Offset: 0x00015CFE
		public bool IsValidValue(IEnumLite value)
		{
			return value is EnumValueDescriptor && ((EnumValueDescriptor)value).EnumDescriptor == this;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00017B18 File Offset: 0x00015D18
		public EnumValueDescriptor FindValueByNumber(int number)
		{
			return base.File.DescriptorPool.FindEnumValueByNumber(this, number);
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00017B2C File Offset: 0x00015D2C
		IEnumLite IEnumLiteMap.FindValueByNumber(int number)
		{
			return this.FindValueByNumber(number);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00017B35 File Offset: 0x00015D35
		IEnumLite IEnumLiteMap.FindValueByName(string name)
		{
			return this.FindValueByName(name);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00017B3E File Offset: 0x00015D3E
		public EnumValueDescriptor FindValueByName(string name)
		{
			return base.File.DescriptorPool.FindSymbol<EnumValueDescriptor>(base.FullName + "." + name);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00017B64 File Offset: 0x00015D64
		internal override void ReplaceProto(EnumDescriptorProto newProto)
		{
			base.ReplaceProto(newProto);
			for (int i = 0; i < this.values.Count; i++)
			{
				this.values[i].ReplaceProto(newProto.GetValue(i));
			}
		}

		// Token: 0x04000234 RID: 564
		private readonly MessageDescriptor containingType;

		// Token: 0x04000235 RID: 565
		private readonly IList<EnumValueDescriptor> values;
	}
}
