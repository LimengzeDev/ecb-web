using System;
using System.Reflection;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000817 RID: 2071
	internal class BuildResultCompiledType : BuildResultCompiledAssemblyBase, ITypedWebObjectFactory, IWebObjectFactory
	{
		// Token: 0x06006341 RID: 25409 RVA: 0x0015B9D0 File Offset: 0x00159BD0
		internal BuildResultCompiledType()
		{
		}

		// Token: 0x06006342 RID: 25410 RVA: 0x0015BC41 File Offset: 0x00159E41
		internal BuildResultCompiledType(Type t)
		{
			this._builtType = t;
		}

		// Token: 0x06006343 RID: 25411 RVA: 0x00118A6A File Offset: 0x00116C6A
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledType;
		}

		// Token: 0x17001C16 RID: 7190
		// (get) Token: 0x06006344 RID: 25412 RVA: 0x0015BC50 File Offset: 0x00159E50
		// (set) Token: 0x06006345 RID: 25413 RVA: 0x00003A85 File Offset: 0x00001C85
		internal override Assembly ResultAssembly
		{
			get
			{
				return this._builtType.Assembly;
			}
			set
			{
			}
		}

		// Token: 0x17001C17 RID: 7191
		// (get) Token: 0x06006346 RID: 25414 RVA: 0x0015BC5D File Offset: 0x00159E5D
		internal override bool HasResultAssembly
		{
			get
			{
				return this._builtType != null;
			}
		}

		// Token: 0x17001C18 RID: 7192
		// (get) Token: 0x06006347 RID: 25415 RVA: 0x0015BC6B File Offset: 0x00159E6B
		protected override bool IsGacAssembly
		{
			get
			{
				return !this.IsDelayLoadType && base.IsGacAssembly;
			}
		}

		// Token: 0x17001C19 RID: 7193
		// (get) Token: 0x06006348 RID: 25416 RVA: 0x0015BC80 File Offset: 0x00159E80
		protected override string ShortAssemblyName
		{
			get
			{
				DelayLoadType delayLoadType = this.ResultType as DelayLoadType;
				if (delayLoadType != null)
				{
					return delayLoadType.AssemblyName;
				}
				return base.ShortAssemblyName;
			}
		}

		// Token: 0x17001C1A RID: 7194
		// (get) Token: 0x06006349 RID: 25417 RVA: 0x0015BCAF File Offset: 0x00159EAF
		// (set) Token: 0x0600634A RID: 25418 RVA: 0x0015BCB7 File Offset: 0x00159EB7
		internal Type ResultType
		{
			get
			{
				return this._builtType;
			}
			set
			{
				this._builtType = value;
			}
		}

		// Token: 0x17001C1B RID: 7195
		// (get) Token: 0x0600634B RID: 25419 RVA: 0x0015BCC0 File Offset: 0x00159EC0
		private string FullResultTypeName
		{
			get
			{
				DelayLoadType delayLoadType = this.ResultType as DelayLoadType;
				if (delayLoadType != null)
				{
					return delayLoadType.TypeName;
				}
				return this.ResultType.FullName;
			}
		}

		// Token: 0x17001C1C RID: 7196
		// (get) Token: 0x0600634C RID: 25420 RVA: 0x0015BCF4 File Offset: 0x00159EF4
		internal bool IsDelayLoadType
		{
			get
			{
				return this.ResultType is DelayLoadType;
			}
		}

		// Token: 0x0600634D RID: 25421 RVA: 0x0015BD04 File Offset: 0x00159F04
		internal static bool UsesDelayLoadType(BuildResult result)
		{
			BuildResultCompiledType buildResultCompiledType = result as BuildResultCompiledType;
			return buildResultCompiledType != null && buildResultCompiledType.IsDelayLoadType;
		}

		// Token: 0x0600634E RID: 25422 RVA: 0x0015BD24 File Offset: 0x00159F24
		public object CreateInstance()
		{
			if (!this._triedToGetInstObj)
			{
				this._instObj = ObjectFactoryCodeDomTreeGenerator.GetFastObjectCreationDelegate(this.ResultType);
				this._triedToGetInstObj = true;
			}
			if (this._instObj == null)
			{
				return HttpRuntime.CreatePublicInstanceByWebObjectActivator(this.ResultType);
			}
			return this._instObj();
		}

		// Token: 0x17001C1D RID: 7197
		// (get) Token: 0x0600634F RID: 25423 RVA: 0x0015BD70 File Offset: 0x00159F70
		public virtual Type InstantiatedType
		{
			get
			{
				return this.ResultType;
			}
		}

		// Token: 0x06006350 RID: 25424 RVA: 0x0015BD78 File Offset: 0x00159F78
		protected override void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
			base.ComputeHashCode(hashCodeCombiner);
			if (base.VirtualPath != null)
			{
				VirtualPath parent = base.VirtualPath.Parent;
				Assembly localResourcesAssembly = BuildManager.GetLocalResourcesAssembly(parent);
				if (localResourcesAssembly != null)
				{
					hashCodeCombiner.AddFile(localResourcesAssembly.Location);
				}
			}
		}

		// Token: 0x06006351 RID: 25425 RVA: 0x0015BDC4 File Offset: 0x00159FC4
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			Assembly preservedAssembly = BuildResultCompiledAssemblyBase.GetPreservedAssembly(pfr);
			string attribute = pfr.GetAttribute("type");
			this.ResultType = preservedAssembly.GetType(attribute, true);
		}

		// Token: 0x06006352 RID: 25426 RVA: 0x0015BDF9 File Offset: 0x00159FF9
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			pfw.SetAttribute("type", this.FullResultTypeName);
		}

		// Token: 0x04003373 RID: 13171
		private InstantiateObject _instObj;

		// Token: 0x04003374 RID: 13172
		private bool _triedToGetInstObj;

		// Token: 0x04003375 RID: 13173
		private Type _builtType;
	}
}
