using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000041 RID: 65
	public sealed class ArrayOfObjectSerializer60 : XmlSerializer1
	{
		// Token: 0x06000238 RID: 568 RVA: 0x00015C50 File Offset: 0x00013E50
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetFlag", "http://tempuri.org/");
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00015C62 File Offset: 0x00013E62
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write35_GetFlag((object[])objectToSerialize);
		}
	}
}
