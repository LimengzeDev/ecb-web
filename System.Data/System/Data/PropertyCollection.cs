using System;
using System.Collections;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000118 RID: 280
	[Serializable]
	public class PropertyCollection : Hashtable
	{
		// Token: 0x060010F5 RID: 4341 RVA: 0x00084760 File Offset: 0x00083B60
		public PropertyCollection()
		{
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x00084774 File Offset: 0x00083B74
		protected PropertyCollection(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0008478C File Offset: 0x00083B8C
		public override object Clone()
		{
			PropertyCollection propertyCollection = new PropertyCollection();
			foreach (object obj in this)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				propertyCollection.Add(dictionaryEntry.Key, dictionaryEntry.Value);
			}
			return propertyCollection;
		}
	}
}
