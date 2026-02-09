using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200006B RID: 107
	public sealed class ArrayOfObjectSerializer102 : XmlSerializer1
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x00016334 File Offset: 0x00014534
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_DESInHeaders", "http://tempuri.org/");
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00016346 File Offset: 0x00014546
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write56_mdSmsSend_DESInHeaders((object[])objectToSerialize);
		}
	}
}
