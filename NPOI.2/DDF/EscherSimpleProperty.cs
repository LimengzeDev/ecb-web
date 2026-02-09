using System;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000342 RID: 834
	public class EscherSimpleProperty : EscherProperty
	{
		// Token: 0x06001F7A RID: 8058 RVA: 0x0005B449 File Offset: 0x00059649
		public EscherSimpleProperty(short id, int propertyValue) : base(id)
		{
			this.propertyValue = propertyValue;
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x0005B459 File Offset: 0x00059659
		public EscherSimpleProperty(short propertyNumber, bool isComplex, bool isBlipId, int propertyValue) : base(propertyNumber, isComplex, isBlipId)
		{
			this.propertyValue = propertyValue;
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x0005B46C File Offset: 0x0005966C
		public override int SerializeSimplePart(byte[] data, int offset)
		{
			LittleEndian.PutShort(data, offset, this.Id);
			LittleEndian.PutInt(data, offset + 2, this.propertyValue);
			return 6;
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x0005B48B File Offset: 0x0005968B
		public override int SerializeComplexPart(byte[] data, int pos)
		{
			return 0;
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x0005B48E File Offset: 0x0005968E
		public int PropertyValue
		{
			get
			{
				return this.propertyValue;
			}
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x0005B498 File Offset: 0x00059698
		public override bool Equals(object o)
		{
			if (this == o)
			{
				return true;
			}
			if (!(o is EscherSimpleProperty))
			{
				return false;
			}
			EscherSimpleProperty escherSimpleProperty = (EscherSimpleProperty)o;
			return this.propertyValue == escherSimpleProperty.propertyValue && this.Id == escherSimpleProperty.Id;
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x0005B4DD File Offset: 0x000596DD
		public override int GetHashCode()
		{
			return this.propertyValue;
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x0005B4E8 File Offset: 0x000596E8
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"propNum: ",
				this.PropertyNumber,
				", RAW: 0x",
				HexDump.ToHex(this.Id),
				", propName: ",
				EscherProperties.GetPropertyName(this.PropertyNumber),
				", complex: ",
				this.IsComplex,
				", blipId: ",
				this.IsBlipId,
				", value: ",
				this.propertyValue,
				" (0x",
				HexDump.ToHex(this.propertyValue),
				")"
			});
		}

		// Token: 0x04000F22 RID: 3874
		protected int propertyValue;
	}
}
