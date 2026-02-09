using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.Compilation;
using System.Web.UI;

namespace System.Web.Caching
{
	// Token: 0x02000895 RID: 2197
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Unrestricted)]
	[Serializable]
	public class SubstitutionResponseElement : ResponseElement
	{
		// Token: 0x17001CCA RID: 7370
		// (get) Token: 0x06006722 RID: 26402 RVA: 0x0016BF67 File Offset: 0x0016A167
		public HttpResponseSubstitutionCallback Callback
		{
			get
			{
				return this._callback;
			}
		}

		// Token: 0x06006723 RID: 26403 RVA: 0x00169532 File Offset: 0x00167732
		private SubstitutionResponseElement()
		{
		}

		// Token: 0x06006724 RID: 26404 RVA: 0x0016BF6F File Offset: 0x0016A16F
		public SubstitutionResponseElement(HttpResponseSubstitutionCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			this._callback = callback;
		}

		// Token: 0x06006725 RID: 26405 RVA: 0x0016BF8C File Offset: 0x0016A18C
		[OnSerializing]
		private void OnSerializingMethod(StreamingContext context)
		{
			this._targetTypeName = Util.GetAssemblyQualifiedTypeName(this._callback.Method.ReflectedType);
			this._methodName = this._callback.Method.Name;
		}

		// Token: 0x06006726 RID: 26406 RVA: 0x0016BFC0 File Offset: 0x0016A1C0
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			Type type = BuildManager.GetType(this._targetTypeName, true, false);
			this._callback = (HttpResponseSubstitutionCallback)Delegate.CreateDelegate(typeof(HttpResponseSubstitutionCallback), type, this._methodName);
		}

		// Token: 0x04003540 RID: 13632
		[NonSerialized]
		private HttpResponseSubstitutionCallback _callback;

		// Token: 0x04003541 RID: 13633
		private string _targetTypeName;

		// Token: 0x04003542 RID: 13634
		private string _methodName;
	}
}
