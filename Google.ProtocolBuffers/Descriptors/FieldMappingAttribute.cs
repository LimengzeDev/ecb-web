using System;
using System.Collections.Generic;
using System.Reflection;
using Google.ProtocolBuffers.Collections;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000085 RID: 133
	[CLSCompliant(false)]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class FieldMappingAttribute : Attribute
	{
		// Token: 0x06000A7D RID: 2685 RVA: 0x000186F8 File Offset: 0x000168F8
		public FieldMappingAttribute(MappedType mappedType, WireFormat.WireType wireType)
		{
			this.MappedType = mappedType;
			this.WireType = wireType;
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x0001870E File Offset: 0x0001690E
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x00018716 File Offset: 0x00016916
		public MappedType MappedType { get; private set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x0001871F File Offset: 0x0001691F
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x00018727 File Offset: 0x00016927
		public WireFormat.WireType WireType { get; private set; }

		// Token: 0x06000A82 RID: 2690 RVA: 0x00018730 File Offset: 0x00016930
		private static IDictionary<FieldType, FieldMappingAttribute> MapFieldTypes()
		{
			Dictionary<FieldType, FieldMappingAttribute> dictionary = new Dictionary<FieldType, FieldMappingAttribute>();
			foreach (FieldInfo fieldInfo in typeof(FieldType).GetFields(BindingFlags.Static | BindingFlags.Public))
			{
				FieldType key = (FieldType)fieldInfo.GetValue(null);
				FieldMappingAttribute value = (FieldMappingAttribute)fieldInfo.GetCustomAttributes(typeof(FieldMappingAttribute), false)[0];
				dictionary[key] = value;
			}
			return Dictionaries.AsReadOnly<FieldType, FieldMappingAttribute>(dictionary);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x000187A3 File Offset: 0x000169A3
		internal static MappedType MappedTypeFromFieldType(FieldType type)
		{
			return FieldMappingAttribute.FieldTypeToMappedTypeMap[type].MappedType;
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x000187B5 File Offset: 0x000169B5
		internal static WireFormat.WireType WireTypeFromFieldType(FieldType type, bool packed)
		{
			if (!packed)
			{
				return FieldMappingAttribute.FieldTypeToMappedTypeMap[type].WireType;
			}
			return WireFormat.WireType.LengthDelimited;
		}

		// Token: 0x04000241 RID: 577
		private static readonly IDictionary<FieldType, FieldMappingAttribute> FieldTypeToMappedTypeMap = FieldMappingAttribute.MapFieldTypes();
	}
}
