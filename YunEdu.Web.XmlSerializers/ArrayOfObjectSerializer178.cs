using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B7 RID: 183
	public sealed class ArrayOfObjectSerializer178 : XmlSerializer1
	{
		// Token: 0x0600039A RID: 922 RVA: 0x00016FAC File Offset: 0x000151AC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("UDPPwdInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00016FBE File Offset: 0x000151BE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write94_UDPPwdInHeaders((object[])objectToSerialize);
		}
	}
}
