using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000031 RID: 49
	public sealed class ArrayOfObjectSerializer44 : XmlSerializer1
	{
		// Token: 0x06000208 RID: 520 RVA: 0x000159B0 File Offset: 0x00013BB0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsGetSmsExEx", "http://tempuri.org/");
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000159C2 File Offset: 0x00013BC2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write27_MongateCsGetSmsExEx((object[])objectToSerialize);
		}
	}
}
