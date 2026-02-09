using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000122 RID: 290
	public class EscherSimpleProperty : EscherProperty
	{
		// Token: 0x0600078E RID: 1934 RVA: 0x0001ADA7 File Offset: 0x00018FA7
		public EscherSimpleProperty(short id, int propertyValue) : base(id)
		{
			this.propertyValue = propertyValue;
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0001ADB7 File Offset: 0x00018FB7
		public EscherSimpleProperty(short propertyNumber, bool isComplex, bool isBlipId, int propertyValue) : base(propertyNumber, isComplex, isBlipId)
		{
			this.propertyValue = propertyValue;
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0001ADCA File Offset: 0x00018FCA
		public override int SerializeSimplePart(byte[] data, int offset)
		{
			LittleEndian.PutShort(data, offset, this.Id);
			LittleEndian.PutInt(data, offset + 2, this.propertyValue);
			return 6;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0001ADE9 File Offset: 0x00018FE9
		public override int SerializeComplexPart(byte[] data, int pos)
		{
			return 0;
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x0001ADEC File Offset: 0x00018FEC
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x0001ADF4 File Offset: 0x00018FF4
		public int PropertyValue
		{
			get
			{
				return this.propertyValue;
			}
			internal set
			{
				this.propertyValue = value;
			}
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0001AE00 File Offset: 0x00019000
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

		// Token: 0x06000795 RID: 1941 RVA: 0x0001AE45 File Offset: 0x00019045
		public override int GetHashCode()
		{
			return this.propertyValue;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0001AE50 File Offset: 0x00019050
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

		// Token: 0x06000797 RID: 1943 RVA: 0x0001AF14 File Offset: 0x00019114
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append("<").Append(base.GetType().Name).Append(" id=\"0x").Append(HexDump.ToHex(this.Id)).Append("\" name=\"").Append(this.Name).Append("\" blipId=\"").Append(this.IsBlipId).Append("\" complex=\"").Append(this.IsComplex).Append("\" value=\"").Append("0x").Append(HexDump.ToHex(this.propertyValue)).Append("\"/>\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040004DA RID: 1242
		protected int propertyValue;
	}
}
