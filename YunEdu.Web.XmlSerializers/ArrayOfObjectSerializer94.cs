using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000063 RID: 99
	public sealed class ArrayOfObjectSerializer94 : XmlSerializer1
	{
		// Token: 0x0600029E RID: 670 RVA: 0x000161E4 File Offset: 0x000143E4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSendInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600029F RID: 671 RVA: 0x000161F6 File Offset: 0x000143F6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write52_mdSmsSendInHeaders((object[])objectToSerialize);
		}
	}
}
