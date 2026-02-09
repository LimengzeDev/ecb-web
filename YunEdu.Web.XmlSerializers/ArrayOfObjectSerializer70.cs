using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200004B RID: 75
	public sealed class ArrayOfObjectSerializer70 : XmlSerializer1
	{
		// Token: 0x06000256 RID: 598 RVA: 0x00015DF4 File Offset: 0x00013FF4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("TestCodeInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00015E06 File Offset: 0x00014006
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write40_TestCodeInHeaders((object[])objectToSerialize);
		}
	}
}
