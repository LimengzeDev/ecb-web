using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web.Compilation;
using System.Web.Handlers;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000253 RID: 595
	[Serializable]
	internal class ScriptKey
	{
		// Token: 0x06001B92 RID: 7058 RVA: 0x00057091 File Offset: 0x00055291
		internal ScriptKey(Type type, string key) : this(type, key, false, false)
		{
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x0005709D File Offset: 0x0005529D
		internal ScriptKey(Type type, string key, bool isInclude, bool isResource)
		{
			this._type = type;
			if (key == null)
			{
				key = string.Empty;
			}
			this._key = key;
			this._isInclude = isInclude;
			this._isResource = isResource;
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x000570CC File Offset: 0x000552CC
		public Assembly Assembly
		{
			get
			{
				if (!(this._type == null))
				{
					return AssemblyResourceLoader.GetAssemblyFromType(this._type);
				}
				return null;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x000570E9 File Offset: 0x000552E9
		public bool IsResource
		{
			get
			{
				return this._isResource;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x000570F1 File Offset: 0x000552F1
		public string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x000570F9 File Offset: 0x000552F9
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this._type.GetHashCode(), this._key.GetHashCode(), this._isInclude.GetHashCode());
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x00057124 File Offset: 0x00055324
		public override bool Equals(object o)
		{
			ScriptKey scriptKey = (ScriptKey)o;
			return scriptKey._type == this._type && scriptKey._key == this._key && scriptKey._isInclude == this._isInclude;
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x0005716E File Offset: 0x0005536E
		[OnSerializing]
		private void OnSerializingMethod(StreamingContext context)
		{
			this._typeNameForSerialization = Util.GetAssemblyQualifiedTypeName(this._type);
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x00057181 File Offset: 0x00055381
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			this._type = BuildManager.GetType(this._typeNameForSerialization, true, false);
		}

		// Token: 0x040018BC RID: 6332
		[NonSerialized]
		private Type _type;

		// Token: 0x040018BD RID: 6333
		private string _typeNameForSerialization;

		// Token: 0x040018BE RID: 6334
		private string _key;

		// Token: 0x040018BF RID: 6335
		private bool _isInclude;

		// Token: 0x040018C0 RID: 6336
		private bool _isResource;
	}
}
