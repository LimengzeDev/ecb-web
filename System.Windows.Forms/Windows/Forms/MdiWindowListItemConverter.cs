using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020002DF RID: 735
	internal class MdiWindowListItemConverter : ComponentConverter
	{
		// Token: 0x06002C43 RID: 11331 RVA: 0x000CEAFB File Offset: 0x000CCCFB
		public MdiWindowListItemConverter(Type type) : base(type)
		{
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x000CEB04 File Offset: 0x000CCD04
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			MenuStrip menuStrip = context.Instance as MenuStrip;
			if (menuStrip != null)
			{
				TypeConverter.StandardValuesCollection standardValues = base.GetStandardValues(context);
				ArrayList arrayList = new ArrayList();
				int count = standardValues.Count;
				for (int i = 0; i < count; i++)
				{
					ToolStripItem toolStripItem = standardValues[i] as ToolStripItem;
					if (toolStripItem != null && toolStripItem.Owner == menuStrip)
					{
						arrayList.Add(toolStripItem);
					}
				}
				return new TypeConverter.StandardValuesCollection(arrayList);
			}
			return base.GetStandardValues(context);
		}
	}
}
