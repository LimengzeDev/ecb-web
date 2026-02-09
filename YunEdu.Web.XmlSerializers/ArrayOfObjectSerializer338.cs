using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000157 RID: 343
	public sealed class ArrayOfObjectSerializer338 : XmlSerializer1
	{
		// Token: 0x0600057A RID: 1402 RVA: 0x000189EC File Offset: 0x00016BEC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserTransferInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x000189FE File Offset: 0x00016BFE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write174_GetUserTransferInHeaders((object[])objectToSerialize);
		}
	}
}
