using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200010D RID: 269
	public sealed class ArrayOfObjectSerializer264 : XmlSerializer1
	{
		// Token: 0x0600049C RID: 1180 RVA: 0x00017DC8 File Offset: 0x00015FC8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCountryCounty", "http://www.jxteacher.com/");
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00017DDA File Offset: 0x00015FDA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write137_GetCountryCounty((object[])objectToSerialize);
		}
	}
}
