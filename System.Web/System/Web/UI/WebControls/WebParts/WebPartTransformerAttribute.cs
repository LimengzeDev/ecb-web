using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005AE RID: 1454
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class WebPartTransformerAttribute : Attribute
	{
		// Token: 0x0600499A RID: 18842 RVA: 0x000F4A6C File Offset: 0x000F2C6C
		public WebPartTransformerAttribute(Type consumerType, Type providerType)
		{
			if (consumerType == null)
			{
				throw new ArgumentNullException("consumerType");
			}
			if (providerType == null)
			{
				throw new ArgumentNullException("providerType");
			}
			this._consumerType = consumerType;
			this._providerType = providerType;
		}

		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x0600499B RID: 18843 RVA: 0x000F4AAA File Offset: 0x000F2CAA
		public Type ConsumerType
		{
			get
			{
				return this._consumerType;
			}
		}

		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x0600499C RID: 18844 RVA: 0x000F4AB2 File Offset: 0x000F2CB2
		public Type ProviderType
		{
			get
			{
				return this._providerType;
			}
		}

		// Token: 0x0600499D RID: 18845 RVA: 0x000F4ABA File Offset: 0x000F2CBA
		public static Type GetConsumerType(Type transformerType)
		{
			return WebPartTransformerAttribute.GetTransformerTypes(transformerType)[0];
		}

		// Token: 0x0600499E RID: 18846 RVA: 0x000F4AC4 File Offset: 0x000F2CC4
		public static Type GetProviderType(Type transformerType)
		{
			return WebPartTransformerAttribute.GetTransformerTypes(transformerType)[1];
		}

		// Token: 0x0600499F RID: 18847 RVA: 0x000F4AD0 File Offset: 0x000F2CD0
		private static Type[] GetTransformerTypes(Type transformerType)
		{
			if (transformerType == null)
			{
				throw new ArgumentNullException("transformerType");
			}
			if (!transformerType.IsSubclassOf(typeof(WebPartTransformer)))
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerAttribute_NotTransformer", new object[]
				{
					transformerType.FullName
				}));
			}
			Type[] array = (Type[])WebPartTransformerAttribute.transformerCache[transformerType];
			if (array == null)
			{
				array = WebPartTransformerAttribute.GetTransformerTypesFromAttribute(transformerType);
				WebPartTransformerAttribute.transformerCache[transformerType] = array;
			}
			return array;
		}

		// Token: 0x060049A0 RID: 18848 RVA: 0x000F4B4C File Offset: 0x000F2D4C
		private static Type[] GetTransformerTypesFromAttribute(Type transformerType)
		{
			Type[] array = new Type[2];
			object[] customAttributes = transformerType.GetCustomAttributes(typeof(WebPartTransformerAttribute), true);
			if (customAttributes.Length != 1)
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerAttribute_Missing", new object[]
				{
					transformerType.FullName
				}));
			}
			WebPartTransformerAttribute webPartTransformerAttribute = (WebPartTransformerAttribute)customAttributes[0];
			if (webPartTransformerAttribute.ConsumerType == webPartTransformerAttribute.ProviderType)
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerAttribute_SameTypes"));
			}
			array[0] = webPartTransformerAttribute.ConsumerType;
			array[1] = webPartTransformerAttribute.ProviderType;
			return array;
		}

		// Token: 0x040027AE RID: 10158
		private static readonly Hashtable transformerCache = Hashtable.Synchronized(new Hashtable());

		// Token: 0x040027AF RID: 10159
		private Type _consumerType;

		// Token: 0x040027B0 RID: 10160
		private Type _providerType;
	}
}
