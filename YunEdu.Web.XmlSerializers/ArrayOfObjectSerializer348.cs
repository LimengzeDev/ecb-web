using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000161 RID: 353
	public sealed class ArrayOfObjectSerializer348 : XmlSerializer1
	{
		// Token: 0x06000598 RID: 1432 RVA: 0x00018B90 File Offset: 0x00016D90
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("DelUserInfoAndAddToHistory", "http://www.jxteacher.com/");
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00018BA2 File Offset: 0x00016DA2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write179_DelUserInfoAndAddToHistory((object[])objectToSerialize);
		}
	}
}
