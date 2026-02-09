using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000155 RID: 341
	public sealed class ArrayOfObjectSerializer336 : XmlSerializer1
	{
		// Token: 0x06000574 RID: 1396 RVA: 0x00018998 File Offset: 0x00016B98
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserTransfer", "http://www.jxteacher.com/");
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000189AA File Offset: 0x00016BAA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write173_GetUserTransfer((object[])objectToSerialize);
		}
	}
}
