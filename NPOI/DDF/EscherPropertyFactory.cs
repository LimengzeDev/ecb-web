using System;
using System.Collections.Generic;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000133 RID: 307
	public class EscherPropertyFactory
	{
		// Token: 0x06000877 RID: 2167 RVA: 0x00022718 File Offset: 0x00020918
		public List<EscherProperty> CreateProperties(byte[] data, int offset, short numProperties)
		{
			List<EscherProperty> list = new List<EscherProperty>();
			int num = offset;
			for (int i = 0; i < (int)numProperties; i++)
			{
				short @short = LittleEndian.GetShort(data, num);
				int @int = LittleEndian.GetInt(data, num + 2);
				short propertyId = @short & 16383;
				bool flag = (@short & short.MinValue) != 0;
				byte propertyType = EscherProperties.GetPropertyType(propertyId);
				if (propertyType == 1)
				{
					list.Add(new EscherBoolProperty(@short, @int));
				}
				else if (propertyType == 2)
				{
					list.Add(new EscherRGBProperty(@short, @int));
				}
				else if (propertyType == 3)
				{
					list.Add(new EscherShapePathProperty(@short, @int));
				}
				else if (!flag)
				{
					list.Add(new EscherSimpleProperty(@short, @int));
				}
				else if (propertyType == 5)
				{
					list.Add(new EscherArrayProperty(@short, new byte[@int]));
				}
				else
				{
					list.Add(new EscherComplexProperty(@short, new byte[@int]));
				}
				num += 6;
			}
			foreach (object obj in list)
			{
				EscherProperty escherProperty = (EscherProperty)obj;
				if (escherProperty is EscherComplexProperty)
				{
					if (escherProperty is EscherArrayProperty)
					{
						num += ((EscherArrayProperty)escherProperty).SetArrayData(data, num);
					}
					else
					{
						byte[] complexData = ((EscherComplexProperty)escherProperty).ComplexData;
						Array.Copy(data, num, complexData, 0, complexData.Length);
						num += complexData.Length;
					}
				}
			}
			return list;
		}
	}
}
