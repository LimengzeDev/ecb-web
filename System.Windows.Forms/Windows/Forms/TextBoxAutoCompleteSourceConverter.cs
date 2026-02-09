using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000390 RID: 912
	internal class TextBoxAutoCompleteSourceConverter : EnumConverter
	{
		// Token: 0x0600397E RID: 14718 RVA: 0x000101FF File Offset: 0x0000E3FF
		public TextBoxAutoCompleteSourceConverter(Type type) : base(type)
		{
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x000FFDA8 File Offset: 0x000FDFA8
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			TypeConverter.StandardValuesCollection standardValues = base.GetStandardValues(context);
			ArrayList arrayList = new ArrayList();
			int count = standardValues.Count;
			for (int i = 0; i < count; i++)
			{
				string text = standardValues[i].ToString();
				if (!text.Equals("ListItems"))
				{
					arrayList.Add(standardValues[i]);
				}
			}
			return new TypeConverter.StandardValuesCollection(arrayList);
		}
	}
}
