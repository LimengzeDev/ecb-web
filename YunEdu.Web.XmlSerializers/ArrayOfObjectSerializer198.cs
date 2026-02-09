using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000CB RID: 203
	public sealed class ArrayOfObjectSerializer198 : XmlSerializer1
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x000172F4 File Offset: 0x000154F4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMS_UTF8InHeaders", "http://tempuri.org/");
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00017306 File Offset: 0x00015506
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write104_RECSMS_UTF8InHeaders((object[])objectToSerialize);
		}
	}
}
