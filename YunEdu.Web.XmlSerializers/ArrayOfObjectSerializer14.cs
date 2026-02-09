using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000013 RID: 19
	public sealed class ArrayOfObjectSerializer14 : XmlSerializer1
	{
		// Token: 0x060001AE RID: 430 RVA: 0x000154C4 File Offset: 0x000136C4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSendInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060001AF RID: 431 RVA: 0x000154D6 File Offset: 0x000136D6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write12_mdMmsSendInHeaders((object[])objectToSerialize);
		}
	}
}
