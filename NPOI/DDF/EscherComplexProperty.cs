using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200011D RID: 285
	public class EscherComplexProperty : EscherProperty
	{
		// Token: 0x06000759 RID: 1881 RVA: 0x00019EA0 File Offset: 0x000180A0
		public EscherComplexProperty(short id, byte[] complexData) : base(id)
		{
			this._complexData = complexData;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00019EBC File Offset: 0x000180BC
		public EscherComplexProperty(short propertyNumber, bool isBlipId, byte[] complexData) : base(propertyNumber, true, isBlipId)
		{
			this._complexData = complexData;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00019EDA File Offset: 0x000180DA
		public override int SerializeSimplePart(byte[] data, int pos)
		{
			LittleEndian.PutShort(data, pos, this.Id);
			LittleEndian.PutInt(data, pos + 2, this._complexData.Length);
			return 6;
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00019EFB File Offset: 0x000180FB
		public override int SerializeComplexPart(byte[] data, int pos)
		{
			Array.Copy(this._complexData, 0, data, pos, this._complexData.Length);
			return this._complexData.Length;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x00019F1B File Offset: 0x0001811B
		public byte[] ComplexData
		{
			get
			{
				return this._complexData;
			}
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00019F24 File Offset: 0x00018124
		public override bool Equals(object o)
		{
			if (this == o)
			{
				return true;
			}
			if (!(o is EscherComplexProperty))
			{
				return false;
			}
			EscherComplexProperty escherComplexProperty = (EscherComplexProperty)o;
			return Arrays.Equals(this._complexData, escherComplexProperty._complexData);
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x00019F5E File Offset: 0x0001815E
		public override int PropertySize
		{
			get
			{
				return 6 + this._complexData.Length;
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00019F6A File Offset: 0x0001816A
		public override int GetHashCode()
		{
			return (int)(this.Id * 11);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00019F78 File Offset: 0x00018178
		public override string ToString()
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					HexDump.Dump(this._complexData, 0L, memoryStream, 0);
					text = memoryStream.ToString();
				}
				catch (Exception ex)
				{
					text = ex.ToString();
				}
			}
			return string.Concat(new object[]
			{
				"propNum: ",
				this.PropertyNumber,
				", propName: ",
				EscherProperties.GetPropertyName(this.PropertyNumber),
				", complex: ",
				this.IsComplex,
				", blipId: ",
				this.IsBlipId,
				", data: ",
				Environment.NewLine,
				text
			});
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0001A054 File Offset: 0x00018254
		public override string ToXml(string tab)
		{
			HexDump.ToHex(this._complexData, 32);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append("<").Append(base.GetType().Name).Append(" id=\"0x").Append(HexDump.ToHex(this.Id)).Append("\" name=\"").Append(this.Name).Append("\" blipId=\"").Append(this.IsBlipId).Append("\">\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040004C9 RID: 1225
		protected byte[] _complexData = new byte[0];
	}
}
