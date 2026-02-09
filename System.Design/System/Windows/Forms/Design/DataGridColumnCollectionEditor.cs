using System;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002B4 RID: 692
	internal class DataGridColumnCollectionEditor : CollectionEditor
	{
		// Token: 0x06001B75 RID: 7029 RVA: 0x00023ACB File Offset: 0x00021CCB
		public DataGridColumnCollectionEditor(Type type) : base(type)
		{
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x000A3270 File Offset: 0x000A1470
		protected override Type[] CreateNewItemTypes()
		{
			return new Type[]
			{
				typeof(DataGridTextBoxColumn),
				typeof(DataGridBoolColumn)
			};
		}
	}
}
