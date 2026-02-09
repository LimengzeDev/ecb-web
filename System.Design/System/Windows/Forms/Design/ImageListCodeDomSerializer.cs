using System;
using System.CodeDom;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002F0 RID: 752
	public class ImageListCodeDomSerializer : CodeDomSerializer
	{
		// Token: 0x06001E10 RID: 7696 RVA: 0x000B65A4 File Offset: 0x000B47A4
		public override object Deserialize(IDesignerSerializationManager manager, object codeObject)
		{
			if (manager == null || codeObject == null)
			{
				throw new ArgumentNullException((manager == null) ? "manager" : "codeObject");
			}
			CodeDomSerializer codeDomSerializer = (CodeDomSerializer)manager.GetSerializer(typeof(Component), typeof(CodeDomSerializer));
			if (codeDomSerializer == null)
			{
				return null;
			}
			return codeDomSerializer.Deserialize(manager, codeObject);
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x000B65FC File Offset: 0x000B47FC
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			CodeDomSerializer codeDomSerializer = (CodeDomSerializer)manager.GetSerializer(typeof(ImageList).BaseType, typeof(CodeDomSerializer));
			object obj = codeDomSerializer.Serialize(manager, value);
			ImageList imageList = value as ImageList;
			if (imageList != null)
			{
				StringCollection keys = imageList.Images.Keys;
				if (obj is CodeStatementCollection)
				{
					CodeExpression expression = base.GetExpression(manager, value);
					if (expression != null)
					{
						CodeExpression codeExpression = new CodePropertyReferenceExpression(expression, "Images");
						if (codeExpression != null)
						{
							for (int i = 0; i < keys.Count; i++)
							{
								if (keys[i] != null || keys[i].Length != 0)
								{
									CodeMethodInvokeExpression value2 = new CodeMethodInvokeExpression(codeExpression, "SetKeyName", new CodeExpression[]
									{
										new CodePrimitiveExpression(i),
										new CodePrimitiveExpression(keys[i])
									});
									((CodeStatementCollection)obj).Add(value2);
								}
							}
						}
					}
				}
			}
			return obj;
		}
	}
}
