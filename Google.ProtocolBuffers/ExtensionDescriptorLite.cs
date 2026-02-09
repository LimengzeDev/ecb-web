using System;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200009E RID: 158
	public class ExtensionDescriptorLite : IFieldDescriptorLite, IComparable<IFieldDescriptorLite>
	{
		// Token: 0x06000B4A RID: 2890 RVA: 0x0001B348 File Offset: 0x00019548
		public ExtensionDescriptorLite(string fullName, IEnumLiteMap enumTypeMap, int number, FieldType type, object defaultValue, bool isRepeated, bool isPacked)
		{
			this.fullName = fullName;
			this.enumTypeMap = enumTypeMap;
			this.number = number;
			this.type = type;
			this.mapType = FieldMappingAttribute.MappedTypeFromFieldType(type);
			this.isRepeated = isRepeated;
			this.isPacked = isPacked;
			this.defaultValue = defaultValue;
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0001B3A0 File Offset: 0x000195A0
		public string Name
		{
			get
			{
				string text = this.fullName;
				int num = text.LastIndexOf('.');
				if (num >= 0)
				{
					text = text.Substring(num);
				}
				return text;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x0001B3CA File Offset: 0x000195CA
		public string FullName
		{
			get
			{
				return this.fullName;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0001B3D2 File Offset: 0x000195D2
		public bool IsRepeated
		{
			get
			{
				return this.isRepeated;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x0001B3DA File Offset: 0x000195DA
		public bool IsRequired
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0001B3DD File Offset: 0x000195DD
		public bool IsPacked
		{
			get
			{
				return this.isPacked;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0001B3E5 File Offset: 0x000195E5
		public bool IsExtension
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x0001B3E8 File Offset: 0x000195E8
		public bool MessageSetWireFormat
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x0001B3EB File Offset: 0x000195EB
		public int FieldNumber
		{
			get
			{
				return this.number;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x0001B3F3 File Offset: 0x000195F3
		public IEnumLiteMap EnumType
		{
			get
			{
				return this.enumTypeMap;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x0001B3FB File Offset: 0x000195FB
		public FieldType FieldType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x0001B403 File Offset: 0x00019603
		public MappedType MappedType
		{
			get
			{
				return this.mapType;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0001B40B File Offset: 0x0001960B
		public object DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0001B414 File Offset: 0x00019614
		public int CompareTo(IFieldDescriptorLite other)
		{
			return this.FieldNumber.CompareTo(other.FieldNumber);
		}

		// Token: 0x0400029B RID: 667
		private readonly string fullName;

		// Token: 0x0400029C RID: 668
		private readonly IEnumLiteMap enumTypeMap;

		// Token: 0x0400029D RID: 669
		private readonly int number;

		// Token: 0x0400029E RID: 670
		private readonly FieldType type;

		// Token: 0x0400029F RID: 671
		private readonly bool isRepeated;

		// Token: 0x040002A0 RID: 672
		private readonly bool isPacked;

		// Token: 0x040002A1 RID: 673
		private readonly MappedType mapType;

		// Token: 0x040002A2 RID: 674
		private readonly object defaultValue;
	}
}
