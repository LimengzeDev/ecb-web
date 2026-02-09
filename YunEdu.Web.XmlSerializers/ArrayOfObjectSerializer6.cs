using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200000B RID: 11
	public sealed class ArrayOfObjectSerializer6 : XmlSerializer1
	{
		// Token: 0x06000196 RID: 406 RVA: 0x00015374 File Offset: 0x00013574
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("fileMTInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00015386 File Offset: 0x00013586
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write8_fileMTInHeaders((object[])objectToSerialize);
		}
	}
}
