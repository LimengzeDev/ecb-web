using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000EF RID: 239
	public sealed class ArrayOfObjectSerializer234 : XmlSerializer1
	{
		// Token: 0x06000442 RID: 1090 RVA: 0x000178DC File Offset: 0x00015ADC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckTeacherInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000178EE File Offset: 0x00015AEE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write122_CheckTeacherInHeaders((object[])objectToSerialize);
		}
	}
}
