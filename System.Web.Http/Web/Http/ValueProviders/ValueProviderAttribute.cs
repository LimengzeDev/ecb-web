using System;
using System.Collections.Generic;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;

namespace System.Web.Http.ValueProviders
{
	// Token: 0x02000119 RID: 281
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
	public sealed class ValueProviderAttribute : ModelBinderAttribute
	{
		// Token: 0x060006D5 RID: 1749 RVA: 0x000191DC File Offset: 0x000173DC
		public ValueProviderAttribute(Type valueProviderFactory) : this(new Type[]
		{
			valueProviderFactory
		})
		{
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x000191FB File Offset: 0x000173FB
		public ValueProviderAttribute(params Type[] valueProviderFactories)
		{
			this._valueProviderFactoryTypes = valueProviderFactories;
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x0001920A File Offset: 0x0001740A
		public IEnumerable<Type> ValueProviderFactoryTypes
		{
			get
			{
				return this._valueProviderFactoryTypes;
			}
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00019212 File Offset: 0x00017412
		public override IEnumerable<ValueProviderFactory> GetValueProviderFactories(HttpConfiguration configuration)
		{
			return Array.ConvertAll<Type, ValueProviderFactory>(this._valueProviderFactoryTypes, new Converter<Type, ValueProviderFactory>(ValueProviderAttribute.Instantiate));
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0001922C File Offset: 0x0001742C
		private static ValueProviderFactory Instantiate(Type factoryType)
		{
			if (factoryType == null)
			{
				throw new ArgumentNullException("factoryType");
			}
			if (!typeof(ValueProviderFactory).IsAssignableFrom(factoryType))
			{
				throw Error.InvalidOperation(SRResources.ValueProviderFactory_Cannot_Create, new object[]
				{
					typeof(ValueProviderFactory),
					factoryType
				});
			}
			return (ValueProviderFactory)Activator.CreateInstance(factoryType);
		}

		// Token: 0x0400020C RID: 524
		private readonly Type[] _valueProviderFactoryTypes;
	}
}
