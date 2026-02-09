using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000128 RID: 296
	public sealed class ArrayOfObjectSerializer291 : XmlSerializer1
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x00018239 File Offset: 0x00016439
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CreateSiteUsersResponseOutHeaders", "http://tempuri.org/");
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001824B File Offset: 0x0001644B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read150_Item();
		}
	}
}
