using System;
using System.CodeDom;
using System.Collections;
using System.ComponentModel.Design.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002C4 RID: 708
	internal class DataGridViewRowCollectionCodeDomSerializer : CollectionCodeDomSerializer
	{
		// Token: 0x06001C2B RID: 7211 RVA: 0x000A9FF0 File Offset: 0x000A81F0
		private DataGridViewRowCollectionCodeDomSerializer()
		{
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001C2C RID: 7212 RVA: 0x000A9FF8 File Offset: 0x000A81F8
		internal static DataGridViewRowCollectionCodeDomSerializer DefaultSerializer
		{
			get
			{
				if (DataGridViewRowCollectionCodeDomSerializer.defaultSerializer == null)
				{
					DataGridViewRowCollectionCodeDomSerializer.defaultSerializer = new DataGridViewRowCollectionCodeDomSerializer();
				}
				return DataGridViewRowCollectionCodeDomSerializer.defaultSerializer;
			}
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x000AA010 File Offset: 0x000A8210
		protected override object SerializeCollection(IDesignerSerializationManager manager, CodeExpression targetExpression, Type targetType, ICollection originalCollection, ICollection valuesToSerialize)
		{
			return new CodeStatementCollection();
		}

		// Token: 0x040016C9 RID: 5833
		private static DataGridViewRowCollectionCodeDomSerializer defaultSerializer;
	}
}
