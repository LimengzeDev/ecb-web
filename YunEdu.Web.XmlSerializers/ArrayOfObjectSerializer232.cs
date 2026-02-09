using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000ED RID: 237
	public sealed class ArrayOfObjectSerializer232 : XmlSerializer1
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x00017888 File Offset: 0x00015A88
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckTeacher", "http://www.jxteacher.com/");
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001789A File Offset: 0x00015A9A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write121_CheckTeacher((object[])objectToSerialize);
		}
	}
}
