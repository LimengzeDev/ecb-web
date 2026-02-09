using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000127 RID: 295
	public sealed class ArrayOfObjectSerializer290 : XmlSerializer1
	{
		// Token: 0x060004EA RID: 1258 RVA: 0x0001820C File Offset: 0x0001640C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CreateSiteUsersInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001821E File Offset: 0x0001641E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write150_CreateSiteUsersInHeaders((object[])objectToSerialize);
		}
	}
}
