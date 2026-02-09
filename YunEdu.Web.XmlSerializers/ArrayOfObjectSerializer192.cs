using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C5 RID: 197
	public sealed class ArrayOfObjectSerializer192 : XmlSerializer1
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x000171F8 File Offset: 0x000153F8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSEx", "http://tempuri.org/");
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0001720A File Offset: 0x0001540A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write101_RECSMSEx((object[])objectToSerialize);
		}
	}
}
