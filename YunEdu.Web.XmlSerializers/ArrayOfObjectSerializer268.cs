using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000111 RID: 273
	public sealed class ArrayOfObjectSerializer268 : XmlSerializer1
	{
		// Token: 0x060004A8 RID: 1192 RVA: 0x00017E70 File Offset: 0x00016070
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetData", "http://www.jxteacher.com/");
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00017E82 File Offset: 0x00016082
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write139_GetData((object[])objectToSerialize);
		}
	}
}
