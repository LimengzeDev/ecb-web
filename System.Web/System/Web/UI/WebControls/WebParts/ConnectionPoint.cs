using System;
using System.Reflection;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000531 RID: 1329
	public abstract class ConnectionPoint
	{
		// Token: 0x06004374 RID: 17268 RVA: 0x000DE164 File Offset: 0x000DC364
		internal ConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections)
		{
			if (callbackMethod == null)
			{
				throw new ArgumentNullException("callbackMethod");
			}
			if (interfaceType == null)
			{
				throw new ArgumentNullException("interfaceType");
			}
			if (controlType == null)
			{
				throw new ArgumentNullException("controlType");
			}
			if (!controlType.IsSubclassOf(typeof(Control)))
			{
				throw new ArgumentException(SR.GetString("ConnectionPoint_InvalidControlType"), "controlType");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			this._callbackMethod = callbackMethod;
			this._interfaceType = interfaceType;
			this._controlType = controlType;
			this._displayName = displayName;
			this._id = id;
			this._allowsMultipleConnections = allowsMultipleConnections;
		}

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x06004375 RID: 17269 RVA: 0x000DE21B File Offset: 0x000DC41B
		public bool AllowsMultipleConnections
		{
			get
			{
				return this._allowsMultipleConnections;
			}
		}

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x06004376 RID: 17270 RVA: 0x000DE223 File Offset: 0x000DC423
		internal MethodInfo CallbackMethod
		{
			get
			{
				return this._callbackMethod;
			}
		}

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x06004377 RID: 17271 RVA: 0x000DE22B File Offset: 0x000DC42B
		public Type ControlType
		{
			get
			{
				return this._controlType;
			}
		}

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x06004378 RID: 17272 RVA: 0x000DE233 File Offset: 0x000DC433
		public Type InterfaceType
		{
			get
			{
				return this._interfaceType;
			}
		}

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x06004379 RID: 17273 RVA: 0x000DE23B File Offset: 0x000DC43B
		public string ID
		{
			get
			{
				if (string.IsNullOrEmpty(this._id))
				{
					return ConnectionPoint.DefaultID;
				}
				return this._id;
			}
		}

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x0600437A RID: 17274 RVA: 0x000DE256 File Offset: 0x000DC456
		public string DisplayName
		{
			get
			{
				return this._displayName;
			}
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x000098C3 File Offset: 0x00007AC3
		public virtual bool GetEnabled(Control control)
		{
			return true;
		}

		// Token: 0x040025DC RID: 9692
		private MethodInfo _callbackMethod;

		// Token: 0x040025DD RID: 9693
		private Type _controlType;

		// Token: 0x040025DE RID: 9694
		private Type _interfaceType;

		// Token: 0x040025DF RID: 9695
		private string _displayName;

		// Token: 0x040025E0 RID: 9696
		private string _id;

		// Token: 0x040025E1 RID: 9697
		private bool _allowsMultipleConnections;

		// Token: 0x040025E2 RID: 9698
		public static readonly string DefaultID = "default";

		// Token: 0x040025E3 RID: 9699
		internal const string DefaultIDInternal = "default";
	}
}
