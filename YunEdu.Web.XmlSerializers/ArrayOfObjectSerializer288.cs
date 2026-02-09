using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000125 RID: 293
	public sealed class ArrayOfObjectSerializer288 : XmlSerializer1
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x000181B8 File Offset: 0x000163B8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CreateSiteUsers", "http://tempuri.org/");
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x000181CA File Offset: 0x000163CA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write149_CreateSiteUsers((object[])objectToSerialize);
		}
	}
}
