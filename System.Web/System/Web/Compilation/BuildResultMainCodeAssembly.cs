using System;
using System.Reflection;
using System.Web.Hosting;

namespace System.Web.Compilation
{
	// Token: 0x02000815 RID: 2069
	internal class BuildResultMainCodeAssembly : BuildResultCompiledAssembly
	{
		// Token: 0x06006330 RID: 25392 RVA: 0x0015B723 File Offset: 0x00159923
		internal BuildResultMainCodeAssembly()
		{
		}

		// Token: 0x06006331 RID: 25393 RVA: 0x0015BA0D File Offset: 0x00159C0D
		internal BuildResultMainCodeAssembly(Assembly a) : base(a)
		{
			this.FindAppInitializeMethod();
		}

		// Token: 0x06006332 RID: 25394 RVA: 0x0015BA1C File Offset: 0x00159C1C
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultMainCodeAssembly;
		}

		// Token: 0x06006333 RID: 25395 RVA: 0x0015BA20 File Offset: 0x00159C20
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			string attribute = pfr.GetAttribute("appInitializeClass");
			if (attribute != null)
			{
				Type type = this.ResultAssembly.GetType(attribute);
				this._appInitializeMethod = this.FindAppInitializeMethod(type);
			}
		}

		// Token: 0x06006334 RID: 25396 RVA: 0x0015BA5D File Offset: 0x00159C5D
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			if (this._appInitializeMethod != null)
			{
				pfw.SetAttribute("appInitializeClass", this._appInitializeMethod.ReflectedType.FullName);
			}
		}

		// Token: 0x06006335 RID: 25397 RVA: 0x0015BA90 File Offset: 0x00159C90
		private void FindAppInitializeMethod()
		{
			foreach (Type type in this.ResultAssembly.GetExportedTypes())
			{
				MethodInfo methodInfo = this.FindAppInitializeMethod(type);
				if (methodInfo != null)
				{
					if (this._appInitializeMethod != null)
					{
						throw new HttpException(SR.GetString("Duplicate_appinitialize", new object[]
						{
							this._appInitializeMethod.ReflectedType.FullName,
							type.FullName
						}));
					}
					this._appInitializeMethod = methodInfo;
				}
			}
		}

		// Token: 0x06006336 RID: 25398 RVA: 0x0015BB13 File Offset: 0x00159D13
		private MethodInfo FindAppInitializeMethod(Type t)
		{
			return t.GetMethod("AppInitialize", BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public, null, new Type[0], null);
		}

		// Token: 0x06006337 RID: 25399 RVA: 0x0015BB2C File Offset: 0x00159D2C
		internal void CallAppInitializeMethod()
		{
			if (this._appInitializeMethod != null)
			{
				using (new ApplicationImpersonationContext())
				{
					using (HostingEnvironment.SetCultures())
					{
						this._appInitializeMethod.Invoke(null, null);
					}
				}
			}
		}

		// Token: 0x04003370 RID: 13168
		private const string appInitializeMethodName = "AppInitialize";

		// Token: 0x04003371 RID: 13169
		private MethodInfo _appInitializeMethod;
	}
}
