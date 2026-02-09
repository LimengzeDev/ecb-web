using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000135 RID: 309
	public sealed class ArrayOfObjectSerializer304 : XmlSerializer1
	{
		// Token: 0x06000514 RID: 1300 RVA: 0x00018458 File Offset: 0x00016658
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSexCount", "http://www.jxteacher.com/");
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001846A File Offset: 0x0001666A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write157_GetSexCount((object[])objectToSerialize);
		}
	}
}
