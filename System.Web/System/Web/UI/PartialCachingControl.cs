using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002EB RID: 747
	public class PartialCachingControl : BasePartialCachingControl
	{
		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x060022CA RID: 8906 RVA: 0x0007183D File Offset: 0x0006FA3D
		public Control CachedControl
		{
			get
			{
				return this._cachedCtrl;
			}
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x00071848 File Offset: 0x0006FA48
		internal PartialCachingControl(IWebObjectFactory objectFactory, Type createCachedControlType, PartialCachingAttribute cacheAttrib, string cacheKey, object[] args)
		{
			string text = cacheAttrib.ProviderName;
			this._ctrlID = cacheKey;
			base.Duration = new TimeSpan(0, 0, cacheAttrib.Duration);
			base.SetVaryByParamsCollectionFromString(cacheAttrib.VaryByParams);
			if (cacheAttrib.VaryByControls != null)
			{
				this._varyByControlsCollection = cacheAttrib.VaryByControls.Split(new char[]
				{
					';'
				});
			}
			this._varyByCustom = cacheAttrib.VaryByCustom;
			this._sqlDependency = cacheAttrib.SqlDependency;
			if (text == "AspNetInternalProvider")
			{
				text = null;
			}
			this._provider = text;
			this._guid = cacheKey;
			this._objectFactory = objectFactory;
			this._createCachedControlType = createCachedControlType;
			this._args = args;
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x000718FC File Offset: 0x0006FAFC
		internal override Control CreateCachedControl()
		{
			Control control;
			if (this._objectFactory != null)
			{
				control = (Control)this._objectFactory.CreateInstance();
			}
			else
			{
				control = (Control)HttpRuntime.CreatePublicInstance(this._createCachedControlType, this._args);
			}
			UserControl userControl = control as UserControl;
			if (userControl != null)
			{
				userControl.InitializeAsUserControl(this.Page);
			}
			control.ID = this._ctrlID;
			return control;
		}

		// Token: 0x04001C6D RID: 7277
		private IWebObjectFactory _objectFactory;

		// Token: 0x04001C6E RID: 7278
		private Type _createCachedControlType;

		// Token: 0x04001C6F RID: 7279
		private object[] _args;
	}
}
