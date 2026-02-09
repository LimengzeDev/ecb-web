using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000123 RID: 291
	public class EscherBoolProperty : EscherSimpleProperty
	{
		// Token: 0x06000798 RID: 1944 RVA: 0x0001AFD6 File Offset: 0x000191D6
		public EscherBoolProperty(short propertyNumber, int value) : base(propertyNumber, value)
		{
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x0001AFE0 File Offset: 0x000191E0
		public bool IsTrue
		{
			get
			{
				return this.propertyValue != 0;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0001AFEE File Offset: 0x000191EE
		public bool IsFalse
		{
			get
			{
				return this.propertyValue == 0;
			}
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0001AFFC File Offset: 0x000191FC
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append("<").Append(base.GetType().Name).Append(" id=\"0x").Append(HexDump.ToHex(this.Id)).Append("\" name=\"").Append(this.Name).Append("\" simpleValue=\"").Append(base.PropertyValue).Append("\" blipId=\"").Append(this.IsBlipId).Append("\" value=\"").Append(this.IsTrue).Append("\"").Append("/>\n");
			return stringBuilder.ToString();
		}
	}
}
