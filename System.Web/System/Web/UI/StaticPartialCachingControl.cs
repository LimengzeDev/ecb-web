using System;

namespace System.Web.UI
{
	// Token: 0x020002EA RID: 746
	public class StaticPartialCachingControl : BasePartialCachingControl
	{
		// Token: 0x060022C3 RID: 8899 RVA: 0x0007170C File Offset: 0x0006F90C
		public StaticPartialCachingControl(string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, BuildMethod buildMethod) : this(ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, null, buildMethod, null)
		{
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x0007172C File Offset: 0x0006F92C
		public StaticPartialCachingControl(string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, BuildMethod buildMethod) : this(ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, sqlDependency, buildMethod, null)
		{
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x00071750 File Offset: 0x0006F950
		public StaticPartialCachingControl(string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, BuildMethod buildMethod, string providerName)
		{
			this._ctrlID = ctrlID;
			base.Duration = new TimeSpan(0, 0, duration);
			base.SetVaryByParamsCollectionFromString(varyByParams);
			if (varyByControls != null)
			{
				this._varyByControlsCollection = varyByControls.Split(new char[]
				{
					';'
				});
			}
			this._varyByCustom = varyByCustom;
			this._guid = guid;
			this._buildMethod = buildMethod;
			this._sqlDependency = sqlDependency;
			this._provider = providerName;
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000717C3 File Offset: 0x0006F9C3
		internal override Control CreateCachedControl()
		{
			return this._buildMethod();
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x000717D0 File Offset: 0x0006F9D0
		public static void BuildCachedControl(Control parent, string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, BuildMethod buildMethod)
		{
			StaticPartialCachingControl.BuildCachedControl(parent, ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, null, buildMethod, null);
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000717F0 File Offset: 0x0006F9F0
		public static void BuildCachedControl(Control parent, string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, BuildMethod buildMethod)
		{
			StaticPartialCachingControl.BuildCachedControl(parent, ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, sqlDependency, buildMethod, null);
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x00071814 File Offset: 0x0006FA14
		public static void BuildCachedControl(Control parent, string ctrlID, string guid, int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, BuildMethod buildMethod, string providerName)
		{
			StaticPartialCachingControl obj = new StaticPartialCachingControl(ctrlID, guid, duration, varyByParams, varyByControls, varyByCustom, sqlDependency, buildMethod, providerName);
			((IParserAccessor)parent).AddParsedSubObject(obj);
		}

		// Token: 0x04001C6C RID: 7276
		private BuildMethod _buildMethod;
	}
}
