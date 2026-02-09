using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000FD RID: 253
	public sealed class ArrayOfObjectSerializer248 : XmlSerializer1
	{
		// Token: 0x0600046C RID: 1132 RVA: 0x00017B28 File Offset: 0x00015D28
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserTransfer", "http://www.jxteacher.com/");
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00017B3A File Offset: 0x00015D3A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write129_GetUserTransfer((object[])objectToSerialize);
		}
	}
}
