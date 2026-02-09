using System;
using System.Deployment.Internal.Isolation.Manifest;

namespace System.Deployment.Internal.Isolation
{
	// Token: 0x02000064 RID: 100
	internal class ApplicationContext
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x00008485 File Offset: 0x00006685
		internal ApplicationContext(IActContext a)
		{
			if (a == null)
			{
				throw new ArgumentNullException();
			}
			this._appcontext = a;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000849D File Offset: 0x0000669D
		public ApplicationContext(DefinitionAppId appid)
		{
			if (appid == null)
			{
				throw new ArgumentNullException();
			}
			this._appcontext = IsolationInterop.CreateActContext(appid._id);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x000084BF File Offset: 0x000066BF
		public ApplicationContext(ReferenceAppId appid)
		{
			if (appid == null)
			{
				throw new ArgumentNullException();
			}
			this._appcontext = IsolationInterop.CreateActContext(appid._id);
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001EC RID: 492 RVA: 0x000084E4 File Offset: 0x000066E4
		public DefinitionAppId Identity
		{
			get
			{
				object obj;
				this._appcontext.GetAppId(out obj);
				return new DefinitionAppId(obj as IDefinitionAppId);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000850C File Offset: 0x0000670C
		public string BasePath
		{
			get
			{
				string result;
				this._appcontext.ApplicationBasePath(0U, out result);
				return result;
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00008528 File Offset: 0x00006728
		public string ReplaceStrings(string culture, string toreplace)
		{
			string result;
			this._appcontext.ReplaceStringMacros(0U, culture, toreplace, out result);
			return result;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00008548 File Offset: 0x00006748
		internal ICMS GetComponentManifest(DefinitionIdentity component)
		{
			object obj;
			this._appcontext.GetComponentManifest(0U, component._id, ref IsolationInterop.IID_ICMS, out obj);
			return obj as ICMS;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00008574 File Offset: 0x00006774
		internal string GetComponentManifestPath(DefinitionIdentity component)
		{
			object obj;
			this._appcontext.GetComponentManifest(0U, component._id, ref IsolationInterop.IID_IManifestInformation, out obj);
			string result;
			((IManifestInformation)obj).get_FullPath(out result);
			return result;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x000085A8 File Offset: 0x000067A8
		public string GetComponentPath(DefinitionIdentity component)
		{
			string result;
			this._appcontext.GetComponentPayloadPath(0U, component._id, out result);
			return result;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000085CC File Offset: 0x000067CC
		public DefinitionIdentity MatchReference(ReferenceIdentity TheRef)
		{
			object obj;
			this._appcontext.FindReferenceInContext(0U, TheRef._id, out obj);
			return new DefinitionIdentity(obj as IDefinitionIdentity);
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x000085F8 File Offset: 0x000067F8
		public EnumDefinitionIdentity Components
		{
			get
			{
				object obj;
				this._appcontext.EnumComponents(0U, out obj);
				return new EnumDefinitionIdentity(obj as IEnumDefinitionIdentity);
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000861E File Offset: 0x0000681E
		public void PrepareForExecution()
		{
			this._appcontext.PrepareForExecution(IntPtr.Zero, IntPtr.Zero);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00008638 File Offset: 0x00006838
		public ApplicationContext.ApplicationStateDisposition SetApplicationState(ApplicationContext.ApplicationState s)
		{
			uint result;
			this._appcontext.SetApplicationRunningState(0U, (uint)s, out result);
			return (ApplicationContext.ApplicationStateDisposition)result;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00008658 File Offset: 0x00006858
		public string StateLocation
		{
			get
			{
				string result;
				this._appcontext.GetApplicationStateFilesystemLocation(0U, UIntPtr.Zero, IntPtr.Zero, out result);
				return result;
			}
		}

		// Token: 0x040001AB RID: 427
		private IActContext _appcontext;

		// Token: 0x02000537 RID: 1335
		public enum ApplicationState
		{
			// Token: 0x0400374F RID: 14159
			Undefined,
			// Token: 0x04003750 RID: 14160
			Starting,
			// Token: 0x04003751 RID: 14161
			Running
		}

		// Token: 0x02000538 RID: 1336
		public enum ApplicationStateDisposition
		{
			// Token: 0x04003753 RID: 14163
			Undefined,
			// Token: 0x04003754 RID: 14164
			Starting,
			// Token: 0x04003755 RID: 14165
			Starting_Migrated = 65537,
			// Token: 0x04003756 RID: 14166
			Running = 2,
			// Token: 0x04003757 RID: 14167
			Running_FirstTime = 131074
		}
	}
}
