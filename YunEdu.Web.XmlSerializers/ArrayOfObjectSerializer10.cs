using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200000F RID: 15
	public sealed class ArrayOfObjectSerializer10 : XmlSerializer1
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x0001541C File Offset: 0x0001361C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mmsFileMTInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0001542E File Offset: 0x0001362E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write10_mmsFileMTInHeaders((object[])objectToSerialize);
		}
	}
}
