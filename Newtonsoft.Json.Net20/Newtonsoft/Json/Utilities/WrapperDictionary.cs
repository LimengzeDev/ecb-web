using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200006F RID: 111
	internal class WrapperDictionary
	{
		// Token: 0x0600057D RID: 1405 RVA: 0x000161CC File Offset: 0x000143CC
		private static string GenerateKey(Type interfaceType, Type realObjectType)
		{
			return interfaceType.Name + "_" + realObjectType.Name;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x000161E4 File Offset: 0x000143E4
		public Type GetType(Type interfaceType, Type realObjectType)
		{
			string key = WrapperDictionary.GenerateKey(interfaceType, realObjectType);
			if (this._wrapperTypes.ContainsKey(key))
			{
				return this._wrapperTypes[key];
			}
			return null;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001621C File Offset: 0x0001441C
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

		// Token: 0x040001C1 RID: 449
		private readonly Dictionary<string, Type> _wrapperTypes = new Dictionary<string, Type>();
	}
}
