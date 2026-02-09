using System;
using System.Collections.ObjectModel;
using System.Web.Http.Controllers;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000043 RID: 67
	public class ParameterBindingRulesCollection : Collection<Func<HttpParameterDescriptor, HttpParameterBinding>>
	{
		// Token: 0x06000182 RID: 386 RVA: 0x00007A28 File Offset: 0x00005C28
		private static Func<HttpParameterDescriptor, HttpParameterBinding> TypeCheck(Type type, Func<HttpParameterDescriptor, HttpParameterBinding> func)
		{
			return delegate(HttpParameterDescriptor param)
			{
				if (!(param.ParameterType == type))
				{
					return null;
				}
				return func(param);
			};
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007A55 File Offset: 0x00005C55
		public void Add(Type typeMatch, Func<HttpParameterDescriptor, HttpParameterBinding> funcInner)
		{
			base.Add(ParameterBindingRulesCollection.TypeCheck(typeMatch, funcInner));
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00007A64 File Offset: 0x00005C64
		public void Insert(int index, Type typeMatch, Func<HttpParameterDescriptor, HttpParameterBinding> funcInner)
		{
			base.Insert(index, ParameterBindingRulesCollection.TypeCheck(typeMatch, funcInner));
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00007A74 File Offset: 0x00005C74
		public HttpParameterBinding LookupBinding(HttpParameterDescriptor parameter)
		{
			foreach (Func<HttpParameterDescriptor, HttpParameterBinding> func in this)
			{
				HttpParameterBinding httpParameterBinding = func(parameter);
				if (httpParameterBinding != null)
				{
					return httpParameterBinding;
				}
			}
			return null;
		}
	}
}
