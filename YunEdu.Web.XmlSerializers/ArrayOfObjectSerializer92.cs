using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000061 RID: 97
	public sealed class ArrayOfObjectSerializer92 : XmlSerializer1
	{
		// Token: 0x06000298 RID: 664 RVA: 0x00016190 File Offset: 0x00014390
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend", "http://tempuri.org/");
		}

		// Token: 0x06000299 RID: 665 RVA: 0x000161A2 File Offset: 0x000143A2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write51_mdSmsSend((object[])objectToSerialize);
		}
	}
}
