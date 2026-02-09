using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000BA RID: 186
	internal class WrapperDictionary
	{
		// Token: 0x060008FE RID: 2302 RVA: 0x000215BD File Offset: 0x0001F7BD
		private static string GenerateKey(Type interfaceType, Type realObjectType)
		{
			return interfaceType.Name + "_" + realObjectType.Name;
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x000215D8 File Offset: 0x0001F7D8
		public Type GetType(Type interfaceType, Type realObjectType)
		{
			string key = WrapperDictionary.GenerateKey(interfaceType, realObjectType);
			if (this._wrapperTypes.ContainsKey(key))
			{
				return this._wrapperTypes[key];
			}
			return null;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0002160C File Offset: 0x0001F80C
		public void SetType(Type interfaceType, Type realObjectType, Type wrapperType)
		{
			string key = WrapperDictionary.GenerateKey(interfaceType, realObjectType);
			if (this._wrapperTypes.ContainsKey(key))
			{
				this._wrapperTypes[key] = wrapperType;
				return;
			}
			this._wrapperTypes.Add(key, wrapperType);
		}

		// Token: 0x040002EF RID: 751
		private readonly Dictionary<string, Type> _wrapperTypes = new Dictionary<string, Type>();
	}
}
